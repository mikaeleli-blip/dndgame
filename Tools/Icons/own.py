"""Our own icons, drawn as shapes: writes own/*.svg (white on black, 512x512). build.py takes them like the others."""
import math, os
HERE = os.path.dirname(os.path.abspath(__file__))
def P(a, r, cx=256, cy=256): a = math.radians(a); return cx + r * math.cos(a), cy + r * math.sin(a)
def f(*xy): return ' '.join('%.1f' % v for v in xy)
def path(d, extra=''): return '<path d="%s" %s/>' % (d, extra)
def cut(d, w=0): return path(d, 'fill="#000" stroke="#000" stroke-width="%s" stroke-linejoin="round"' % w)
def poly(pts, extra=''): return path('M' + 'L'.join(f(*p) for p in pts) + 'Z', extra)
def g(inner, t): return '<g transform="%s">%s</g>' % (t, inner)
def save(name, *parts):
    open(os.path.join(HERE, 'own', 'own-%s.svg' % name), 'w').write('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"><path d="M0 0h512v512H0z"/><g fill="#fff">%s</g></svg>\n' % ''.join(parts))
GAP = 'stroke="#000" stroke-width="16" stroke-linejoin="round" paint-order="stroke"'

def ribbon(points, widths, n=60):
    """A tapering band along a smooth curve (Catmull-Rom) through the points."""
    p = [points[0]] + list(points) + [points[-1]]; L, R = [], []
    S = []
    for i in range(len(points) - 1):
        a, b, c, d = p[i:i + 4]
        for k in range(n):
            t = k / n
            S.append(tuple(.5 * (2 * b[j] + (c[j] - a[j]) * t + (2 * a[j] - 5 * b[j] + 4 * c[j] - d[j]) * t * t + (3 * b[j] - a[j] - 3 * c[j] + d[j]) * t ** 3) for j in (0, 1)))
    S.append(points[-1])
    for i, (x, y) in enumerate(S):
        x0, y0 = S[max(0, i - 1)]; x1, y1 = S[min(len(S) - 1, i + 1)]
        l = math.hypot(x1 - x0, y1 - y0) or 1; u = i / (len(S) - 1) * (len(widths) - 1); j = min(int(u), len(widths) - 2)
        w = (widths[j] + (widths[j + 1] - widths[j]) * (u - j)) / 2
        L.append((x - (y1 - y0) / l * w, y + (x1 - x0) / l * w)); R.append((x + (y1 - y0) / l * w, y - (x1 - x0) / l * w))
    return L + R[::-1]

# Fireball: a burning ball, its flames streaming upward
save('fireball', path('M256 498C134 498 50 420 50 306C50 246 74 204 70 146C100 166 118 190 124 216C142 172 132 122 158 66C176 92 188 112 194 140C220 104 226 58 270 10C274 62 306 88 318 134C334 112 338 88 334 58C376 96 388 150 384 204C398 188 406 168 406 144C446 192 462 246 462 306C462 420 378 498 256 498Z'),
     '<circle cx="256" cy="326" r="128" fill="none" stroke="#000" stroke-width="16"/>',
     cut('M262 226C304 270 336 300 330 348C324 396 290 416 254 416C214 416 184 390 184 350C184 318 202 304 210 278C222 292 228 300 236 304C240 276 240 254 262 226Z'),
     path('M258 324C278 348 286 356 282 374C278 392 266 398 254 398C240 398 228 388 228 372C228 358 238 352 242 342C246 350 248 352 251 354C254 344 253 336 258 324Z'))

# Magic Missile: three darts of force on curved paths
def dart(x, y, a, s, tail):
    body = poly(ribbon([(-tail, 26), (-tail * .55, 15), (-40, 0)], [0, 26, 46])) + poly([(-58, 0), (-12, -50), (96, 0), (-12, 50)]) + cut('M-16 0L2 -16L42 0L2 16Z')
    return g(body, 'translate(%s %s) rotate(%s) scale(%s)' % (x, y, a, s))
save('magic-missile', dart(384, 104, -40, 1.2, 330), dart(400, 300, -40, 1.05, 330), dart(196, 150, -40, .95, 200),
     *[poly([(x, y - r), (x + r * .26, y - r * .26), (x + r, y), (x + r * .26, y + r * .26), (x, y + r), (x - r * .26, y + r * .26), (x - r, y), (x - r * .26, y - r * .26)]) for x, y, r in ((60, 60, 38), (450, 440, 40), (96, 440, 24))])

