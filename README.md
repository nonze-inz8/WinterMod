# WinterMod

**Version 1.0.0** · BepInEx 5 plugin for Nuclear Option

WinterMod turns every map of Nuclear Option into a realistic winter.
Terrain, buildings, vehicles, roads and runways get snow and mud. Weather is snow-only, with presets that change over time.
The mod adds Christmas lights and giant festive decorations, and all of it is set up in one modern in-game menu.
It keeps the game's own sky, haze and lighting and adds winter effects on top. The result stays clean, with no flicker.

---

## Key Features

### 1. Winter Terrain

* **Snow Cover:** Snow covers the ground, with exposed mud and soil in furrows and on slopes. You can set how much snow, how bright it is and how dark the mud is.
* **Snow Relief:** Drifts and deeper shading give the snow volume instead of a flat white layer.
* **Frosted Trees:** Deciduous crowns become bare and snow-covered.
* **Shore Ice:** Ice forms along coastlines and lake shores.
* **Runways & Taxiways:** Snow banks build up along the edges, with slush in the middle.
* **Growing Snow:** Ground snow thickens during long snowfalls and thins out in clear weather.
* **No Grass:** Instanced grass is hidden under the snow, which also saves GPU time.

### 2. Snow on Objects

* **Buildings & Bunkers:** Roofs, ledges and earth-covered bunkers are covered with snow that follows the real geometry. This includes static-batched and tiled meshes.
* **Ground Vehicles:** Snow lies on top surfaces and mud on the lower hull.
* **Winter Camouflage (optional):** Ground vehicles are repainted in white winter camo.
* **Winter Tactical Map:** The in-game map is recolored to match the season.

### 3. Weather System (Snow Only)

12 presets: **Auto**, **As in Mission**, **Clear**, **Overcast**, **Light Snow**, **Snowfall**, **Heavy Snow**, **Blizzard**, **Whiteout**, **Ice Fog**, **Thundersnow** and **Fog**.

* **Auto Mode:** The weather changes on its own with the game clock. Transitions are smooth and take about 10 seconds.
* **Live Snowfall:** Up to 70,000 snowflakes surround the camera. Density, flake size and wind drift can be adjusted live.
* **Blizzard Clouds & Ground Drift:** Strong wind blows snow along the ground, and blowing snow clouds pass through the scene.
* **Visibility:** The game's own fog is thickened according to the preset instead of being replaced, so the original picture is kept.
* **Thundersnow:** Lightning flashes during snowstorms.
* **Game Weather Override (optional):** The presets can also drive the game's own cloud cover, wind and visibility.

### 4. Winter Look

* A URP color grade made for snow, adapting to the current weather: richer contrast, cool shadows, warm sunlit snow and a soft glow.
* Strength is adjustable, or the grade can be turned off completely.

### 5. Effects

* **Snow Dust:** Dust from rotor downwash, low passes, impacts and collapses becomes snow.
* **Snow Explosions:** Ground blasts throw up snow.
* **Gear Spray:** Aircraft rolling on or skimming the ground kick up snow.
* **Vehicle Tracks:** Ground vehicles leave ruts in the snow.
* **Off-road Slowdown:** Ground vehicles move slower off-road in snow (adjustable).
* **Canopy Frost:** Frost builds up on the cockpit glass at altitude and in blizzards, seen from the cockpit view.

### 6. Christmas Garlands

* **Buildings:** Lights run along the real top edges of buildings. They work on U-shaped walls, arched hangars and snow-covered bunker mounds. Height is measured from the actual terrain, so strings never float in the air or lie around concrete pads.
* **Vehicles:** Lights wrap around the hull of ground vehicles and follow the vehicle.
* **Destruction-aware:** When a building or vehicle is destroyed, its garland disappears with it.
* **Animated:** Four colors chase each other. Brightness and the share of decorated buildings are adjustable, and there is a night-only option.

### 7. Giant Winter Decorations

* **23 Object Types:** Christmas Tree, Silver Tree, Fir Grove, Snowman, Gift Pile, Candy Cane, Bauble, Gingerbread House, Snowflake Monument, Light Arch, Reindeer, Sleigh, Lantern, Nutcracker, Bells, Candles, Igloo, Cocoa Mug, Gingerbread Man, Wreath, Penguin, Stocking and Santa Hat.
* **Huge & Physical:** The objects are built at a large scale, around 50 m for a tree. They have solid colliders, so aircraft crash into them, and they are indestructible.
* **Default Layout Included:** A ready-made decoration layout is embedded in the DLL, so it works out of the box for everyone.
* **In-game Editor:** Place objects where the camera looks, then select, move, raise or lower, rotate, rescale or delete them.
* **Camera Coordinates:** Global camera coordinates and heading are shown, with a copy button.
* **Stable Placement:** Positions are stored in global coordinates, so objects never jitter or drift with the game's floating origin.
* Your layout is saved to `BepInEx/config/winter_decor.txt`. You can restore the default layout with one click.

### 8. Modern Settings Menu (F7)

* A clean, minimal window with tabs: **Snowfall**, **Weather**, **World**, **Effects**, **Objects**, **Garlands**, **Decor** and **System**.
* **Quick Presets:** Light, Deep Winter, New Year and Blizzard.
* **Time of Day:** Control the time of day directly from the menu.
* **10 Languages:** English, Russian, Spanish, German, French, Portuguese, Chinese, Japanese, Korean and Turkish. The default language comes from your system.

### 9. Performance

* **Texture Cache:** Generated winter textures are cached in `BepInEx/cache/winter`. After the first launch, maps load almost instantly.
* **Background Processing:** Heavy work runs on worker threads, and resources are prepared once at game start.
* **Low-Performance Mode:** Halves particles, clouds and tracks for weaker PCs.
* **Multiplayer-safe:** All effects are visual only and do not affect gameplay sync.

---

## Installation

### Prerequisites

* [BepInEx 5.4.x (x64)](https://github.com/BepInEx/BepInEx/releases) installed in your game directory.

### Setup

1. Download the latest `WinterMod.dll` from the [Releases](https://github.com/Nonze/WinterMod/releases) section.
2. Navigate to your Nuclear Option installation folder:

```
...\Steam\steamapps\common\Nuclear Option\BepInEx\plugins\
```

3. Place `WinterMod.dll` into the `plugins` folder.
4. Launch the game. The first map load builds the texture cache and can take a little longer; later loads are fast.
5. Press **F7** in-game to open the settings.

---

## Configuration

All settings can be changed live in the F7 menu. They are also stored in:

```
BepInEx/config/winter.mod.cfg
```

| File | Purpose |
|---|---|
| `BepInEx/config/winter.mod.cfg` | All mod settings |
| `BepInEx/config/winter_decor.txt` | Your decoration layout |
| `BepInEx/cache/winter/` | Texture cache (safe to delete; it is rebuilt automatically) |

---

## Compatibility

* Works in singleplayer and multiplayer. Every player sees their own winter; the host does not need the mod.
* The menu hotkey can be changed with `MenuKey` in the config.

---

## Changelog

### 1.0.0

* First public release.
* Garlands follow the real building outline, with height measured from the terrain.
* Decorations are solid and indestructible.
* Full English UI with 10 languages.
