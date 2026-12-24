# What Unity 6000.6.5f1 UI Toolkit can do for the character sheet

How sure each line is:
- **C** compiled: used by the code in `src/`, built against the real 6000.6.5f1 assemblies with 0 warnings (editor and player).
- **U** checked: Unity's own USS validator, run from the real assembly, accepts it (`usscheck.sh`).
- **A** read from the assembly: value, enum or method body in the real 6000.6.5f1 DLL or its XML.
- **D** only documented: Unity's 6000.6 manual says so; not tried here.
- **?** not verified by anything here. Look at it in the editor before relying on it.

The letters are about the API, its syntax and the limits marked with them. Costs without a letter are general UI Toolkit knowledge, not
measured here.

Nothing here has been **seen running**. There is no Unity editor in this workspace: C and U prove that the API and syntax exist, not
how the result looks. Look at every block once in Play mode.

## The brief can be widened
`BRIEF.md` says box-shadow and backdrop filters are missing. `box-shadow` is indeed no property, but 6000.6 has:
- `filter: drop-shadow(x y blur colour)`, which follows the transparent shape of the element and its children (U, D)
- `backdrop-filter: blur(8px)`, frosted glass over the map (U, D). URP and screen-space panels only; this game is both.

Use baked shadows for things that stand in great number (cards, rows), the filter for a few large ones.

## Decision table

| Effect | How to do it here | Cost | Pitfalls | Sure |
|---|---|---|---|---|
| Ornate frame | PNG + `-unity-slice-left/top/right/bottom: 48` + `-unity-slice-scale: 0.5px` | 1 element | Slices are integers **without** unit, the scale is a length **with** `px`. Shadow baked into the PNG needs its own margin inside the slice | U |
| Frame with a repeating edge | `-unity-slice-type: tiled` | More quads | Edge art must repeat | U; look ? |
| Tiled paper, linen | `background-repeat: repeat; background-size: 512px 512px` (also `round`, `space`) | One quad per tile (A), so no 16 px tiles over the full screen | Seamless art needed | U |
| Large page texture | One `*_bg.png`, `background-size: cover` | One texture slot. 1920x1080 is about 2 MB in BC7, 8 MB uncompressed | Sides in multiples of 4 | U; sizes calculated |
| Tint art per class | `-unity-background-image-tint-color` on white or grey art | Free | Multiplies: it can only darken. Draw emblems white | U |
| Gradient | Baked PNG, `GradientBox` (vertex colours), or `ShapeElement` (Painter2D) | GradientBox: 4 vertices | **USS `linear-gradient()` is rejected in 6000.6**; it comes in 6.7 (D) | C, U |
| Shadow or glow round a shape | `filter: drop-shadow(0 4px 8px rgba(0,0,0,.5))`; a coloured one is a glow | Renders the subtree to a texture | One `filter` per element: a second class replaces it, it does not add. Several functions in one line are fine | U, D |
| Desaturate, sepia, hue | `filter: grayscale(100%)`, `sepia`, `hue-rotate(90deg)`, `contrast`, `invert`, `opacity`, `tint(colour)`, `blur(4px)` | As above | The enum has exactly these, `drop-shadow` and custom (A). `brightness` and `saturate` are on Unity's "what's new" page but **not in this build** | U, A |
| Blur the map behind the sheet | `backdrop-filter: blur(8px)` + half-transparent background | One full capture + blur: use it once | Manual: no USS transition on it, URP only, not on world-space panels | U, D |
| Own filter | `FilterFunctionDefinition` + material, `filter: filter("path" 10px)` | One pass or more | Needs a shader asset | A, D |
| Own shader on an element | `-unity-material`, made with UI Shader Graph (URP) | Breaks batching from other materials | The .shadergraph must be made in the editor. Hand-written shaders: ? | A, D |
| Hexagon, shield, diamond, banner | `ShapeElement` | A few hundred vertices, once | Children are not cut to the shape; hit area stays the rectangle | C |
| HP ring | `RadialArc` | New mesh on each change | | C |
| Slots, hit dice | `PipRow` | One element for the whole row | Write the number too | C |
| Round corners | `border-radius: 8px` or `50%` | Free | `border-style` does not exist: solid only | U |
| Picture in a round frame | Parent `overflow: hidden; border-radius: 50%` | Stencil: can break batches per level, 7 levels at most (D) | Hard edge; soft masks do not exist (D). Better: draw the frame over the edge | U, D |
| Picture in any shape | Parent `overflow: hidden` + SVG as its background | Stencil | See SVG. Safer: bake the shape in the PNG's alpha | D |
| SVG at run time | Not needed; use PNG | | Import needs the vector graphics module, which this project's `Packages/manifest.json` does not list. SVG text, filters and pixel masks are not supported (D) | ? |
| Own font | `.ttf`/`.otf` in Resources, `-unity-font-definition: resource("CharacterBuilder/Fonts/Name")` | One 1024 px atlas per font and weight | See Fonts | U, A |
| Fallback characters | `FontLibrary.Get("Title", 9, "Body")` | | From code only | C |
| Letter and word spacing | `letter-spacing: 2px; word-spacing: 3px` | Free | No `line-height`, `text-transform` or `font-variant`: use upper case in C# and a small-caps font | U |
| Text shadow | `text-shadow: 0 2px 4px rgba(0,0,0,.6)` | Free (same quad) | One only. Reaches no further than the font's padding | U |
| Text outline | `-unity-text-outline: 1px rgb(40,24,10)` | Free | Eats into thin strokes at small sizes ? | U |
| Text that fits | `-unity-text-auto-size: best-fit 18px 40px` | Extra layout | For long character names | U |
| Per-letter effects | `TextElement.PostProcessTextVertices` | Per repaint | | A |
| Hover colour | USS `transition-property: border-color, background-color` | Tiny | No `cubic-bezier()`; the named easings incl. `ease-out-back` and `ease-out-elastic` work | U |
| Hover movement | `HoverLift` manipulator | Transform only | No USS transition on `translate` or `scale` of the same element | C |
| Page entrance | `Motion.Enter(cards)` | Transform + opacity | Before the page is shown | C |
| Keyframe animation | `-unity-animation-clip` exists | | Experimental in 6.6, released in 6.7 (D). Do not use | U, D |
| Dust, embers | `MoteField` | Mesh rebuilt 30 times a second, 9 vertices per mote | UI Toolkit has no particles (D) | C |
| Animated sprite | Change `style.backgroundImage` or `backgroundPositionX` from `schedule.Execute(...).Every(80)` | One repaint per frame | | A |
| Tooltip | `Tip` + `TooltipLayer` | | `VisualElement.tooltip` works in the **editor only** (A) | C |
| Sound | `UiSound.Track(root)`; the game sets `UiSound.Play` | | UI Toolkit has none itself | C |
| Aspect ratio | `aspect-ratio: 1` | Free | Only a number; `16 / 9` is rejected | U |
| Class colours | USS variables `--class: ...` on a root class, used with `var(--class)` | Free | USS variables cannot be set from C#: switch classes | U; C# limit D |

