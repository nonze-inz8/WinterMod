# ❄️ WinterMod (v1.0.0)

**Author:** NONZE  
**Game:** Nuclear Option 0.35 (Unity 6)  
**Framework:** BepInEx 5.4.x (x64)

> **⚠️ AI Disclaimer:** Generative AI was used to assist with parts of the C# codebase, texture processing logic, and documentation for this mod.

---

## 📖 Overview

**WinterMod** is a complete winter overhaul for **Nuclear Option 0.35 (Unity 6)**. It transforms terrain, roads, runways, buildings, ground vehicles, and weather into a cohesive winter battlefield with dynamic snowfall, storms, cold-air exhaust steam, vehicle tracks, and an in-game settings menu (**F7**).

---

## ✨ Features

- **Winter World & Terrain:** Snow-covered landscapes, frozen shorelines, bare frosted trees, snow-covered city lawns, and a matching winter tactical map.
- **Winterized Roads & Runways:** 1:1 UV-safe winter asphalt with soft snow shoulders, crisp lane markings, and frosted runways without broken intersections or missing segments.
- **Realistic Vehicle & Building Snow:** Natural windblown snow and hoarfrost on upper decks and roofs, uniform frost and slush across all wheels and tracks, preserved dark details (vents, hatches, grilles, gun barrels), and clean crew uniforms.
- **Dynamic Winter Weather (12 Presets):**
  - *Auto* (synced to the game clock), *Mission Default*, *Clear*, *Overcast*
  - *Light Snow*, *Snowfall*, *Heavy Snow*, *Blizzard*, *Whiteout*
  - *Ice Fog*, *Thundersnow*, and *Fog*
  - Real cloud cover, wind, visibility fog, drifting ground snow, moody storm skies, and lightning flashes.
- **Atmospheric Effects:** Cold-air white exhaust steam from engines and vehicles, snow kicked up by explosions/rotor wash/wheels, canopy frost, and vehicle tracks left in the snow.
- **Submarine / Underwater Safe:** Snowfall, ground drift, blizzard clouds, weather fog, and winter color grading automatically pause whenever the camera goes underwater, keeping submarine views clean and natural.
- **In-Game Settings Menu (`F7`):** Live sliders and toggles for snowfall density, flake size, wind, weather presets, time of day, world snow cover, visual effects, and low-performance mode.
- **Optimized & Fast Loading:** Reduced particle overhead and cached textures on disk so maps load quickly after the first launch. Cache updates automatically when the mod recipe changes.

---

## 📥 Installation

1. Install [BepInEx 5.4.x (x64)](https://github.com/BepInEx/BepInEx/releases) into your **Nuclear Option** folder.
2. Download **`WinterMod_v1.0.0.dll`** from the [v1.0.0 Release](https://github.com/nonze-inz8/WinterMod/releases/tag/v1.0.0).
3. Place `WinterMod_v1.0.0.dll` into:
   ```text
   ...\Nuclear Option\BepInEx\plugins\
   ```
4. Launch the game and press **`F7`** at any time to open the Winter settings window.

---

## 🛠️ Building from Source

Requires the **.NET 8 SDK** and a local installation of **Nuclear Option 0.35** with **BepInEx 5.4.x**.

1. Adjust the game path in `build.ps1` if your installation is not at `D:\Steam\steamapps\common\Nuclear Option`.
2. Run:
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\build.ps1
   ```
3. The compiled plugin will be written to `bin\WinterMod_v1.0.0.dll`.

---

## 🔗 Links

- **Releases:** <https://github.com/nonze-inz8/WinterMod/releases/tag/v1.0.0>

💬 **Feedback, bug reports, and suggestions are welcome!**
