# dndgame

## 5e combat sandbox

In Unity, choose **Adventure → Open Combat Sandbox** and press **Play**. The [standalone scene](Assets/Adventure/CombatLab/CombatSandbox.unity) uses four test creatures on a 50 × 50 ft board. Each of its 100 squares represents 5 ft. No campaign save is required.

- Use **Free play** to try attacks or **Turns** to track movement and actions. **Reset** restores the starting positions.
- Select an action and click a highlighted square. The arrow keys move the target cursor. Enter or Space confirms and Esc returns to movement.
- Press **B** to browse 232 combat and preparation spells. Select a spell, then choose a valid target. The [spell checklist](Compendium/spells/combat-checklist.md) describes the tabletop rules simplified for each cast.
- Try the knight’s longsword and shortbow, the wizard’s quarterstaff, the goblin’s scimitar and the orc’s greataxe.

The sandbox uses base casts, shared visual effects and preset combatants. It does not enforce class access, spell slots, material costs or upcasting. See [SRD attribution](Compendium/SOURCES.md).

For the Unity smoke tests, launch the editor with this project and add `-executeMethod Adventure.CombatLab.CombatLabEditor.Launch -combatBookCheck`. In a separate run, use `-combatFxCheck` instead of `-combatBookCheck` to test weapon and core spell impacts. The editor writes sample frames under `Temp`. To regenerate the checklist from a completed book test, run `node Tools/CombatAudit/checklist.cjs path/to/editor.log`.

## Roll a d20 in Unity

With the world map running, click **d20** in the upper left or press **F8**. Choose a roll type and normal, advantage or disadvantage. Use the − and + buttons to set your **total modifier** and the target. Press **Enter** or click **Roll d20**. Close with **Esc** or **F8**.

For example, choose Check, +6 and DC 15. A kept 9 succeeds. Select Advantage to roll two dice and keep the higher. If both advantage and disadvantage apply, select Normal. The panel keeps the last three results for this session. Clear removes them.

| Roll | What to enter | Result |
| --- | --- | --- |
| Check | Full check bonus and DC | Success or failure, plus a passive score preview |
| Attack | Attack bonus and AC | Hit, miss or critical hit |
| Save | Full saving throw bonus and DC | Success or failure |
| Initiative | Dexterity modifier and other applicable bonuses | Total for turn order |
| Death save | Applicable special modifiers only, normally +0 | One success, one or two failures, or regain 1 HP |

Each type remembers its own settings. The panel uses a modifier range of −30 to +50 and a target range of 0 to 60. It resolves individual rolls. Track HP, death save marks, damage, turn order and feature-specific overrides separately. See [the 2014 rules](Compendium/rules/d20.md) and [source credits](Compendium/SOURCES.md).

### Reuse and test

[D20.cs](Assets/Adventure/D20.cs) has no Unity dependency. Call `D20.Roll` with a die function returning 1 through 20 inclusive, or supply fixed faces to `D20.Resolve`. Passing both advantage flags cancels them. Supply a second face only when exactly one flag is set.

```csharp
using Adventure;

// Keep 14, add 3, hit AC 17.
var attack = D20.Resolve(RollKind.Attack, 3, 17, true, false, 8, 14);
// A level 5 character with Dexterity 16 and proficiency has a +6 bonus.
int modifier = D20.AbilityModifier(16) + D20.ProficiencyBonus(5);
var check = D20.Roll(RollKind.Check, modifier, 15, false, false,
    () => UnityEngine.Random.Range(1, 21));
```

Run `dotnet run --project Tools/D20Tests` with the .NET 10 SDK to test the resolver without Unity. The [panel](Assets/Adventure/D20Panel.cs) installs on the map camera after scene load. To reuse the map without the roller, copy only the map folders as described below.

## Make a character

With the map running, click **Characters** in the upper right or press **F7**. The builder makes a level 1 character
(D&D 5e 2014, SRD 5.1): Race, Class, Abilities, Background, Equipment, Spells for casters, Bio and Review. Go to any
slide at any time; the list shows what is missing, and every change is saved. **Finish** opens the character sheet.
Esc goes back.

