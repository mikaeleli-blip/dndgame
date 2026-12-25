"""Draws the icons of choices.txt for the character screens. Names that start with "own-" are ours (own/, drawn by own.py). The rest needs https://github.com/game-icons/icons and cairosvg, Pillow.
usage: python3 build.py <folder of game-icons/icons>"""
import collections, glob, io, os, sys
import cairosvg
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.join(HERE, '../../Assets/Adventure/Characters/Resources/CharacterBuilder/Art')
OUT = os.path.join(ART, 'Icons')
SIZE = 96

source = {}  # icon -> (author, file); a few names are used by two authors: lorc and delapouite first
for f in sorted(glob.glob(sys.argv[1] + '/**/*.svg', recursive=True)):
    author = os.path.relpath(f, sys.argv[1]).split(os.sep)[0]
    name = os.path.basename(f)[:-4]
    if author != 'badges' and (name not in source or author in ('lorc', 'delapouite') and source[name][0] != 'lorc'): source[name] = (author, f)

for f in glob.glob(os.path.join(HERE, 'own', '*.svg')): source[os.path.basename(f)[:-4]] = ('own', f)

chosen, prefix = collections.OrderedDict(), ''
for number, line in enumerate(open(os.path.join(HERE, 'choices.txt')), 1):
    line = line.strip()
    if not line or line[0] == '#': continue
    if line[0] == '[':
        prefix = line[1:-1]
        continue
    entries, icon = line.rsplit('=', 1)
    if icon not in source: sys.exit('line %d: no icon "%s"' % (number, icon))
    for e in entries.split():
        entry = (prefix + '.' if prefix else '') + e
        if entry in chosen and chosen[entry] != icon: sys.exit('line %d: %s has two icons' % (number, entry))
        chosen[entry] = icon

os.makedirs(OUT, exist_ok=True)
used = sorted(set(chosen.values()))
for f in glob.glob(OUT + '/*.png'):
    if os.path.basename(f)[:-4] not in used: os.remove(f)
for icon in used:
    # White on black: the brightness is the shape.
    big = Image.open(io.BytesIO(cairosvg.svg2png(url=source[icon][1], output_width=SIZE * 3, output_height=SIZE * 3, background_color='black'))).convert('L')
    shape = big.resize((SIZE, SIZE), Image.LANCZOS)
    white = Image.new('RGBA', (SIZE, SIZE), (255, 255, 255, 0))
    white.putalpha(shape)
    white.save(os.path.join(OUT, icon + '.png'))
with open(os.path.join(OUT, 'map.txt'), 'w') as f:
    for entry in sorted(chosen): f.write(entry + ' ' + chosen[entry] + '\n')

links = {}
for line in open(sys.argv[1] + '/license.txt'):
    if line.startswith('- '):
        name, _, rest = line[2:].strip().partition(',')
        links[name.lower().replace(' ', '-')] = (name, rest.split(' - ')[0].strip(), 'CC0' in line)
for folder, name in (('lucasms', 'lucas'), ('andymeneely', 'andy-meneely'), ('zeromancer', 'zeromancer')):
    links.setdefault(folder, links.get(name, (folder.capitalize(), '', False)))
by = collections.defaultdict(list)
for icon in used: by[source[icon][0]].append(icon)
own = by.pop('own', [])
with open(os.path.join(ART, 'CREDITS.txt'), 'w') as f:
    f.write('ICONS (Art/Icons)\nFrom https://game-icons.net, licensed CC BY 3.0 (https://creativecommons.org/licenses/by/3.0/) unless marked CC0.\n'
            'Changes made: white on a transparent background, drawn at %dx%d; one icon can stand for several entries (Icons/map.txt).\n' % (SIZE, SIZE)
            + 'Written by Tools/Icons/build.py. For the credits page of the game: "Icons by %s, game-icons.net, CC BY 3.0".\n' % ', '.join(links.get(a, (a, '', 0))[0] for a in sorted(by)))
    for author in sorted(by, key=lambda a: -len(by[a])):
        name, link, free = links.get(author, (author, '', False))
        f.write('\n%s%s%s (%d)\n%s\n' % (name, ', ' + link if link else '', ' - CC0' if free else '', len(by[author]), ', '.join(by[author])))
    f.write('\nOUR OWN ICONS (%d), drawn for this game by Tools/Icons/own.py; no credit needed\n%s\n' % (len(own), ', '.join(own)))
    f.write('\nEVERYTHING ELSE in Art (glass, parchment, ring, wreaths, buttons) is original work made for this game.\n')
print(len(chosen), 'entries,', len(used), 'icons,', len(own), 'our own,', len(by), 'authors')
print('no link:', [a for a in by if a not in links])