Not in USS (each one rejected by the validator): `box-shadow`, `clip-path`, `mix-blend-mode`, `gap`, `grid`, `z-index`, `calc()`,
`line-height`, `em`, `hsl()`, `border-style`, `text-transform`, `position: sticky`, more than one `text-shadow`.
Selectors have no `::before`/`::after`: add a real child element. Draw order is tree order.

## Fonts
- **@fontsource has only .woff and .woff2** (checked: cinzel, eb-garamond 5.3.1). Unity reads .ttf/.otf. Convert: `python3 woff2ttf.py in.woff out.ttf`.
- Take the `latin` file. For both fonts it has − – — × ½ and the Icelandic letters. `latin-ext` holds only the other letters: use it as a fallback.
- One file per weight. Give each weight its own file and leave `-unity-font-style: normal`; bold on a regular file is not a real bold cut.
- Ship the OFL text beside the font. If the licence names a Reserved Font Name, a converted file may count as a modified version.
- `FontAsset.CreateFontAsset(Font)` uses 90 pt, padding 9, SDFAA, 1024x1024, growing as characters are needed (A). `FontLibrary` does the same with other padding.
- The importer's "Include Font Data" must stay on, or the asset cannot be made (A, Unity's own warning text).

## Textures
- The repository has no .meta files, so `Editor/CharacterArtImport.cs` sets everything. The name says the kind: `_bg` compressed, `_tile` wraps, `_mip` mipmaps, else exact pixels.
- 9-slice sizes go in USS, not in the importer, because the pictures are plain textures.
- Draw icons at 2x the size they have at 1920x1080, so they stay sharp at 4K. Use `_mip` when a picture is shown at under half its size.
- Resources paths have no extension: `resource("CharacterBuilder/Art/frame")`.