- `Assets/Adventure/Characters`: the rules, no Unity code. `CharacterDraft` holds only the player's choices and is what
  is saved. `CharacterRules` gives the open choices (`Slots`), what is missing (`Validate`) and the finished numbers
  (`Compute`). `CharacterStore` keeps one JSON file per character in `Application.persistentDataPath/Characters`.
- `Characters/UI`: the UI Toolkit screen and slides; styles in `Characters/Resources/CharacterBuilder`.
- The sheet ("The Legend") is `CharacterSheetView` with `UI/Legend`; its styles are in `Legend.uss`. The class picks the scene,
  the medallions and the colours, the race picks the wreath: pictures in `Resources/CharacterBuilder/Art` as `scene_wizard`,
  `wreath_elf` and so on. `Icons/map.txt` says which
  icon each compendium entry uses; `Big` and `Small` hold the two drawings of it. All icons are stained glass in one style:
  the rules are in `Tools/Icons/glass/RULES.md`, the drawings in `Tools/Icons/glass/batches`. To change one, edit its drawing (or
  `Tools/Icons/choices.txt` for another icon) and run `Tools/Icons/build.py`. 979 are drawn from scratch, 35 build on shapes from
  game-icons.net (CC BY 3.0: the five authors in `CREDITS.txt` must be named in the game before a release). Fonts: Grenze and Alegreya Sans (OFL).
- `BuilderNumbers.cs`: standard array, point buy and starting gold. The SRD 5.1 does not have these; change them there.
- The choices come from the compendium JSON, so new races, classes and backgrounds appear without code changes.
- No feats at level 1: they come with levels.

### Level up

**Level up** on the sheet of a finished character opens the next level, up to 20: hit points (fixed or rolled), what the class
gives, the subclass, ability points or a feat, and spells. It works on a copy, so nothing changes until **Take level**.
Earlier levels can be changed there or on the builder's **Levels** page, which can also take the last level away.

- `CharacterDraft.Level` and `HitPointRolls` are saved; the choices stand with the others in `Choices`. `CharacterRules` walks the
  level rows of class and subclass (`AddClass`), so new classes in the compendium level up without code.
- Rules the compendium has only as text are in `CharacterRules.Exceptions`; what features do in play is in `CharacterSession`.
- One class per character: no multiclassing yet. The SRD has one subclass per class and one feat (Grappler).

### Play from the sheet

Click an ability, its save, a skill, initiative, an attack or a spell on the sheet to roll it with the character's own
bonus. Shift rolls with advantage, Ctrl with disadvantage, and both can still be added on the card afterwards. The right
mouse button keeps a hover text open. The hit point gem takes damage, healing, temporary hit points and death saves;
**Rest** does short and long rests. Spells use slots, features count their uses, and concentration and rage are shown at
the top of the ring. Most changes have **Undo**. Everything is saved in the character's file.

- `CharacterSession` (no Unity code) does the rules and returns a `RollCard` to show; `CharacterPlay` is the saved state and
  holds what is spent, not what is left. The sheet's side is `UI/Legend/CharacterSheetView.Play.cs`.
- The sheet applies by itself: disadvantage from armor and heavy weapons, critical hits, halfling Lucky, Savage Attacks, Great
  Weapon Fighting, rage, Disciple of Life. It does not know enemies: advantage against them because of a condition of yours is up to the game.

### Conditions and spells of the day

Conditions, exhaustion and potions that still work stand as plaques at the top of the ring; click one to see what it does. The
sheet applies them to every roll, to speed and to hit points. After a long rest clerics, druids, paladins and wizards can
choose their prepared spells again (the **Prepare spells** plaque).

- The game puts conditions on and takes them off: `CharacterSession.AddCondition("condition.poisoned")`, `RemoveCondition`,
  `Exhaust(levels)`. Effects are in `CharacterSession.Conditions.cs`.

### Magic items

All magic items of the compendium can be carried, but players get them from the game only. Attune to them (three at most), wear
them, spend their charges, cast their spells, drink potions, read scrolls and study tomes from the inventory. Bonuses to Armor
Class, saves, ability scores, attacks, damage, spells, speed and resistances count by themselves; everything else is in the
item's text. Charges come back after a long rest.

