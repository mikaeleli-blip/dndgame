# The glass style: rulebook
Every icon is a small leaded window lit from behind: real things in jewel-coloured panes, held by dark lead. The owner chose this
style for ALL icons. Nothing may look like it came from another set. The strip on top of every sheet is the yardstick.
Look first: examples.png, sheet_b00.png (finished icons), sheet_parts.png (shared pieces), batches/demo.py (how code looks).

## How to work
1. Your list is lists/bNN.txt: `picture | what uses it`. Draw what the USES mean, not only the old name.
2. `python3 run.py look <name>` shows the old silhouette with numbered parts (0,1..), enclosed spaces (h0,h1..) and a grid.
3. Choose. Old drawing strong and clear: `auto()` with colours by meaning and hints. Dull, stiff or unclear: build it from parts.py
   and your own shapes. Never leave a weak drawing just because auto accepts it.
4. Write batches/bNN.py: `from glass import *`, `from parts import *`, ending with `ICONS = {'picture': function, ...}`.
   Use functions (or lambda), so one mistake does not stop the batch. A variant is named 'name~red'.
5. `python3 run.py bNN` or `python3 run.py bNN name1 name2`. LOOK at the sheet with Read. Fix. At least 3 rounds.
6. Do not edit glass.py, parts.py, approved_* or other batches. Something missing or broken: say it in your final report.
   Pieces only you need go into your own batch file.

## Tools (box 0..512, x right, y down)
- Shapes: `P("M..C..Z")` (absolute M L C Q Z), `S([(x,y),(x,y,1)])` smooth closed shape (1 = sharp corner), `circ(x,y,r,ry)`, `box(x0,y0,x1,y1)`,
  `Polygon`, `star(x,y,R,r,n)`, `tube(points, widths)` for limbs, tails, branches, horns.
- Leads: `line((x,y),..)` smooth, `bow(a,b,bend)`, `rays(x,y,[angles])`, `across(points,[.3,.6],width)` over a tube. A lead must cross the shape
  completely or meet another lead, else it does nothing.
- `i=Icon(name, focus=(190,140))`, then back to front: `i.add(shape, colours, leads, group=)`. Later shapes cut into earlier ones.
  Colours go from near the light to far. `i.behind(..)` aura under everything, `i.cut(lines)`, `i.paint_at((x,y),'gold')`, `i.mark(shape)` dark paint.
- `i.put(sword(), x, y, size, rot=30, flip=True, col={'gold':'steel'}, cuts=False)`: size is the longest side; `grip=True` puts the handle at x,y.
- `figure('strike', tunic=.., cloak=..)`: POSES run strike cast stand kneel leap fall sneak, or 11 joints of your own. Hands: `figure.hands(pose)`
  gives them in the figure's own box: do the same scaling for a weapon, or place it by eye.
- `auto(name, main, loose, ground, focus=, panes=, part={2:'gold'}, hole={0:'gold'}, nocut=(1,), cuts={0:[lines]}, at=[((x,y),'ruby')],
  region=[(shape,colours)], drop=(5,), bold=6, bridge=8, tilt=20, invert=True, back=)`. See its help text. auto returns an Icon: add to it.
  Outline drawings: fill the spaces with `hole` or `ground`, or they look like wire. Subject is the hole (white disc around it): `invert=True, back=..`.

5b. Entries that share a picture but differ in kind (dragon scale mail by dragon, resistance potions by damage type, belts by giant, elemental gems)
   should get colour variants: add 'name~red' to ICONS and `USE = {'item.dragon-scale-mail-red': 'own-dragon-scale-mail~red', ...}` at the end of
   your file (entry -> icon). The plain name must exist too. lists/ shows up to 10 users; all of them: grep ' <picture>$' in the game's map.txt
   (Assets/Adventure/Characters/Resources/CharacterBuilder/Art/Icons/map.txt, read only).

## Fixed numbers (the engine does these; never imitate them by hand)
Outer lead 11 units, inner lead 11 (1.2 px at 54), colour #0b1020, sheen line, shading along the leads, cloud texture, light streak, glow.
run.py moves and scales every icon to fill 472 of 512 (92%). Cream, straw, gold, bone, paper and peach skip the shading: they are the hot spots.
You decide: 6-30 panes (best 9-20), 3-6 colours. Smallest useful pane is about 25x25. Smallest gap or mark 9 wide.