## Performance
- One draw call holds at most **8 textures** (A: `TextureSlotCount`, highest value Eight).
- Small textures are packed in a shared atlas and cost no slot. The default limit is **64 x 64** (A), smaller than our icons: call `PanelEffects.ShareIcons(settings)` in `CharacterScreen.Configure` for 256.
- The atlas refuses textures that are readable, too large, or have another filter mode than its own (A). The importer sets what it needs.
- Move with `translate`, `scale`, `rotate`; never animate `width`, `height`, `left` or `top` (D). `UsageHints.DynamicTransform` must be set before the element is in the panel (A); the blocks do this.
- `Painter2D.fillGradient` makes a ScriptableObject and a texture on **each** repaint (A): fine for a still emblem, wrong for an animated one.
- `opacity: 0` still draws; use `display: none` (D).
- Rectangular `overflow: hidden` is cheap, rounded uses the stencil (D).

## Building blocks (`src/`, namespace `Adventure.Characters.UI`)

| File | Use |
|---|---|
| `Tween.cs` | `Tween.Run(element, 0.3f, t => ...)`, `Ease.OutCubic/InOutSine/OutBack/Linear` |
| `Motion.cs` | `Motion.Reduced`, `Motion.Track(root)` (class `.reduced-motion`), `Motion.Enter(elements)` |
| `KeyboardFocus.cs` | `KeyboardFocus.Track(root)`: class `.keyboard-focus` while the keyboard is used |
| `HoverLift.cs` | `card.AddManipulator(new HoverLift(4) { OnLift = t => glow.style.opacity = t })` |
| `Tooltip.cs` | `root.Add(new TooltipLayer())` once; `row.AddManipulator(new Tip("Arcana", "INT +3, proficient +2", focusable: true))` |
| `RadialArc.cs` | `new RadialArc()`, `SetValue(hp / (float)max)`, `Segments` |
| `ShapeElement.cs` | `new ShapeElement(ShapeKind.Shield)`: Hexagon, HexagonFlat, Octagon, Diamond, Shield, Banner |
| `PipRow.cs` | `new PipRow(count: 2, filled: 2, diamonds: true)`, `Set(2, 1)` |
| `GradientBox.cs` | `GradientBox.Vertical(top, bottom)` |
| `MoteField.cs` | `new MoteField(40, color)` |
| `FontLibrary.cs` | `Get`, `Apply`, `Missing` (which characters a font lacks), `Dispose` |
| `PanelEffects.cs` | `DropShadow`, `BlurBehind`, `ShareIcons` |
| `UiSound.cs` | `UiSound.Track(root)`, `UiSound.Play = cue => ...` |
| `Editor/CharacterArtImport.cs` | Import settings for `Resources/CharacterBuilder/Art`, with a re-check on a fresh clone |
| `uss/Blocks.uss` | Example styles; colours and sizes come from `--arc-*`, `--shape-*`, `--pip-*` |

When putting them in the game:
1. Copy the `.cs` files to `Assets/Adventure/Characters/UI/`, `CharacterArtImport.cs` to an `Editor` folder.
2. In `CharacterScreen.Attach`, on `root` (not on `screen`, which is cleared): `Motion.Track`, `KeyboardFocus.Track`, `UiSound.Track`, and add one `TooltipLayer`. `Attach` runs again when the document makes a new root, so make a new layer there.
3. `Motion.Reduced` is not saved anywhere. There is no operating-system setting for it in the API used here; the game needs its own option.

## Tools
- `./make.sh` and `./make.sh player`: compile `src/`. Last result: 0 warnings, 0 errors, both.
- `./usscheck.sh file.uss` or `./usscheck.sh -e "filter: blur(4px)"`: checks declarations with Unity's validator. Not checked: selectors and whether assets exist. The game's own style files Builder.uss and Slides.uss pass (787 declarations).
- `test/`: tooltip placement (200,000 random positions stay on screen) and easing ends, run against the real DLL.

## Sources (Unity manual for 6000.6, read December 2026 as stored copies)
[New in 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/whats-new/unity66) ·
[Built-in filters](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-uss/uss-filter/built-in-filters) ·
[Backdrop filters](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-uss/uss-filter/backdrop-filter) ·
[Masking](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-uss/uie-masking) ·
[Vector graphics](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-ui-renderer/work-with-vector-graphics) ·
[UI Shader Graph](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-uss/ui-shader-graph) ·
[Fonts and graphics](https://docs.unity.com/en-us/engine/6000.6/manual/best-practice-guides/bpg-uiad-index/graphic-and-font-assets-preparation) ·
[Performance](https://docs.unity.com/en-us/engine/6000.6/manual/best-practice-guides/bpg-uiad-index/optimizing-performance) ·
[State of UI Toolkit in 6.7](https://discussions.unity.com/t/state-of-ui-toolkit-in-unity-6-7/1736756) (gradients, keyframes, particles, soft masks)