- An item's id says exactly what it is: `item.ring-of-protection`, but `item.flame-tongue|gear.longsword` and
  `item.spell-scroll-3rd|spell.fireball`. `CharacterRules.Forms(id)` lists all precise ids of an open one, for loot tables;
  `CharacterSession.Take(id, 1)` hands it over. `LiftCurse` is for Remove Curse.
- **Test**, at the lower left of a sheet, gives any item, money or condition. It is there only in the Unity editor
  (`CharacterSheetView.Test.cs`).

### Inventory

**Inventory** on the sheet (or a click on Gear) shows everything the character carries. Click a row to wear, ready, use,
unpack or drop it; Armor Class and attacks follow at once. Shots use ammunition, healing potions heal, and carried weight is
compared with Strength x 15 lb as a warning only.

- Finishing a character fixes its class, background and starting gear (`CharacterDraft.Started`): **Edit** has no Equipment
  page after that. Race, scores, choices, levels and spells can still be edited.
- The player cannot add items or money here: they come from the builder at the start and from the game after that. Loot,
  rewards and merchants call `CharacterSession.Take`, `Coins`, `Buy` and `Sell`.
- `CharacterInventory` (in `CharacterPlay`) holds the difference from the starting gear, so editing the character in the
  builder keeps what was found and bought. The rules are in `CharacterSession.Items.cs` and `CharacterRules.Items.cs`.
- Until the player changes armor, the sheet wears the best set by itself. The number of hands is not checked, and coins
  have no weight.

Test the rules without Unity: `dotnet run --project Tools/CharacterTests`.

## Adventure reference

Browse the [fifth-edition compendium](Compendium/README.md) for
[rules](Compendium/rules/README.md), [spells](Compendium/spells/README.md),
[equipment](Compendium/equipment/README.md), [magic items](Compendium/items/README.md),
[races](Compendium/characters/races/README.md), [classes](Compendium/characters/classes/README.md) and
[monsters](Compendium/monsters/README.md) (the whole SRD bestiary, challenge rating 0 to 30).
These are design references and JSON catalogs.
See [sources and licenses](Compendium/SOURCES.md).

### The compendium in the game

The game loads the compendium JSON at startup, before the first scene, into typed C# (`Assets/Adventure/Compendium`,
namespace `Adventure.Data`) and checks it. The console shows one line such as
`[Compendium] OK: 1945 entries (319 spell, 237 gear, ...)`, or the problems it found:
unknown kinds, keys with no C# field, wrong value types, duplicate ids and references to missing entries.
**Adventure → Check Compendium** runs the same check from the menu.

```csharp
using Adventure.Data;

var c = Compendium.Current;
var fireball = c.Get<Spell>("spell.fireball");            // Level 3, SchoolId "school.evocation"
var slots = c.Level("class.wizard", 5).Spellcasting.Slots(3);   // 2
foreach (var spell in c.SpellsFor("class.cleric")) { }
var sword = c.Get<Gear>("gear.longsword").Damage.Dice;    // "1d8"
```

The editor reads `Compendium/` in place. A player build copies its JSON into `StreamingAssets/Compendium` and
removes the copy afterwards. The build stops if the compendium has errors. A new kind of entry needs a C# class and a
line in `Compendium.Kinds`. A new key needs a field on its class, otherwise the check warns.

Check it without Unity (needs the .NET 8 or newer SDK):

```sh
dotnet run --project Tools/CompendiumCheck
```

It loads everything with the game's own C#, runs typed spot checks (Fireball, longsword, wizard slots, sneak attack
and more) and exits non-zero on any error or warning.

## World map

Built on the standalone **world map** (from the simulation project's `map-only` branch): the hand-drawn fantasy
world as a Unity map: 8192 × 4096 km of 3D terrain (1 km heightmap) with coasts,
lakes, rivers, forests, deserts and snowy peaks, that fades into a parchment map as you zoom out, and a strategy-map
camera to move around it.

The map stays static while you roll. The terrain is coloured for high summer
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
| Dice | F8 to toggle, Enter to roll while open, Esc to close |

## Layout
- `Assets/Adventure` – d20 rules and manual dice panel
- `Tools/D20Tests` – standalone resolver checks
- `Assets/Adventure/Compendium` – typed C# for the compendium, the loader and its checks, the build copy step
- `Tools/CompendiumCheck` – loads and checks the compendium outside Unity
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
