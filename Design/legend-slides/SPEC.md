# Builder slides: engineer's spec
Units = px at 1920x1080. `x,y,w,h` is the element's box. All art is baked at 2x or more; the size here is the size to DRAW.
The exact source of every number is `slides/src/<slide>.py`: `A(x,y,w,html)` text, `I(file,x,y,w)` picture, `nine(file,x,y,w,h,slice)` plate. Rebuild: `cd slides/src; python3 <slide>.py` (writes html + png and prints texts that overflow or are under 15 units).
Sample character: Ilvarin Dusk, High Elf Wizard, base Str 8 Dex 14 Con 13 Int 15 Wis 12 Cha 10, race Dex +2 Int +1.

## Shared
Fonts: G = Grenze (600, 800, 900), A = Alegreya Sans (500, 700).
| Role | Font | Colour |
|---|---|---|
| Stage heading "Choose your ..." | G600 34 | #ffd98a |
| Giant title | G900 226, shrinks to fit | #fff0c8 |
| Parchment title | G900 58-62 | class ink, wizard #2b2466 |
| Parchment heading + 2 px rule (#3f3357, 35%) | G800 38 | class ink |
| Row name / small heading | G800 21-25 | class ink on parchment, #fff0c8 on stage |
| Body on parchment | A500 17-18 | #2a2347 |
| Body on stage | A500 17-20 | #d3e2e2 / #e3ecea |
| Count, caption, link | A700 17-18 | #17606f; incomplete #a3222c |
| Big numbers | G900 70 (rows 40) | #a3372f on parchment, #ffe39a on stage |
| Placeholder | A500 | #6a5f55 on field, #7d9fae for the name |

Draw order: slide_bg 0,0 1920x1080 > parchment > sill 0,902 1920x44 > slide content > buttons.
Parchment: `parchment_side` 1140,0 780x960 (paper starts x 1200) · `parchment_wide` 560,0 1360x960 (from x 620) · `parchment_low` 560,0 1360x960 (from x 620, y 336).
Bottom: status strip centred 330,953 w1240 (label A500 18 #cfe0e0, value G800 20 #fff0c8, "–" when unknown). Gems x = 330 + 150*i: `step_done`/`step_todo` 30x38 at y 1012, `step_now` 36x46 at y 1008. Label x+36 (current x+42), y 1016: G600 20 done #efe3c2, todo #b9cdd0; current G800 21 #ffd36b (larger collides with the next gem). Missing badge 22x22 at x+17,1004: #b3242f, 1.5 border #ffd9b0, white A700 15.
Next: `plaque_next`, h56, right edge 1872, y 1008. Missing text: right-aligned to 1872, y 1058, A500 16 #ffc9a0. Back: `plaque_btn` 40,1016 h42.

9-slice, file px, `-unity-slice-scale: 0.5px`: `card`, `card_on`, `card_dark` 48 on all four sides · `plaque_warn` 48 left/right, 0 top/bottom · `finish` 96 left/right, 0 top/bottom. The others are in art/slices.txt.

Selected = `skill_on` / `card_on` / `gear_on` AND `tick.png` (27-30). In a selected skill plate the tick is at 18,15 and the text moves from x 29 to x 50.
Purple selected row: #d9cfe6, radius 8. Row lines: #3f3357 at 22%. Scrollbar 7 wide: track #cbbb93, thumb #7a5a2a.
Text field: #fbf3dc, 2 px border #8f7f63, radius 5, padding 7/12; focus border #c98a24.
Mock CSS that needs another form in Unity: `brightness(.8)` = image tint rgb(204,204,204); round picture = rounded overflow with the ring over the edge; grey Finish = `filter: grayscale(75%)` plus tint; the gold rule on Bio fades by gradient = bake it or use GradientBox. USS has no line-height: check wrapped text.
Icons: art/Icons/<id>.png, white, tinted #fff3d2 on a lens. `chip()` = chip_<class> at 1.22 x size, icon at 0.6 x size.

**Picker** (any choice whose options do not fit as plates; race_picker.png): `card_dark` 988,250 462x640, beside the plate that opened it. Title G600 34, one help line, search 1018,346 w402, rows 58 high from y 402 (lens 58, name G800 21, facts A500 17), hover #1d4a62. Scrolls. Click picks and closes; Esc or a click outside closes. Blocked rows: 55% opacity, reason in words in place of the facts. For a wide-parchment slide open it to the left of the plate, over the parchment.

## 1 Race: race.png, race_picker.png
- Title 40,112 w560, fit 226 down to about 100 ("Dragonborn", "Half-Elf"). Flavour text 52,352 w440 A500 20.
- Large round: centre 1000,361, scale .82. `race_scene_<r>` 623x623 clipped round, then `wreath_<r>` and `ring` both 902x787 at 549,0.
- Nine `racewin_<r>` 124x220 at x 24+122*i, y 692, tint 80%; chosen 136 wide, x-6, y 670, no tint. Names y 912 w132, G600 18; chosen G800 20 #ffd36b. More than nine races: horizontal scroll in x 0-1130. No own art: use the human window and scene.
- Parchment x 1462 w410: bonuses y 76, facts y 154, Subrace y 216 with plates 206x58 at y 260, Traits y 330 with rows from y 380 (chip 42), choices y 738, plates y 786, captions y 846.
- No subrace: leave the block out and move the rest up. More than 6 traits or 2 choices: the area y 216-890 scrolls.
- Empty: no race chosen = all nine windows at full brightness, title "Race", large round shows `ring` alone, parchment says "Choose a race to see its traits and choices."
- Flavour lines (new text, not from the SRD): only the elf line is written.

## 2 Abilities: abilities.png (placing), _done, _pointbuy, _roll
- Ring centre 610,404, full sheet size: scene_<class> 230,24 760x760; `ring_dim` over it while a pool or points counter shows; wreath and ring 60,-36 1100x960; object_<class> 310,660 600x200.
- Medallions: angles 214,180,146,-33,2,34 at radius 392. round_<class> 184, main ability prime_<class> 256. Name y-48 (main -66), modifier G900 58 (78), "score 16". Plaque 116x42 at y+46 (+64): "15 + 1 race" on `plaque_on`, else "13 placed".
- No value: `gear_on` 236 behind at 70%, "–", "no value yet"; plaque 132 wide "empty", or "Place here" while a token is held.
- Tokens 118 (`token`, used = `token_spent`): 3x2, centres x 482/610/738, y 306/434; number G900 46, #2a1f4b, used #7d98a6. Held: `gear_on` 180 behind at 55%. Heading y 196, hint y 508. Click a token then a medallion, or drag. Clicking a filled medallion gives its value back.
- All placed with array or roll: remove `ring_dim` and tokens so the scene lights up (abilities_done.png). Clicking a medallion brings them back.
- Point buy and Custom: `btn_round` 48 at x±84 beside the plaque; `btn_round_off` when it cannot move. Centre: points left G900 170, y 250. Custom: no number in the centre, scene lit.
- Parchment x 1262 w608: title y 80, method plates y 158 (widths 212/162/112/140, chosen +22), help y 226, then blocks from y 300. Dice 58 at pitch 52, rows 66, two columns 312 apart; dropped die = `die_spent_n`; total G900 40.
- "Roll again" asks in place: "Throw these values away?" with two buttons.
- Before rolling: centre shows one `plaque_next` "Roll 4d6 six times"; no tokens.
- No class: the needs block says "Choose a class to see which abilities it uses."

## 3 Spells: spells.png, spells_partial.png
- `book_spread` 414,78 1484x834, drawn over the sill. Left page x 488 w612, right page x 1204 w626, usable y 118-850.
- Left column: up to three tabs at y 150/300/450, number G900 78, "of 6" G600 26, name G600 25; active on `card_on` 30,y-10 372x140. Done = tick, otherwise "3 to go" #ffc9a0. The tab decides what the left page lists. Casting numbers y 626.
- Left page: heading y 118 with count, search 488,170 w300, school filter lenses 41 from x 792 pitch 38.5 (tooltip = school name; active one gets a gold ring), rows 70 high from y 240: lens 62, name G800 22, facts A500 17, right side "Add" / tick + "In your book" / "Book is full". Use a ListView, fixed height 70.
- Right page: cantrips row, lens 82 (image 95), centres x 1282+157*i, y 208; a racial cantrip is last, labelled with its source, and not counted. Spellbook 3x2: lens 104 (image 120), centres x 1308+209*i, y 428/658; name y 498/728; plaque 120x42 below. Prepared: `gear_on` 152 behind + `plaque_on` "✓ Prepared". Empty place: `gear_off` + "Empty".
- Lens = `school_<name>` with `spell.<id>` icon at .58.
- Classes without a book: heading "Spells known" or "Prepared", no Prepare plaques. More than 6 spells: 4 columns, lens 84, row 175; more than 8: scroll.
- No spells at level 1: this step is not in the bar.

## 4 Equipment: equipment.png, equipment_partial.png, equipment_shop.png
Package
- Choice cells, centres 300,250 / 840,250 / 300,575 / 840,575. Two options: 221 roundels at ±130; three: 163 at -182/0/+182. "or" G600 26 between. Name y+98 G800 25, facts y+126 A500 17, two lines at most.
- `gear_on` + icon #fff6dc + tick; not chosen `gear_off` + icon #a9bcc2, name #c3d2d4.
- Four or more options, or an option with its own choice (arcane focus): one roundel opens the picker. Fifth and sixth choice: scale cells .8 in 3 columns; beyond that scroll x 0-1130, y 130-780.
- Shelf: items stand on the sill, centres x 330+200*i, y 850, chip_<source class or neutral> 116, coin 124; names y 912. Nothing given: "Only the choices above".
- Parchment x 1262: mode plates y 70, "In a fight" y 178, "What you carry" y 398 (weight of capacity), rows from y 452; long lists scroll.
Shop
- Stage: coin 36,142 176; gold G900 130 at 216,140; rest y 258. Basket heading y 346, rows 62 from y 398, "Return" 456 w116; list scrolls in y 394-836. Empty: "Nothing bought yet."
- `parchment_wide`, x 684 w1186: mode y 70, search 684,144 w330, categories y 136 (scroll sideways), rows 67 from y 206: chip 48, name, facts, weight right-aligned at x 1494, price G800 23 at x 1624, minus 1658, count, plus 1762. In basket: purple row. Cannot afford: `btn_round_off` and price followed by "too dear". Not proficient: said in #a3222c.

## 5 Review: review.png, review_missing.png
- Ring scale .80, centre 610,352; medallions 88% of sheet size. Rose 40,598 236 (hit points G900 104), shield 966,604 212. Name 270,706 w700 fit 118. Line y 826. Six numbers on the sill y 908.
- Parchment x 1262 w608: title y 76 "Ready to play" / "Almost there". Missing: one `plaque_warn` h42 per item, pitch 48, from y 146: what is missing on the left, step on the right, click goes there. More than 4: show 4 and "3 more" that opens the rest.
- Groups: gem 32 (`step_done`, or `step_now` if incomplete), name G800 25, Edit, text A500 17 with picks in #17606f bold. Scroll when longer than y 890.
- Finish: `finish` 1548,984 330x84, G800 31. Blocked: grey, not clickable, reason under it.
- The status strip repeats what the ring shows; it can be hidden on this slide.

## 6 Background: background.png, background_many.png
- Title 42,120 fit 150. One background: round picture 547 at centre 344,598, ring scale .72. Several: centre 344,532, scale .60, and a strip of 124 roundels at x 98+112*i, y 850 (chosen `gear_on` with its picture 66 inside, others `gear_off`), names y 912, horizontal scroll in x 0-600. No own art: `background` icon on the roundel and slide_bg with `ring` as the large picture.
- Column 1 x 794 w470: gains y 76, languages y 236 with plates 232 wide y 284 opening the picker, feature y 392, text A500 17.5 (scroll below y 880).
- Column 2 x 1322 w548: tabs y 126 with counts (active: 4 px underline #c98a24), cards from y 178, h52 one line / h72 two lines, gap 5, scroll. Optional: never counts as missing.

## 7 Bio: bio.png, bio_empty.png, bio_long.png
- Name field 44,124 w1640, no box; G900 196 shrinking to about 74 at 60 characters. Caret 5 wide #ffd36b. Gold rule y 312, quill icon 1700,172 150. Empty: "Write a name" #7d9fae; the only required field.
- `compass` 50,360 520x520, centre 310,620. Labels at radius 144, G800 23: #1c1540 on Lawful, Neutral and Chaotic Good and on Neutral; #fff8e0 on the others. Chosen: `compass_on` same box, rotated 45 degrees per step clockwise from Neutral Good; Neutral = `compass_on_centre`. Hit test by angle; inside radius 78 = Neutral. Click again to clear.
- `parchment_low`. Looks x 684 w456: six fields 144x40, pitch 156/76, from y 418; Appearance y 570 h112; Deity y 718. Character x 1184 w686: four areas 337x78, pitch 349/118; Backstory y 656 h196. Long text scrolls inside its field.
- Text picked on Background shows as placeholder (#6a5f55); the empty mock shows it dark, which is wrong. Race age and height ranges are placeholders too.

## New art (in art/, pixel size)
race_scene_<9>.jpg 1360 · racewin_<9>.png 310x550 · bg_acolyte.jpg 1360 · slide_bg.jpg 2880x1620 · parchment_side 1560x1920, _wide and _low 2720x1920 · book_spread 3060x1720 · sill 3840x88 · step_done/now/todo 88x112 · school_<8> 240 · gear_on/off 480 · token, token_spent 224 · die_1..6, die_spent_1..6 128 · compass, compass_on, compass_on_centre 1040 · coin 340 · btn_round, btn_round_off 96 · tick 72 · ring_dim 760 · card, card_on, card_dark 320x200 · plaque_warn 328x84 · finish 680x168. PNG unless marked.
Sources: slides/src/races.py (scenes), slides/src/parts.py (everything else). `card_on` and `btn_round` are wizard/navy; other classes need a tinted or re-baked version.