def sword(L=330, w=46, guard=150, scale=1):
    """Point up, the guard at y 0."""
    b = poly([(-w / 2, 0), (-w / 2, -L + w * .9), (0, -L), (w / 2, -L + w * .9), (w / 2, 0)])
    b += cut('M0 -%s L4 -24 L-4 -24Z' % (L * .74), 5)
    b += path('M%s -4Q%s 6 %s -14L%s 18Q%s 32 0 28Q%s 32 %s 18L%s -14Q%s 6 %s -4Z' % (-guard * .3, -guard * .4, -guard / 2, -guard / 2 + 6, -guard * .3, guard * .3, guard / 2 - 6, guard / 2, guard * .4, guard * .3))
    b += '<rect x="-11" y="26" width="22" height="70" rx="6"/>' + cut('M-14 46L14 38M-14 66L14 58M-14 86L14 78', 6) + '<circle cx="0" cy="112" r="20"/>'
    return g(b, 'scale(%s)' % scale)

# Flame Tongue: a sword with a burning blade
save('flame-tongue', path('M256 372C170 372 124 316 128 250C130 212 152 194 154 158C176 174 184 188 186 206C200 172 184 134 206 92C214 60 236 40 262 14C262 52 284 66 296 94C308 76 308 62 304 42C340 74 344 116 334 158C344 154 352 144 356 128C386 164 392 204 388 248C384 322 338 372 256 372Z'),
     g('<path d="M-36 4L-36 -276L0 -334L36 -276L36 4Z" fill="#000"/>' + sword(312, 48, 176), 'translate(256 372)'),
     cut('M166 250C164 290 176 316 200 336C190 304 196 284 188 256C182 272 176 270 166 250Z'), cut('M346 238C350 282 338 312 312 336C322 306 314 280 322 250C330 262 338 258 346 238Z'))

# Eldritch Blast: crackling rays out of an unearthly eye
def bolt(a, r0, r1, w, z):
    pts = [(r0, -w), (r0 + (r1 - r0) * .3, -w * .7 - z), (r0 + (r1 - r0) * .36, -w * .5 + z * .6), (r0 + (r1 - r0) * .68, -w * .3 - z * .5), (r1, 0),
           (r0 + (r1 - r0) * .62, w * .5 + z * .1), (r0 + (r1 - r0) * .56, w * .5 - z * .2 + 6), (r0 + (r1 - r0) * .3, w * .8 + z * .9), (r0 + (r1 - r0) * .24, w * .7), (r0, w)]
    return g(poly(pts), 'translate(166 346) rotate(%s)' % a)
save('eldritch-blast', bolt(-45, 96, 460, 34, 24), bolt(-14, 100, 330, 20, 18), bolt(-76, 100, 330, 20, 18), *[bolt(a, 118, 172, 12, 6) for a in (30, 75, 120, 165, 210, 250)],
     '<circle cx="166" cy="346" r="112"/>', cut('M72 346Q166 250 260 346Q166 442 72 346Z'), '<circle cx="166" cy="346" r="42"/>', cut('M166 308Q184 346 166 384Q148 346 166 308Z'))

# Spirit Guardians: three spirits circling
def spirit():
    s = path('M256 24C306 24 336 58 338 104C340 140 330 158 344 186C318 184 306 178 298 168C288 192 262 204 226 200C176 194 120 214 84 262C82 190 122 136 178 124C178 66 204 24 256 24Z')
    return s + cut('M222 96Q236 82 250 100Q240 116 222 96Z') + cut('M306 96Q292 82 278 100Q288 116 306 96Z') + cut('M264 124Q276 134 264 154Q252 134 264 124Z')
save('spirit-guardians', *[g(spirit(), 'rotate(%s 256 268)' % a) for a in (0, 120, 240)], '<circle cx="256" cy="268" r="30"/>')

# Entangle: thorny vines coiling up from the ground
def leaf(x, y, a, s=1): return g(path('M0 0C6 -56 60 -84 122 -66C112 -10 60 24 0 0Z', GAP) + cut('M14 -8L88 -46', 9), 'translate(%s %s) rotate(%s) scale(%s)' % (x, y, a, s))
def thorn(x, y, a, s=1): return g(poly([(-20, 6), (20, 6), (5, -48)]), 'translate(%s %s) rotate(%s) scale(%s)' % (x, y, a, s))
v1 = ribbon([(104, 470), (170, 384), (336, 312), (346, 200), (212, 158), (204, 72), (296, 40)], [78, 68, 62, 56, 46, 32, 6])
v2 = ribbon([(414, 470), (346, 392), (176, 320), (160, 200), (250, 140)], [76, 66, 58, 44, 10])
save('entangle', poly(v2), thorn(146, 262, -90), leaf(150, 212, -140, 1.05), leaf(388, 410, -12, .95), poly(v1, GAP), thorn(368, 270, 84), thorn(180, 104, -84), leaf(352, 170, -10, 1.15), leaf(132, 420, -150, .95), path('M30 466Q256 424 482 466L482 500L30 500Z', GAP))

