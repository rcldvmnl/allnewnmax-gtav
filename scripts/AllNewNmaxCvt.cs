using System;
using GTA;
using GTA.Math;
using GTA.Native;

public class AllNewNmaxCvt : Script
{
    private readonly int _nmaxHash;
    private int _lastVehHandle = 0;
    private float _heldRpm = 0f;
    private int _lastTickMs = 0;

    private static int Joaat(string key)
    {
        uint hash = 0;
        string lower = key.ToLowerInvariant();
        for (int i = 0; i < lower.Length; i++)
        {
            hash += lower[i];
            hash += (hash << 10);
            hash ^= (hash >> 6);
        }
        hash += (hash << 3);
        hash ^= (hash >> 11);
        hash += (hash << 15);
        return unchecked((int)hash);
    }

    public AllNewNmaxCvt()
    {
        _nmaxHash = Joaat("allnewnmax");
        Interval = 10;
        Tick += OnTick;
    }

    private void OnTick(object sender, EventArgs e)
    {
        int ped = Function.Call<int>(Hash.PLAYER_PED_ID);
        if (ped == 0 || !Function.Call<bool>(Hash.IS_PED_IN_ANY_VEHICLE, ped, false))
        {
            _lastVehHandle = 0;
            _heldRpm = 0f;
            return;
        }

        int vehHandle = Function.Call<int>(Hash.GET_VEHICLE_PED_IS_IN, ped, false);
        if (vehHandle == 0 || !Function.Call<bool>(Hash.DOES_ENTITY_EXIST, vehHandle))
        {
            _lastVehHandle = 0;
            _heldRpm = 0f;
            return;
        }
        if (Function.Call<int>(Hash.GET_PED_IN_VEHICLE_SEAT, vehHandle, -1) != ped)
        {
            _lastVehHandle = 0;
            _heldRpm = 0f;
            return;
        }

        int modelHash = Function.Call<int>(Hash.GET_ENTITY_MODEL, vehHandle);
        if (modelHash != _nmaxHash)
        {
            _lastVehHandle = 0;
            _heldRpm = 0f;
            return;
        }

        int nowMs = Game.GameTime;
        if (_lastVehHandle != vehHandle)
        {
            _lastVehHandle = vehHandle;
            _heldRpm = 0f;
            _lastTickMs = nowMs;
        }

        float dt = (nowMs - _lastTickMs) * 0.001f;
        _lastTickMs = nowMs;
        if (dt < 0.005f) dt = 0.005f;
        if (dt > 0.1f) dt = 0.1f;

        // Limit reverse speed (~4.0 km/h slow scooter walk-back)
        float speed = Function.Call<float>(Hash.GET_ENTITY_SPEED, vehHandle);
        Vector3 relVel = Function.Call<Vector3>(Hash.GET_ENTITY_SPEED_VECTOR, vehHandle, true);
        if (relVel.Y < -1.1f && speed > 1.1f)
        {
            Vector3 vel = Function.Call<Vector3>(Hash.GET_ENTITY_VELOCITY, vehHandle);
            float ratio = 1.1f / speed;
            Function.Call(Hash.SET_ENTITY_VELOCITY, vehHandle, vel.X * ratio, vel.Y * ratio, vel.Z);
        }

        // Smooth high-RPM rev-hang so engine RPM rolls down slightly slower on decel
        Vehicle veh = Game.Player.Character.CurrentVehicle;
        if (veh != null && veh.Exists())
        {
            float rawRpm = veh.CurrentRPM;
            if (rawRpm >= _heldRpm)
            {
                _heldRpm = rawRpm;
            }
            else if (_heldRpm > 0.35f)
            {
                float brakeInput = Function.Call<float>(Hash.GET_CONTROL_NORMAL, 0, (int)Control.VehicleBrake);
                float decay = (brakeInput > 0.4f || speed < 1.5f) ? 0.65f : (_heldRpm > 0.65f ? 0.28f : 0.42f);
                _heldRpm = Math.Max(rawRpm, _heldRpm - decay * dt);
                veh.CurrentRPM = _heldRpm;
            }
            else
            {
                _heldRpm = rawRpm;
            }
        }
    }
}
