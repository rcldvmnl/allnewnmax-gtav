# Yamaha All New NMAX 155 Custom Build (GTA V Add-On)

Custom GTA V Legacy Add-On build of the **Yamaha All New NMAX** (`allnewnmax`) featuring 14" custom mags, smooth tires, lowered front forks, Thai-style rear stretch, purple titanium-style bolts, working LED headlights + DRL, and a ScriptHookVDotNet CVT rev-hang / reverse limiter script.

![Front 3/4 Preview](previews/preview_color_front.png)
![Left Side Preview](previews/preview_color_left.png)
![Rear Left Preview](previews/preview_color_rear_left.png)

## Build Highlights
- **Wheels & Brakes**: 14" glossy metallic black 5-spoke mags paired with smooth sport tires (`90/80-14` front, `100/80-14` rear), floating brake discs, and CNC carriers/spacers/axles.
- **Stance & Stretch**: `50 mm` lowered front suspension, `85 mm` Thai-style rear engine stretch with CNC engine mounts, chrome rear shock springs + black rear shock cylinders, and tuned drivable suspension rebound/compression.
- **Details & Lighting**: Purple bolts and side emblems, merged rear fender into `chassis`, working LED headlights (`carcols.meta` id `968`) + front DRL (`extralight_1`).
- **CVT Script (`scripts/AllNewNmaxCvt.cs`)**: Smooth high-RPM rev-hang roll-down and slow walk-back reverse speed limit (`ScriptHookVDotNet v3`).

## Included Files
- `allnewnmax/dlc.rpf` — Ready-to-install GTA V Add-On DLC pack (`83.8 MB`)
- `scripts/AllNewNmaxCvt.cs` — Optional SHVDN3 script for CVT high-RPM rev-hang & slow reverse
- `source/allnewnmax_edit.blend` — Compressed Blender 4.2 + Sollumz source project (`21.6 MB`)
- `previews/` — Blender render previews

## Installation (GTA V Legacy)
1. Copy the `allnewnmax` folder into:
   ```text
   Grand Theft Auto V\mods\update\x64\dlcpacks\allnewnmax\
   ```
2. Open `mods\update\update.rpf\common\data\dlclist.xml` in OpenIV (Edit Mode) and add before `</Paths>`:
   ```xml
   <Item>dlcpacks:/allnewnmax/</Item>
   ```
3. *(Optional)* Copy `scripts/AllNewNmaxCvt.cs` into `Grand Theft Auto V\scripts\` (requires `ScriptHookVDotNet` v3).
4. *(Optional Sound)* This build is configured in `vehicles.meta` for the `kc12r1200gsakrapovic` exhaust sound pack. If you don't have that sound pack installed, change `<audioNameHash>` in `allnewnmax\dlc.rpf\common\data\levels\gta5\vehicles.meta` to another sound hash (for example `PCJ`).
5. Launch GTA V and spawn with Menyoo / trainer using model name:
   ```text
   allnewnmax
   ```