# Deflect Missiles: a raised hand, an arrow glancing off it
hand = ''.join('<rect x="%s" y="%s" width="48" height="%s" rx="24"/>' % r for r in ((252, 96, 190), (306, 56, 220), (360, 74, 210), (414, 124, 170)))
hand += path('M252 240L462 240L462 340C462 430 420 490 350 490C290 490 262 452 238 404L186 326C172 300 200 276 222 294L252 326Z')
def arrow(L): return path('M-%s -13L-70 -13L-70 13L-%s 13Z' % (L, L) + 'M-84 -48L4 0L-84 48L-64 0Z') + ''.join(poly([(x, 0), (x - 30, -38), (x - 4, -38), (x + 26, 0), (x - 4, 38), (x - 30, 38)]) for x in (-L + 6, -L + 50))
save('deflect-missiles', hand, cut('M303 250L303 232M357 250L357 232M411 250L411 232', 12), g(arrow(236), 'translate(226 216) rotate(36)'),
     *[g(poly([(-9, -30), (9, -30), (0, -92)]), 'translate(236 214) rotate(%s)' % a) for a in (-8, -92, -122)])

# Vorpal Sword: the blade that takes the head
skull = path('M256 22C340 22 392 74 390 142C389 180 372 200 356 214L352 262L160 262L156 214C140 200 123 180 122 142C120 74 172 22 256 22Z')
skull += cut('M170 142C170 118 226 118 232 148C234 176 212 184 196 182C178 180 170 168 170 142Z') + cut('M342 142C342 118 286 118 280 148C278 176 300 184 316 182C334 180 342 168 342 142Z') + cut('M256 180L240 212L272 212Z', 4) + cut('M206 262V232M239 262V232M273 262V232M306 262V232', 9)
save('vorpal-sword', g(skull, 'translate(28 -8) rotate(9 256 150)'), g(sword(330, 50, 150, 1.0), 'translate(142 352) rotate(76)'),
     path('M172 420L344 392L372 492L140 492Z'), cut('M206 446L340 424L342 432L208 454Z'), *[path('M%s %sq13 22 0 32q-13 -10 0 -32z' % p) for p in ((404, 404), (440, 440), (416, 466))])

# Dispel Magic: a magic circle broken in two
star = ''.join('L' + f(*P(-90 + 144 * i, 158)) for i in range(5))
ring = '<circle cx="256" cy="256" r="204" fill="none" stroke="#fff" stroke-width="42"/><path d="M%sZ" fill="none" stroke="#fff" stroke-width="28" stroke-linejoin="round"/>' % star[1:]
crack = [(330, -20), (262, 118), (306, 170), (226, 262), (282, 316), (200, 410), (214, 540)]
save('dispel-magic', '<defs><clipPath id="a"><path d="M-40 -20L%sL-40 540Z"/></clipPath><clipPath id="b"><path d="M560 -20L%sL560 540Z"/></clipPath></defs>' % (('L'.join(f(*p) for p in crack),) * 2),
     g('<g clip-path="url(#a)">%s</g>' % ring, 'translate(-20 16) rotate(-5 256 256)'), g('<g clip-path="url(#b)">%s</g>' % ring, 'translate(20 -16) rotate(5 256 256)'))

# Disintegrate: a figure falling to dust
import random
r = random.Random(4)
body = '<circle cx="206" cy="116" r="72"/>' + path('M206 206C120 206 74 262 74 350L74 480L338 480L338 350C338 262 292 206 206 206Z')
bits = []
for i in range(400):
    x = 214 + (r.random() ** .75) * 280; t = (x - 214) / 280
    y = 250 - 30 * t + r.gauss(0, 1) * 120 * (1 - t * .25); s = 46 * (1 - t) + 15
    if not 30 < y < 482 or t < .3 and y < 60: continue
    if any(abs(x - a) < (s + c) * .6 and abs(y - b) < (s + c) * .6 for a, b, c in bits): continue
    bits.append((x, y, s))
save('disintegrate', '<defs><clipPath id="c"><path d="M0 0L236 0L216 60L248 92L218 134L240 196L210 236L236 290L204 330L232 388L206 430L222 512L0 512Z"/></clipPath></defs><g clip-path="url(#c)">%s</g>' % body,
     *[g('<rect x="%.1f" y="%.1f" width="%.1f" height="%.1f"/>' % (-s / 2, -s / 2, s, s), 'translate(%.1f %.1f) rotate(%d)' % (x + 12, y, r.randrange(-25, 25))) for x, y, s in bits])

