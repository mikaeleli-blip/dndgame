"""Draws the stained-glass icons of the character screens. usage: python3 build.py <folder of game-icons/icons> [icon names...]
Needs https://github.com/game-icons/icons, shapely, numpy, opencv-python, Pillow, playwright with Chromium, and rsvg-convert.
choices.txt says which icon an entry of the compendium uses; glass/batches/*.py draw the icons, with USE for colour variants
("name~red"); glass/RULES.md is the style. With names only those are drawn again; the list and the credits are always written."""
import collections, glob, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.environ['GAME_ICONS'] = os.path.join(os.path.abspath(sys.argv[1]), '')
sys.path.insert(0, os.path.join(HERE, 'glass'))
sys.dont_write_bytecode = True
import glass, run
from sheet import shots
from PIL import Image

ART = os.path.join(HERE, '../../Assets/Adventure/Characters/Resources/CharacterBuilder/Art')
OUT = os.path.join(ART, 'Icons')
SVG = os.path.join(HERE, 'glass', 'svg')  # not in git
SIZES = (('Big', '', 256), ('Small', '.small', 64))
file_name = lambda icon: icon.replace('~', '--')

chosen, prefix = {}, ''
for number, line in enumerate(open(os.path.join(HERE, 'choices.txt')), 1):
    line = line.strip()
    if not line or line[0] == '#': continue
    if line[0] == '[':
        prefix = line[1:-1]
        continue
    entries, icon = line.rsplit('=', 1)
    for e in entries.split():
        entry = (prefix + '.' if prefix else '') + e
        if chosen.setdefault(entry, icon) != icon: sys.exit('line %d: %s has two icons' % (number, entry))

drawings = {}
for f in sorted(glob.glob(os.path.join(HERE, 'glass/batches/b[0-9][0-9].py'))):
    batch = run.load(os.path.basename(f)[:-3])
    for name, draw in batch.ICONS.items():
        if name in drawings: sys.exit('%s is drawn twice' % name)
        drawings[name] = draw
    for entry, icon in getattr(batch, 'USE', {}).items():
        if entry not in chosen: sys.exit('%s: no entry %s' % (batch.__name__, entry))
        chosen[entry] = icon
missing = sorted(set(chosen.values()) - set(drawings))
if missing: sys.exit('not drawn: ' + ' '.join(missing))

used = sorted(set(chosen.values()))
again = [n for n in used if n in sys.argv[2:] or len(sys.argv) < 3]
os.makedirs(SVG, exist_ok=True)
traced = {}
for name in used:  # every one is composed, to know which old drawings are in it
    glass.TRACED.clear()
    icon = drawings[name]() if callable(drawings[name]) else drawings[name]
    traced[name] = set(glass.TRACED) | ({icon.old} if hasattr(icon, 'old') else set())
    if name not in again: continue
    icon.name = name
    if not getattr(icon, 'keep', False): icon.fit()
    sys.modules[type(icon).__module__].render(icon, SVG)
for folder, ending, size in SIZES:
    os.makedirs(os.path.join(OUT, folder), exist_ok=True)
    for f in glob.glob(os.path.join(OUT, folder, '*.png')):
        if os.path.basename(f)[:-4] not in map(file_name, used): os.remove(f)
    for k in range(0, len(again), 60):
        some = again[k:k + 60]
        for name, picture in zip(some, shots([os.path.join(SVG, n + ending + '.svg') for n in some], size)):
            if size > 64: picture = picture.quantize(256, method=Image.Quantize.FASTOCTREE, dither=Image.Dither.FLOYDSTEINBERG)
            picture.save(os.path.join(OUT, folder, file_name(name) + '.png'), optimize=size <= 64)
with open(os.path.join(OUT, 'map.txt'), 'w') as f:
    for entry in sorted(chosen): f.write(entry + ' ' + file_name(chosen[entry]) + '\n')

links = {}
for line in open(sys.argv[1] + '/license.txt'):
    if line.startswith('- '):
        name, _, rest = line[2:].strip().partition(',')
        links[name.lower().replace(' ', '-')] = (name, rest.split(' - ')[0].strip(), 'CC0' in line)
for folder, name in (('lucasms', 'lucas'), ('andymeneely', 'andy-meneely')): links.setdefault(folder, links.get(name, (folder.capitalize(), '', False)))
by, own = collections.defaultdict(set), []
for name in used:
    others = [t for t in traced[name] if not t.startswith('own-')]
    for t in others: by[os.path.basename(os.path.dirname(glass.src(t)))].add(t)
    if not others: own.append(name)
with open(os.path.join(ART, 'CREDITS.txt'), 'w') as f:
    f.write('ICONS (Art/Icons)\n%d of the %d icons are drawn from scratch for this game (Tools/Icons/glass). The others are built on shapes from\n'
            'https://game-icons.net, licensed CC BY 3.0 (https://creativecommons.org/licenses/by/3.0/) unless marked CC0.\n'
            'Changes made: redrawn as stained glass, with new colours, parts and details.\nWritten by Tools/Icons/build.py. For the credits page of the game: '
            '"Some icons are based on work by %s, game-icons.net, CC BY 3.0".\n' % (len(own), len(used), ', '.join(links.get(a, (a, '', 0))[0] for a in sorted(by))))
    for author in sorted(by, key=lambda a: -len(by[a])):
        name, link, free = links.get(author, (author, '', False))
        f.write('\n%s%s%s (%d)\n%s\n' % (name, ', ' + link if link else '', ' - CC0' if free else '', len(by[author]), ', '.join(sorted(by[author]))))
    f.write('\nEVERYTHING ELSE in Art (glass, parchment, ring, wreaths, buttons) is original work made for this game.\n')
print(len(chosen), 'entries,', len(used), 'icons,', len(again), 'drawn now,', len(own), 'from scratch,', len(by), 'authors; no link:', [a for a in by if a not in links])
