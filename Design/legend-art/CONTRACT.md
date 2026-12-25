# The Legend: art and code contract
Chosen design: /home/claude/design/heroic/sheet.png (class.png for the builder). Everything in "sheet units" = px at 1920x1080.
The owner's monitor is 2560x1440, so bake at 2x units unless noted. Glass renderer: /home/claude/design/heroic/src/glasslib.py
(shapely pieces -> chromium passes -> numpy shading). Existing drawings: src/scene.py, src/classes.py (12 narrow class windows).

Final art folder: /home/claude/design/art/  (later copied to Assets/Adventure/Characters/Resources/CharacterBuilder/Art/)
Names are lower case. Classes: barbarian bard cleric druid fighter monk paladin ranger rogue sorcerer warlock wizard.
Races: dwarf elf halfling human dragonborn gnome half-elf half-orc tiefling (file names use half_elf, half_orc).

| File | Units (position on the sheet) | Notes |
|---|---|---|
| sheet_bg.jpg | 0,0 1920x1080, baked 2880x1620 | outer glass + dark sea + bottom shade, neutral teal/navy, NO class art |
| scene_<class>.jpg | 580,24 760x760 (centre 960,404), baked 1536x1536 | the round scene, drawn to R=380 so the brass ring covers its edge; square, no alpha |
| ring.png | 410,-36 1100x960 | brass limb and apex star only, transparent |
| wreath_<race>.png | 410,-36 1100x960 | race motif climbing both sides of the ring, transparent; drawn UNDER ring.png |
| object_<class>.png | 660,660 600x200 | the class's object lying at the foot of the ring (wizard: open book), OVER the ring, transparent |
| window_<class>.png | 462x922, baked 924x1844 | tall arched window of the same scene for the class slide |
| lancet_<class>.png | 94 wide, all 848 tall, baked 188x1696 | narrow class window (the slide shows the lower part) |
| round_<class>.png / prime_<class>.png | 184x184 / 256x256 | ability medallion / the main ability, in the class colours |
| chip_<class>.png, pip_<class>.png, pip_spent.png | 60x60, 44x56 | icon backing; spell slot gem full / empty |
| wing_l.png, wing_r.png | 0,0 and 1140,0 780x900 | parchment |
| rose.png, rose_spent.png, shield.png, plaque*.png | as in src/sheet.py | shared |
| Icons/<name>.png | white 64x64 on transparent | from game-icons (CC BY 3.0), tinted in USS |

Per-class module: /home/claude/design/art_src/classes/<class>.py with
  PALETTE = dict(deep='#..', main='#..', light='#..', accent='#..', ink='#..')  # ink = heading colour on parchment, >= 7:1 on #f1e4c0
  LIGHTS = [(x,y,radius,gain), ...]            # in scene units, centre (0,0) of the disc at (380,380)
  def scene(P, cx, cy, R, clip): ...           # fills the whole disc; must also look right when clip is a tall arch
  def object_(P, x, y, s): ...                 # the object at the foot, about 560 wide, 170 tall at s=1
Rules of the look: bold simple shapes that read at a glance, one clear focal object, strong light behind it, facetted
light/dark halves, lead lines of varied width, warm-against-cool colour, brass accents, a horizon or architecture that tells where
this class belongs. The wizard scene is the quality bar. No people, no faces, no real-world religious or national symbols,
nothing copied from existing games or books.
Behind the medallions (ability circles cover: centres at angles 214,180,146,-33,2,34 degrees on radius 392) keep detail low;
the focal object lives within radius ~230 of the centre, and the bottom 90 units are hidden by object_ and the ring.