# ---- shared pieces ----
def at(inner, x, y, s=1, a=0): return g(inner, 'translate(%s %s) rotate(%s) scale(%s)' % (x, y, a, s))
def spark(x, y, r, w=.24): return poly([v for i in range(4) for v in (P(i * 90 - 90, r, x, y), P(i * 90 - 45, r * w * 1.4, x, y))])
def heart(x, y, s=1, extra=''): return at(path('M0 90C-70 44 -100 6 -100 -34C-100 -70 -74 -90 -48 -90C-24 -90 -8 -76 0 -56C8 -76 24 -90 48 -90C74 -90 100 -70 100 -34C100 6 70 44 0 90Z', extra), x, y, s)
def flame(x, y, s=1, a=0, extra=''): return at(path('M10 -130C52 -84 84 -54 78 -6C72 42 38 62 0 62C-40 62 -72 36 -72 -4C-72 -36 -54 -50 -46 -76C-34 -62 -28 -54 -20 -50C-16 -78 -16 -102 10 -130Z', extra), x, y, s, a)
def drop(x, y, s=1, a=0): return at(path('M0 -60C22 -22 38 0 38 24A38 38 0 0 1 -38 24C-38 0 -22 -22 0 -60Z'), x, y, s, a)
def flake(x, y, r, w): return at(''.join(g('<path d="M0 0V-%s M-%s -%s L0 -%s L%s -%s" fill="none" stroke="#fff" stroke-width="%s" stroke-linecap="round" stroke-linejoin="round"/>' % (r, r * .3, r * .86, r * .54, r * .3, r * .86, w), 'rotate(%s)' % (i * 60)) for i in range(6)), x, y)
def shard(L, w): return poly([(0, 0), (-w, -L * .5), (0, -L), (w, -L * .62)]) # point down at 0
def bubble(inner): return path('M256 40C390 40 488 116 488 216C488 316 390 392 256 392C236 392 218 390 200 387C170 430 122 462 66 472C94 440 108 402 108 362C54 328 24 276 24 216C24 116 122 40 256 40Z') + inner
def person(x, y, s=1, extra=''): return at('<circle cx="0" cy="-86" r="50" %s/>' % extra + path('M0 -26C-62 -26 -92 10 -92 70L-92 140L92 140L92 70C92 10 62 -26 0 -26Z', extra), x, y, s)
def blk(x): return x.replace('<path ', '<path fill="#000" ').replace('<circle ', '<circle fill="#000" ')
def line(d, w, c='#fff', extra=''): return '<path d="%s" fill="none" stroke="%s" stroke-width="%s" stroke-linecap="round" stroke-linejoin="round" %s/>' % (d, c, w, extra)

darkskull = skull.replace('#000', '#fff').replace('" />', '" fill="#000"/>', 1)

# ---- spells ----
save('flame-blade', at(path('M-24 0C-34 -120 -14 -220 96 -330C84 -290 92 -270 112 -262C78 -226 92 -200 104 -186C70 -170 72 -140 80 -122C50 -108 46 -60 40 0Z') + cut('M-2 -20C-6 -110 10 -170 50 -226C36 -160 22 -110 20 -20Z', 3) + '<rect x="-80" y="0" width="168" height="34" rx="16"/><rect x="-13" y="34" width="34" height="84" rx="8"/><circle cx="4" cy="132" r="27"/>', 176, 346, 1, 14),
     flame(130, 170, .62, -14), flame(420, 372, .6, 12), flame(70, 296, .34, -10))
save('acid-arrow', g(path('M-240 -17L60 -17L60 17L-240 17Z' + 'M40 -74L190 0L40 74L70 0Z') + ''.join(poly([(x, 0), (x - 44, -54), (x - 8, -54), (x + 36, 0), (x - 8, 54), (x - 44, 54)]) for x in (-226, -166)), 'translate(270 190) rotate(-24)'),
     drop(414, 268, .8), drop(336, 330, 1.0), drop(250, 370, .8), drop(424, 420, 1.1), drop(330, 460, .6))
save('acid-splash', path('M256 262C300 262 300 180 330 172C356 168 352 214 344 244C338 270 356 282 384 262C410 244 446 248 446 274C446 300 404 300 398 324C480 336 494 376 470 404C430 450 82 450 42 404C18 376 34 336 114 324C106 300 64 298 66 270C68 246 104 246 128 264C156 284 172 268 166 240C160 208 158 168 184 172C212 180 214 262 256 262Z'),
     cut('M130 384Q256 350 382 384Q256 418 130 384Z'), drop(256, 130, 1.25), '<circle cx="104" cy="152" r="32"/><circle cx="414" cy="140" r="36"/><circle cx="336" cy="66" r="20"/>', cut('M414 122A18 18 0 0 1 432 140', 8).replace('fill="#000"', 'fill="none"', 1))
