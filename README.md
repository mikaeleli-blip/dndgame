# dndgame

## Adventure reference

Browse the [fifth-edition compendium](Compendium/README.md) for
[rules](Compendium/rules/README.md), [spells](Compendium/spells/README.md),
[equipment](Compendium/equipment/README.md), [magic items](Compendium/items/README.md),
[races](Compendium/characters/races/README.md) and [classes](Compendium/characters/classes/README.md).
These are design references and JSON catalogs.
See [sources and licenses](Compendium/SOURCES.md).

## World map

Built on the standalone **world map** (from the simulation project's `map-only` branch): the hand-drawn fantasy
world as a Unity map: 8192 × 4096 km of 3D terrain (1 km heightmap) with coasts,
lakes, rivers, forests, deserts and snowy peaks, that fades into a parchment map as you zoom out, and a strategy-map
camera to move around it.

It is static: no clock, weather, clouds, simulation or UI. The terrain is coloured for high summer
(`WorldBootstrap.DayOfYear`, one number to change).

## Open it
Unity **6000.6.5f1** with URP 17.6. Open the folder in Unity Hub and press Play. On first open the editor script sets up
URP and creates `Assets/Scenes/WorldMap.unity`; the map boots from code. The first import compresses the 8K map
textures, which takes a few minutes once.

## Use the map in another project
1. The project needs URP (`com.unity.render-pipelines.universal`, see `Packages/manifest.json`).
2. Copy `Assets/WorldMap/` and `Assets/StreamingAssets/World/` into it.
3. Put `WorldBootstrap` on an empty GameObject in a scene, or use **World Map → Create World Map Scene**.

The setup leaves an existing render pipeline and build scene list alone: it only makes a URP asset when the project has
none, and only creates the scene by itself when the build has no scenes.

For your own code (namespace `WorldMap`, units are km, x east, z north):
- `WorldData.Current`: `HeightAt`, `IsWater`, `LakeDepthAt`, `BiomeAt` (`Biome`, `BiomeInfo.Name`), `SlopeAt`,
  `MeanTemperatureAt`, `SeasonalRangeAt`, `PrecipitationAt`, `TemperatureNow`, `LatitudeAt`, `Rivers`
- `WorldData.Current.DisplayY(x, z)`: height of the drawn surface, to place things on the terrain;
  `Raycast(ray, out hit)`: the point under the mouse
- `MapCamera`: `LookAt(km, distance)`, `ShowWholeWorld()`, `Mode` (Auto / Terrain / Parchment),
  `MapCamera.CurrentDistance`; set `MapCamera.PointerBlocked` from your UI so the map ignores the wheel and drags over
  your panels
- `MapView.HeightScale` (vertical exaggeration, 4) and `MapView.Parchment` (0 terrain … 1 parchment)

## Controls
| | |
|---|---|
| Move | WASD / arrows, or drag with the right mouse button (Shift = faster) |
| Zoom | Mouse wheel (towards the cursor), + / −, Page Up / Page Down |
| Rotate | Q / E or drag with the middle mouse button, R = north up |
| Whole world | Home |
| Map mode | P: Auto (parchment when zoomed out) / Terrain / Parchment |

## Layout
- `Assets/WorldMap/Scripts` – world loading and queries (`WorldData`), terrain and river rendering, the map camera,
  the bootstrap
- `Assets/WorldMap/Editor` – first-open setup (URP, scene) and texture import settings
- `Assets/WorldMap/Resources/Shaders` – terrain and river shaders (URP HLSL)
- `Assets/WorldMap/Resources/World` – baked colour map, parchment map, splat map, lake depths, shore distances
- `Assets/StreamingAssets/World` – heightmap (16-bit, 4 bands), climate grids, biome map, rivers, `world.json`
- `Tools/WorldGen` – the world generator (C#/.NET 8)

## Rebuilding the world
```
python Tools/build_world.py
```
Needs the .NET 8 SDK and Python 3 with numpy + pillow. The generator reads `Tools/WorldGen/source_map.png`
(the hand-drawn continents: beige = land, blue = water, inked peaks = mountain ranges) and painted climate
regions in `Tools/WorldGen/regions/` (e.g. `desert.png`, white = desert, world-aligned, any size), then copies the
results into `Assets/WorldMap/Resources/World` and `Assets/StreamingAssets/World`.