## Light and contrast
- One light, upper left (190,140), unless the subject shines itself: then focus = the flame, orb, wound or eye.
- Light panes near the focus, deep panes far away. Give 3-4 steps of one colour (gold, amber, brown), not one colour, not a rainbow.
- One focal point in cream, straw or gold: the blade edge, eye, core, gem. The eye must land there first.
- Where they are shown: 46-66 px straight on light PARCHMENT with no disc (most seen), on dark navy glass, and 21-26 px on parchment.
  Every icon must read on both light and dark. The outer lead helps on parchment; a violet, indigo, navy or night subject needs a pale rim (lilac, ice, sky) or a gold
  accent. Never use night or navy as the main colour, only as the inside of something.
- Main subject and what is behind it differ in brightness AND colour.

## Colour by meaning (light -> deep)
| | | | |
|---|---|---|---|
| fire | cream gold amber flame ruby | cold | cream ice sky azure cobalt |
| lightning | cream straw gold amber, azure sky behind | thunder, sound | ice lilac violet cobalt |
| acid | straw lime leaf | poison | lime leaf emerald moss, bone skull |
| necrotic, undead | bone; lime emerald petrol purple around | radiant, holy | cream straw gold amber |
| force, arcane | ice sky violet purple, gold star | psychic, mind | pink magenta violet |
| healing | cream cross or heart, mint leaf emerald | blood, life | pink rose ruby wine |
| nature | lime leaf emerald moss | water | aqua teal azure petrol |
| air | cream fog ice aqua | earth | tan copper brown umber |
| illusion | lilac pink aqua violet | charm | pink rose magenta |
| protection | aqua sky azure cobalt, gold | shadow, stealth | lilac violet purple, night inside |
| steel | cream ice steel slate | gold, brass | straw gold amber brown |
| wood | wood brown cocoa | leather | copper leather brown |
| cloth | ruby, azure, emerald or violet ramp | stone | fog stone rock |
| bone, teeth | cream bone straw | paper | cream paper straw |
| skin | peach tan (also bronze cocoa) | fur | fur brown umber, or steel slate |
| fiend, hell | gold flame ruby wine | celestial | cream gold, ice wings |
| fey | mint pink lilac leaf | time, luck | gold amber, teal |

People: vary skin tones (peach+tan, tan+bronze, bronze+cocoa) and hair across your batch.

## Composition
- One idea, one big subject, at most two helpers (spark, drops, trail). If it needs explaining, it is wrong.
- Long things (sword, wand, arrow, staff) lie at 30-45 degrees, head to the upper right, and may be drawn 1.3x thicker than life.
- Give it motion or attitude: lean, turn, swing, smoke, a trail. Straight and symmetrical only for shields, faces, emblems.
- Pictures with the same subject (six potions, eight shields) must differ in SHAPE and colour, not colour alone.
- Leads follow the form: folds, joints, blade ridge, or rays from the light. Never a lead through an eye or a face's middle features.

## Forbidden
Frames, discs or tiles behind the subject (a moon or window that belongs to the scene is fine). Text, letters, numbers. Own gradients, filters,
outlines or colours outside the palette. One-colour blobs. Pictogram dolls. Modern things (guns, screens, plastic, traffic signs, medical
logos): use the medieval version. Known characters or logos. Copying a particular artist's or game's icon.

## Small version (21-26 px beside text)
Made by itself: panes with the same `group` melt into one flat colour with an ink outline. Aim for 2-4 groups. If it is mush, set `i.small=[(shape,'ruby'),
(shape,'gold')]` with a simpler drawing in the same coordinates (back to front, shapes must not overlap: use .difference).

## Checklist for every icon
1. At 54 on the disc: named in half a second without reading the label?  2. Next to the yardstick strip: same family, as rich, as bright?
3. A hot spot, light and deep panes?  4. Fills its box, no crumbs, no cracks?  5. Readable at 21, or at least one clear shape?
6. Would the owner say "wow"? Warnings (!) on the sheet are hints: fix or have a reason. A sword may be "airy"; a blob may not be flat.

## Known limits
Big flat areas with no inner lines need your own `cuts`. Faces under 150 units wide: only eyes and a mouth, no more. figure() has mitten hands and
a plain face; at most two people in an icon. Icons built with auto come from game-icons.net (CC BY 3.0): traced_bNN.txt records them for the credits.