save('blink', '<g fill="none" stroke="#fff" stroke-width="16" stroke-dasharray="30 22"><circle cx="136" cy="140" r="58"/><path d="M136 220C66 220 34 262 34 330L34 440L238 440L238 330C238 262 206 220 136 220Z"/></g>', person(366, 282, 1.12), spark(256, 70, 58), spark(452, 74, 34))
skullc = lambda x, y, s, a=0: at(g(skull, 'translate(-256 -142)'), x, y, s, a)
save('contagion', skullc(256, 262, 1.02), *[at('<circle r="34"/>' + ''.join('<rect x="-7" y="-58" width="14" height="30" rx="7" transform="rotate(%s)"/>' % (i * 45) for i in range(8)) + '<circle cx="-8" cy="-6" r="10" fill="#000"/>', x, y, s) for x, y, s in ((72, 110, 1.05), (440, 96, 1.2), (70, 400, 1.15), (446, 390, 1.0), (256, 452, .85))])
CLOUD = 'M120 220C64 220 28 188 28 146C28 104 62 76 104 76C122 34 166 14 212 20C250 22 282 44 300 74C322 60 350 58 374 68C400 78 416 98 420 122C460 124 486 146 486 174C486 204 460 220 424 220Z'
save('ice-storm', path(CLOUD), at(shard(200, 34), 116, 452, 1, 14), at(shard(240, 40), 238, 496, 1, 14), at(shard(200, 34), 352, 444, 1, 14), at(shard(130, 24), 448, 400, 1, 14), at(shard(80, 18), 160, 490, 1, 14), at(shard(80, 18), 330, 500, 1, 14))
fire = re_fire = 'M256 498C134 498 50 420 50 306C50 246 74 204 70 146C100 166 118 190 124 216C142 172 132 122 158 66C176 92 188 112 194 140C220 104 226 58 270 10C274 62 306 88 318 134C334 112 338 88 334 58C376 96 388 150 384 204C398 188 406 168 406 144C446 192 462 246 462 306C462 420 378 498 256 498Z'
save('delayed-blast-fireball', path(fire), cut('M172 196H340V224H326C326 282 290 300 278 324C290 348 326 366 326 424H340V452H172V424H186C186 366 222 348 234 324C222 300 186 282 186 224H172Z', 14), path('M178 200H334V218H178ZM178 430H334V448H178ZM202 228H310C308 274 272 296 256 312C240 296 204 274 202 228ZM256 336C274 354 308 374 310 420H202C204 374 238 354 256 336Z'), cut('M216 236H296L294 246H218Z', 2))
save('mass-suggestion', person(112, 398, .8), person(400, 398, .8), person(256, 392, .98, GAP), at(bubble(cut('M150 216A106 96 0 1 1 256 312A74 70 0 1 1 330 236A44 42 0 1 1 250 220', 0).replace('fill="#000" stroke="#000" stroke-width="0"', 'fill="none" stroke="#000" stroke-width="34" stroke-linecap="round"')), 128, 6, .5))
save('water-breathing', path('M50 300C50 150 130 40 262 40C392 40 462 150 462 272C462 300 456 320 448 336Q424 356 400 336T352 336T304 336T256 336T208 336T160 336T112 336T64 336Z'), cut('M196 300C196 262 208 244 194 222C176 194 190 116 262 116C318 116 344 146 344 188C344 200 366 222 364 232C362 240 350 240 348 246C346 254 350 262 346 270C342 284 322 282 310 282C304 290 304 296 306 306Z', 4),
     '<circle cx="404" cy="190" r="17" fill="#000"/><circle cx="392" cy="136" r="11" fill="#000"/>', *[line('M30 %s%s' % (y, ''.join('q28 -36 56 0t56 0' for _ in range(4))), 28) for y in (402, 462)])
save('mislead', person(166, 300, 1.32), '<g transform="translate(20 0)"><g fill="none" stroke="#fff" stroke-width="16">%s</g></g>' % at('<g fill="none" stroke="#fff" stroke-width="13" stroke-dasharray="26 18"><circle cx="0" cy="-86" r="48"/><path d="M0 -26C-62 -26 -92 10 -92 70L-92 140L92 140L92 70C92 10 62 -26 0 -26Z"/></g>', 346, 300, 1.32) , line('M170 86C230 26 310 26 356 66', 26), poly([(396, 112), (390, 30), (322, 84)]))
save('magic-weapon', at(sword(330, 70, 190), 216, 352, 1, 0), spark(384, 120, 92), spark(434, 286, 58), spark(70, 210, 62), spark(100, 70, 40))
save('healing-word', bubble(heart(256, 220, 1.22, 'fill="#000"') + '<path d="M256 142V298M178 212H334" stroke="#fff" stroke-width="36"/>'))
save('mass-healing-word', bubble(heart(256, 170, .72, 'fill="#000"') + heart(144, 262, .6, 'fill="#000"') + heart(368, 262, .6, 'fill="#000"')))
save('command', bubble(path('M212 100H300L282 252H230Z', 'fill="#000"') + '<circle cx="256" cy="308" r="32" fill="#000"/>'))
save('power-word-kill', bubble(at(darkskull, 26, 74, .9)))
save('power-word-stun', bubble(''.join(at(poly([P(-90 + 36 * i, 1 if i % 2 == 0 else .42, 0, 0) for i in range(10)], 'fill="#000"'), x, y, r) for x, y, r in ((256, 176, 104), (128, 258, 62), (384, 258, 62), (256, 330, 40)))))
save('spike-growth', *[at(poly([(-w, 10), (-w * .3, -h * .5), (w * .5, -h), (w * .5, -h * .45), (w, 10)]) + cut('M%s -14L%s -%s' % (w * .35, w * .3, h * .7), 7), x, y, 1, a) for x, y, h, w, a in ((70, 416, 170, 36, -30), (168, 404, 300, 50, -14), (286, 396, 366, 54, 4), (388, 408, 240, 46, 20), (462, 420, 140, 32, 38))],
     path('M10 456C60 400 110 416 150 396C200 376 236 400 280 390C330 376 370 402 410 404C450 408 480 420 502 456Z', GAP))
def bramble(pts, w): return poly(ribbon(pts, w), GAP)
def wave(y, h, p): return [(x, y + h * math.sin(math.radians(p + x * 360 / 300))) for x in range(-40, 560, 25)]
def braid(y, h): # over and under: the second vine is cut open at every other crossing
    T = lambda p, up: ''.join(thorn(x, y - up * (h + 8), (0 if up > 0 else 180) + 12, 1.15) for x in range(-300, 900, 25) if abs(math.sin(math.radians(p + x * 360 / 300)) + up) < .02)
    one, two = poly(ribbon(wave(y, h, 0), [40, 40]), GAP), poly(ribbon(wave(y, h, 180), [40, 40]), GAP)
    clip = ''.join('<rect x="%s" y="0" width="150" height="512"/>' % x for x in (75, 375))
    return T(0, 1) + T(0, -1) + T(180, 1) + T(180, -1) + one + two + '<g clip-path="url(#w)">%s</g>' % one
save('wall-of-thorns', '<defs><clipPath id="w"><rect x="75" y="0" width="150" height="512"/><rect x="375" y="0" width="150" height="512"/></clipPath></defs>', braid(144, 50), braid(368, 50))
save('burning-hands', g(''.join(at(path('M-52 0C-62 -44 -40 -60 -42 -96C-30 -90 -24 -80 -20 -70C-14 -106 -10 -130 10 -160C12 -120 40 -96 48 -60C52 -36 50 -14 44 0Z'), x, y, s, a) for x, y, s, a in ((92, 236, .95, -34), (196, 158, 1.0, -10), (316, 158, 1.0, 12), (420, 236, .95, 36)))
     + ''.join('<g transform="rotate(%s 256 470)"><rect x="%s" y="%s" width="54" height="230" rx="27"/></g>' % (a, 229, y) for a, y in ((-33, 214), (-11, 178), (11, 178), (33, 214))) + path('M150 372Q256 320 362 372L376 420C376 480 330 530 256 530C182 530 136 480 136 420Z') + cut('M190 452Q256 412 322 452L320 460Q256 428 192 460Z', 3), 'translate(18 10) scale(.93)'))
star5 = lambda x, y, r, e='': poly([P(-90 + 36 * i, r if i % 2 == 0 else r * .42, x, y) for i in range(10)], e)
save('guiding-bolt', poly([(24, 488), (300, 116), (396, 212)]), poly([(60, 330), (240, 130), (262, 156)]), poly([(182, 452), (356, 250), (382, 272)]), at(star5(0, 0, 150, GAP), 356, 156, 1, 45), spark(80, 110, 48), spark(430, 420, 48))
eye = path('M20 256Q138 116 256 116Q374 116 492 256Q374 396 256 396Q138 396 20 256Z')
save('detect-magic', g(eye, 'translate(0 40)'), '<circle cx="256" cy="296" r="108" fill="#000"/>', spark(256, 296, 100, .28), spark(256, 66, 60), spark(96, 110, 48), spark(416, 110, 48), spark(110, 460, 34), spark(402, 460, 34))
save('hunters-mark', '<circle cx="230" cy="282" r="176" fill="none" stroke="#fff" stroke-width="34"/><circle cx="230" cy="282" r="104" fill="none" stroke="#fff" stroke-width="28"/><circle cx="230" cy="282" r="42"/>', at(path('M-20 0L-90 -46L-70 0L-90 46Z' + 'M-300 -14H-60V14H-300Z' + 'M-330 0L-290 -50H-216L-256 0L-216 50H-290Z', GAP), 234, 278, 1.12, 135))
save('forbiddance', path('M70 490V230C70 110 150 30 256 30C362 30 442 110 442 230V490Z'), cut('M112 490V232C112 136 174 74 256 74C338 74 400 136 400 232V490Z'), path('M128 490V234C128 146 186 90 256 90C326 90 384 146 384 234V490Z'), cut('M252 90H260V490H252Z', 3), '<circle cx="256" cy="284" r="116" fill="#000"/>', '<circle cx="256" cy="284" r="86" fill="none" stroke="#fff" stroke-width="28"/>', line('M196 224L316 344M316 224L196 344', 28))
save('find-the-path', poly(ribbon([(110, 500), (330, 410), (130, 310), (322, 250), (262, 200)], [130, 96, 66, 40, 14])), star5(270, 104, 100), spark(98, 130, 40), spark(440, 190, 46), poly([(400, 480), (440, 390), (480, 480)]), poly([(372, 480), (396, 420), (424, 480)]))
save('flaming-sphere', path('M330 460C240 480 170 440 150 370C110 384 60 380 20 350C60 346 90 330 106 306C70 296 44 266 34 230C70 250 104 250 130 236C104 206 98 160 112 118C130 156 164 176 200 176C196 130 220 84 262 60C258 100 276 134 310 150Z'), '<circle cx="330" cy="306" r="172" fill="#000"/><circle cx="330" cy="306" r="152"/>', flame(326, 326, 1.12, 0, 'fill="#000"'), flame(330, 356, .5), path('M150 474H496V496H150Z'))
def ray(a): return at(poly([(96, 0), (300, -30), (420, 0), (300, 30)]) + path('M300 -52C360 -56 410 -36 452 0C410 36 360 56 300 52C330 24 330 -24 300 -52Z', GAP), 60, 450, 1, a)
save('scorching-ray', *[g(g(path('M10 -300C40 -200 84 -80 78 -6C72 42 38 62 0 62C-40 62 -72 36 -72 -4C-72 -70 -60 -90 -52 -130C-40 -110 -32 -100 -24 -92C-20 -170 -8 -240 10 -300Z') + flame(2, 14, .52, 0, 'fill="#000"'), 'rotate(%s)' % (a + 270)), 'translate(%.0f %.0f)' % P(a, 352, 66, 446)) for a in (-4, -43, -82)], spark(66, 446, 60, .34))
save('ray-of-frost', poly([(20, 492), (212, 236), (276, 300)]), poly([(24, 380), (176, 220), (190, 238)]), poly([(132, 488), (274, 322), (292, 336)]), '<circle cx="336" cy="176" r="164" fill="#000"/>', flake(336, 176, 142, 30), spark(80, 120, 40), spark(430, 430, 40))
save('mass-cure-wounds', heart(256, 172, 1.25), '<path d="M256 92V248M178 164H334" stroke="#000" stroke-width="36"/>', heart(94, 330, .7), heart(418, 330, .7), path('M60 430Q256 360 452 430L452 474Q256 404 60 474Z'))
save('magic-jar', path('M166 30H346V76H166Z' + 'M186 92H326V126C400 150 440 210 440 300C440 410 374 490 256 490C138 490 72 410 72 300C72 210 112 150 186 126Z'), cut('M202 144H310C376 168 404 222 404 300C404 390 350 454 256 454C162 454 108 390 108 300C108 222 136 168 202 144Z'), at(g(spirit(), 'translate(-256 -110)'), 262, 290, .92, 0))
save('mind-blank', path('M150 492V412C84 370 44 304 44 226C44 108 132 24 252 24C372 24 446 104 446 206C446 232 490 282 486 300C482 314 456 314 452 326C448 340 456 350 450 366C440 392 398 388 370 388C356 402 356 432 358 492Z'), cut('M242 78L352 114V206C352 268 306 312 242 338C178 312 132 268 132 206V114Z'), path('M242 106L326 134V206C326 252 292 286 242 308C192 286 158 252 158 206V134Z'), cut('M242 134V280', 14))

# ---- magic items ----
save('belt-of-giant-strength', path('M10 200Q256 120 502 200V330Q256 410 10 330Z'), cut('M10 232Q256 154 502 232V240Q256 162 10 240ZM10 298Q256 376 502 298V290Q256 368 10 290Z', 2), '<circle cx="256" cy="264" r="156" fill="#000"/><circle cx="256" cy="264" r="138"/>',
     cut('M168 246C168 216 190 210 204 218C206 194 238 188 248 204C256 188 288 188 296 206C312 194 344 204 344 236V292C344 330 322 344 316 352V372H204V350C186 336 168 318 168 288Z', 4), path('M206 236H214V278H206ZM250 222H258V278H250ZM296 226H304V278H296ZM186 290H286C300 290 300 314 286 314H226V322H202C190 314 186 304 186 290Z'))
save('horn-of-valhalla', poly(ribbon([(56, 96), (100, 250), (230, 356), (420, 330)], [30, 74, 116, 200])), at('<ellipse rx="40" ry="112" fill="#000"/><ellipse rx="26" ry="96"/>', 432, 326, 1, -8), cut('M66 216L142 186M120 316L186 240M226 414L258 296', 15), path('M30 66L84 58L88 104L40 112Z'), line('M100 200C200 190 270 180 330 236', 12), spark(372, 104, 64), spark(236, 90, 44), spark(462, 160, 34))
import itertools
sc = ''.join('<path d="M%s %sh64v26q0 34 -32 52q-32 -18 -32 -52z" fill="#fff" stroke="#000" stroke-width="11"/>' % (x * 64 - 32 * (r % 2) + 32, 90 + r * 48) for r in range(8, -1, -1) for x in range(-1, 8))
BODY = 'M176 60Q256 130 336 60L420 84C440 130 420 170 396 200C392 270 408 330 420 420Q256 520 92 420C104 330 120 270 116 200C92 170 72 130 92 84Z'
save('dragon-scale-mail', '<defs><clipPath id="d"><path d="%s"/></clipPath></defs>' % BODY, '<g clip-path="url(#d)"><rect width="512" height="512"/>%s</g>' % sc, line(BODY, 16), path('M86 76L14 30L36 110L8 118L46 176L104 178Z', GAP), path('M426 76L498 30L476 110L504 118L466 176L408 178Z', GAP))
save('hammer-of-thunderbolts', at(path('M-150 -90L-120 -110H120L150 -90V60L120 80H-120L-150 60Z') + cut('M-96 -110V80M96 -110V80', 14) + '<rect x="-24" y="92" width="48" height="230" rx="10"/><circle cx="0" cy="330" r="34"/>' + cut('M-30 160L30 140M-30 210L30 190M-30 260L30 240', 12) + poly([(20, -80), (-44, 0), (-8, 0), (-22, 56), (44, -28), (8, -28)], 'fill="#000"'), 208, 196, .92, -24),
     poly([(420, 40), (356, 170), (408, 164), (380, 262), (486, 122), (430, 128), (470, 40)]), poly([(400, 300), (356, 396), (394, 390), (372, 474), (452, 364), (410, 368), (440, 300)]))
def card(x, y, a, inner): return at('<rect x="-92" y="-140" width="184" height="280" rx="20" %s/><rect x="-72" y="-120" width="144" height="240" rx="10" fill="none" stroke="#000" stroke-width="9"/>' % GAP + inner, x, y, 1, a)
save('deck-of-many-things', card(128, 268, -28, blk(spark(0, 0, 54))), card(384, 268, 28, blk(spark(0, 0, 54))), card(256, 220, 0, at(darkskull, -118, -66, .46)), spark(80, 466, 34), spark(256, 456, 46), spark(432, 466, 34))
save('boots-of-speed', path('M220 60H400L392 270C394 310 480 324 492 390V430H214C206 360 226 320 222 250Z'), cut('M214 398H492V406H214ZM224 104H398V112H224Z', 3), path('M208 440H494V466H208Z'), *[at(path('M0 0C-60 -40 -190 -56 %s -34C-200 6 -90 40 0 34Z' % -L, GAP), 330, y, 1, a) for L, y, a in ((196, 300, -4), (250, 256, 12), (300, 210, 28))], '<circle cx="326" cy="240" r="34" %s/>' % GAP, line('M54 380H170M20 436H160', 24))
save('frost-brand', at(path('M-34 0V-90L-84 -120L-34 -140V-190L-72 -226L-30 -236L0 -340L30 -236L72 -226L34 -190V-140L84 -120L34 -90V0Z') + cut('M0 -24V-230', 12) + '<rect x="-96" y="0" width="192" height="36" rx="16"/><rect x="-17" y="36" width="34" height="80" rx="6"/>' + cut('M-20 66L20 54M-20 96L20 84', 9) + '<circle cx="0" cy="132" r="28"/>', 186, 360, 1, 0), flake(396, 160, 88, 20), flake(400, 372, 62, 16), spark(66, 60, 36))
save('ring-of-invisibility', '<g fill="none" stroke="#fff" stroke-width="44"><path d="M256 170A146 146 0 0 0 256 462"/><path d="M256 170A146 146 0 0 1 256 462" stroke-dasharray="30 28"/></g>', poly([(256, 178), (174, 88), (206, 34), (306, 34), (338, 88)], GAP), cut('M178 88H334M218 88L256 168L294 88L276 40M218 88L236 40', 9).replace('fill="#000"', 'fill="none"'), spark(440, 160, 50), spark(60, 150, 36))
save('wand-of-fireballs', poly([(20, 462), (50, 492), (288, 268), (244, 224)]), cut('M74 404L108 438M106 374L140 408', 12), g(path(fire), 'translate(196 14) scale(.62)'), g('<circle cx="256" cy="330" r="112" fill="#000"/>' + flame(256, 356, 1.0), 'translate(196 14) scale(.62)'), spark(90, 130, 52), spark(420, 430, 44), spark(180, 60, 28))

# ---- features ----
save('ability-score-improvement', star5(256, 170, 160), path('M256 300L410 420V486L256 372L102 486V420Z'), cut('M256 100V100Z', 1))
save('elusive', '<g fill="none" stroke="#fff" stroke-width="18" stroke-dasharray="30 22"><path d="M110 470C70 340 90 230 130 180C130 110 170 60 210 60"/></g>', path('M300 40C380 40 420 100 420 170C466 230 484 350 470 476L410 450L360 480L306 450L252 480L200 456C190 340 196 240 216 180C214 100 240 40 300 40Z'), cut('M312 96C358 96 378 130 376 176C374 216 346 236 316 236C284 236 262 214 260 178C258 130 276 96 312 96Z'), path('M276 162L308 178L278 186ZM360 162L328 178L358 186Z'), line('M20 250H90M20 330H70M20 410H76', 18))
