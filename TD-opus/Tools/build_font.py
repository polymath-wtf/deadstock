# Handmade display font of the game: heavy letters with cut corners, like labels on supermarket boxes.
# Every glyph is a set of center lines, this script gives them thickness and writes a TrueType file.
# Usage: python Tools/build_font.py   (from the project root)
import math, struct, os

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', '_Game', 'Art', 'UI', 'Shift.ttf')
W = 142          # thickness of a line
H = 560          # height between center lines, the letter is H + W tall
M = H / 2
C = 105          # cut of a corner
GAP = 62         # empty space on each side

def octagon(x0, x1, y0=0, y1=H, c=C):
    return [(x0, y0 + c), (x0, y1 - c), (x0 + c, y1), (x1 - c, y1), (x1, y1 - c), (x1, y0 + c), (x1 - c, y0), (x0 + c, y0), (x0, y0 + c), 'closed']

def slash(*pts): return list(pts) + ['clip']
def dot(x, y): return [(x, y - 62), (x, y + 62)]

G = {}
def g(chars, width, *lines):
    for ch in chars: G[ch] = (width, lines)

w = 350
g('АA', w, [(0, -71), (0, H - C), (C, H), (w - C, H), (w, H - C), (w, -71)], [(0, M - 50), (w, M - 50)])
g('Б', w, [(w - 10 + 40, H), (0, H), (0, 0), (w - C, 0), (w, C), (w, M - 65), (w - 80, M + 15), (0, M + 15)])
B = ([(0, M), (0, H), (w - C - 20, H), (w - 20, H - C), (w - 20, M + 70), (w - 90, M), (0, M)], [(0, M), (0, 0), (w - C, 0), (w, C), (w, M - 80), (w - 80, M), (0, M)])
g('ВB', w, *B)
g('Г', 300, [(0, -71), (0, H), (371, H)])
g('Д', 420, [(70, 0), (70, H - C), (70 + C, H), (350, H), (350, 0)], [(-20, -165), (-20, 0), (440, 0), (440, -165)])
E = ([(w - 20 + 40, H), (0, H), (0, 0), (w + 20, 0)], [(0, M), (w - 20, M)])
g('ЕE', w - 40, *E)
g('Ё', w - 40, *E, dot(75, H + 175), dot(245, H + 175))
g('Ж', 600, [(300, -71), (300, H + 71)], slash((-20, H + 40), (215, M), (-20, -40)), slash((620, H + 40), (385, M), (620, -40)), [(200, M), (400, M)])
g('З3', w, [(0, H - 130), (0, H - 85), (85, H), (w - C - 10, H), (w - 10, H - C), (w - 10, M + 75), (w - 85, M), (110, M)],
  [(110, M), (w - 80, M), (w, M - 80), (w, C), (w - C, 0), (85, 0), (0, 85), (0, 130)])
I = ([(0, -71), (0, H + 71)], [(390, -71), (390, H + 71)], slash((0, 40), (390, H - 40)))
g('И', 390, *I)
g('Й', 390, *I, [(95, H + 235), (135, H + 178), (255, H + 178), (295, H + 235)])
g('КK', 360, [(0, -71), (0, H + 71)], [(0, M), (150, M)], slash((385, H + 60), (140, M), (385, -60)))
g('Л', 390, slash((-15, -60), (95, H - 60)), [(89, H - 90), (89, H), (390, H), (390, -71)])
g('МM', 540, [(0, -71), (0, H + 71)], [(540, -71), (540, H + 71)], slash((0, H + 10), (270, 170), (540, H + 10)))
g('НH', 370, [(0, -71), (0, H + 71)], [(370, -71), (370, H + 71)], [(0, M), (370, M)])
g('ОO0', 370, octagon(0, 370))
g('П', 370, [(0, -71), (0, H), (370, H), (370, -71)])
g('РP', w, [(0, -71), (0, H), (w - C, H), (w, H - C), (w, M + C - 60), (w - C, M - 60), (0, M - 60)])
g('СC', w, [(w, H - 150), (w, H - C), (w - C, H), (C, H), (0, H - C), (0, C), (C, 0), (w - C, 0), (w, C), (w, 150)])
g('ТT', 370, [(-50, H), (420, H)], [(185, H), (185, -71)])
g('У', 370, [(0, H + 71), (0, M + 55), (90, M - 35), (370, M - 35)], [(370, H + 71), (370, C), (370 - C, 0), (30, 0)])
g('Ф', 580, octagon(0, 580, 75, 485, 95), [(290, -71), (290, H + 71)])
g('ХX', 400, slash((-15, H + 60), (415, -60)), slash((415, H + 60), (-15, -60)))
g('Ц', 390, [(0, H + 71), (0, 0), (455, 0), (455, -165)], [(365, H + 71), (365, 0)])
g('Ч', 360, [(0, H + 71), (0, M + 50), (90, M - 40), (360, M - 40)], [(360, -71), (360, H + 71)])
g('Ш', 580, [(0, H + 71), (0, 0), (580, 0), (580, H + 71)], [(290, 0), (290, H + 71)])
g('Щ', 600, [(0, H + 71), (0, 0), (660, 0), (660, -165)], [(285, 0), (285, H + 71)], [(570, 0), (570, H + 71)])
def soft(x, r): return [(x, M + 40), (r - C, M + 40), (r, M + 40 - C), (r, C), (r - C, 0), (x, 0)]
g('Ъ', 430, [(-30, H), (90, H), (90, 0)], [(90, M + 40)] + soft(90, 430)[1:])
g('Ы', 600, [(0, H + 71), (0, -71)], soft(0, 350), [(600, -71), (600, H + 71)])
g('Ь', w, [(0, H + 71), (0, -71)], soft(0, w))
g('Э', w, [(0, H - 150), (0, H - C), (C, H), (w - C, H), (w, H - C), (w, C), (w - C, 0), (C, 0), (0, C), (0, 150)], [(110, M), (w, M)])
g('Ю', 660, [(0, -71), (0, H + 71)], [(0, M), (290, M)], octagon(290, 660))
g('Я', w, [(w, -71), (w, H), (C, H), (0, H - C), (0, M + C - 60), (C, M - 60), (w, M - 60)], slash((185, M - 30), (-5, -60)))

g('D', w, [(0, 0), (0, H), (w - C, H), (w, H - C), (w, C), (w - C, 0), (0, 0), 'closed'])
g('F', 300, [(0, -71), (0, H), (350, H)], [(0, M - 20), (300, M - 20)])
g('G', w, [(w, H - 150), (w, H - C), (w - C, H), (C, H), (0, H - C), (0, C), (C, 0), (w - C, 0), (w, C), (w, M - 20), (190, M - 20)])
g('I', 0, [(0, -71), (0, H + 71)])
g('J', 300, [(300, H + 71), (300, C), (300 - C, 0), (C, 0), (0, C), (0, 170)])
g('L', 290, [(0, H + 71), (0, 0), (340, 0)])
g('N', 390, [(0, -71), (0, H + 71)], [(390, -71), (390, H + 71)], slash((0, H - 40), (390, 40)))
g('Q', 370, octagon(0, 370), [(225, 150), (395, -45)])
g('R', w, [(0, -71), (0, H), (w - C, H), (w, H - C), (w, M + C - 60), (w - C, M - 60), (0, M - 60)], slash((165, M - 30), (w + 5, -60)))
S = [(w, H - 130), (w, H - C), (w - C, H), (C, H), (0, H - C), (0, M + 85), (85, M), (w - 85, M), (w, M - 85), (w, C), (w - C, 0), (C, 0), (0, C), (0, 130)]
g('S', w, S)
g('U', 370, [(0, H + 71), (0, C), (C, 0), (370 - C, 0), (370, C), (370, H + 71)])
g('V', 420, slash((-20, H + 60), (210, 40), (440, H + 60)))
g('W', 620, slash((-20, H + 60), (130, 50), (310, H - 120), (490, 50), (640, H + 60)))
g('Y', 400, slash((-20, H + 60), (200, M - 20), (420, H + 60)), [(200, M), (200, -71)])
g('Z', 360, [(-40, H), (360, H)], [(0, 0), (400, 0)], slash((370, H), (-10, 0)))

g('1', 200, [(0, H - 95), (30, H - 95), (125, H), (150, H), (150, -71)], )
g('2', w, [(0, H - 140), (0, H - C), (C, H), (w - C, H), (w, H - C), (w, M + 60), (0, C), (0, 0), (w + 50, 0)])
g('4', 380, [(80, H + 71), (0, 150), (440, 150)], [(300, M + 80), (300, -71)])
g('5', w, [(w + 20, H), (0, H), (0, M + 40), (w - C, M + 40), (w, M + 40 - C), (w, C), (w - C, 0), (C, 0), (0, C), (0, 130)])
g('6', w, [(w - 10, H - 130), (w - 10, H - C), (w - C, H), (C, H), (0, H - C), (0, C), (C, 0), (w - C, 0), (w, C), (w, M + 30 - C), (w - C, M + 30), (0, M + 30)])
g('7', 340, [(-40, H), (340, H), (340, H - 110), (130, 60), (130, -71)])
g('8', w, octagon(10, w - 10, M, H, 85), octagon(0, w, 0, M, 90))
g('9', w, [(10, 130), (10, C), (C, 0), (w - C, 0), (w, C), (w, H - C), (w - C, H), (C, H), (0, H - C), (0, M - 30 + C), (C, M - 30), (w, M - 30)])

g('.', 10, [(5, -71), (5, 85)])
g(',', 20, [(15, 85), (15, -20), (-25, -150)])
g(':', 10, [(5, -10), (5, 146)], [(5, 330), (5, 486)])
g('!', 10, [(5, -71), (5, 80)], [(5, 190), (5, H + 71)])
g('?', 300, [(0, H - 140), (0, H - C), (C, H), (300 - C, H), (300, H - C), (300, M + 70), (170, M - 40), (170, 180)], [(170, -71), (170, 80)])
g('-−', 190, [(0, M), (190, M)])
g('–—', 430, [(0, M), (430, M)])
g('+', 320, [(0, M), (320, M)], [(160, M - 160), (160, M + 160)])
g('×', 230, [(0, M - 115), (230, M + 115)], [(0, M + 115), (230, M - 115)])
g('/', 260, slash((-10, -60), (270, H + 60)))
g('%', 560, octagon(0, 170, 330, H, 60), octagon(390, 560, 0, 230, 60), slash((130, -60), (430, H + 60)))
g('(', 120, [(120, H + 71), (0, H - 60), (0, 60), (120, -71)])
g(')', 120, [(0, H + 71), (120, H - 60), (120, 60), (0, -71)])
g('[', 120, [(120, H), (0, H), (0, 0), (120, 0)])
g(']', 120, [(0, H), (120, H), (120, 0), (0, 0)])
g('"', 170, [(0, H + 71), (0, H - 130)], [(170, H + 71), (170, H - 130)])
g("'", 10, [(5, H + 71), (5, H - 130)])
g('«', 330, [(150, M + 150), (0, M), (150, M - 150)], [(330, M + 150), (180, M), (330, M - 150)])
g('»', 330, [(0, M + 150), (150, M), (0, M - 150)], [(180, M + 150), (330, M), (180, M - 150)])
g('№', 680, *[l for l in I[:2]], slash((0, H - 40), (390, 40)), octagon(520, 690, 250, H, 55), [(500, 60), (710, 60)])
g('·•', 10, [(5, M - 78), (5, M + 78)])
g('→', 440, [(0, M), (400, M)], [(270, M + 190), (450, M), (270, M - 190)])
g('…', 330, [(5, -71), (5, 85)], [(165, -71), (165, 85)], [(325, -71), (325, 85)])
g('=', 320, [(0, M - 100), (320, M - 100)], [(0, M + 100), (320, M + 100)])
g('★', 560, [(280 + math.sin(i * math.pi / 5) * k, M + math.cos(i * math.pi / 5) * k) for i in range(10) for k in [175 if i % 2 else 390]] + ['solid'])
g('&', 400, [(400, 0), (60, H - 110), (60, H - 60), (120, H), (210, H), (270, H - 60), (270, H - 120), (0, 170), (0, 90), (90, 0), (210, 0), (390, 190)])

def cross(a, b, c, d):
    # Meeting point of the lines a-b and c-d.
    r, s = (b[0] - a[0], b[1] - a[1]), (d[0] - c[0], d[1] - c[1])
    k = r[0] * s[1] - r[1] * s[0]
    if abs(k) < 1e-6: return b
    t = ((c[0] - a[0]) * s[1] - (c[1] - a[1]) * s[0]) / k
    return (a[0] + r[0] * t, a[1] + r[1] * t)

def side(pts, d, closed):
    segs = []
    n = len(pts)
    for i in range(n if closed else n - 1):
        a, b = pts[i], pts[(i + 1) % n]
        l = math.hypot(b[0] - a[0], b[1] - a[1])
        ox, oy = -(b[1] - a[1]) / l * d, (b[0] - a[0]) / l * d
        segs.append(((a[0] + ox, a[1] + oy), (b[0] + ox, b[1] + oy)))
    out = [] if closed else [segs[0][0]]
    for i in range(len(segs) if closed else len(segs) - 1):
        p, q = segs[i], segs[(i + 1) % len(segs)]
        out.append(cross(p[0], p[1], q[0], q[1]))
    if not closed: out.append(segs[-1][1])
    return out

def clip(poly, y, keep_above):
    out = []
    for i in range(len(poly)):
        a, b = poly[i], poly[(i + 1) % len(poly)]
        ia, ib = (a[1] >= y) == keep_above or a[1] == y, (b[1] >= y) == keep_above or b[1] == y
        if ia: out.append(a)
        if ia != ib:
            t = (y - a[1]) / (b[1] - a[1])
            out.append((a[0] + (b[0] - a[0]) * t, y))
    return out

def area(p): return sum(p[i][0] * p[(i + 1) % len(p)][1] - p[(i + 1) % len(p)][0] * p[i][1] for i in range(len(p))) / 2

def outline(lines):
    res = []
    for line in lines:
        flags = [p for p in line if isinstance(p, str)]
        pts = [p for p in line if not isinstance(p, str)]
        pts = [p for i, p in enumerate(pts) if i == 0 or p != pts[i - 1]]
        if 'solid' in flags:
            res.append(pts if area(pts) < 0 else pts[::-1])
            continue
        if 'closed' in flags:
            if pts[0] == pts[-1]: pts = pts[:-1]
            a, b = side(pts, W / 2, True), side(pts, -W / 2, True)
            big, small = (a, b) if abs(area(a)) > abs(area(b)) else (b, a)
            res.append(big if area(big) < 0 else big[::-1])        # outer contour is clockwise
            res.append(small if area(small) > 0 else small[::-1])  # the hole goes the other way
            continue
        # A line that comes back to its start closes itself with a plain overlap.
        poly = side(pts, W / 2, False) + side(pts, -W / 2, False)[::-1]
        if 'clip' in flags:
            poly = clip(clip(poly, -71, True), H + 71, False)
        res.append(poly if area(poly) < 0 else poly[::-1])
    return res

UP = 71  # the letter stands on zero
glyphs = [([], 500), ([], 300)]  # .notdef and space
cmap = {32: 1, 160: 1}
index = {}
for ch, (width, lines) in G.items():
    key = id(lines), width
    if key not in index:
        contours = [[(round(x + W / 2 + GAP), round(y + UP)) for x, y in c] for c in outline(lines)]
        index[key] = len(glyphs)
        glyphs.append((contours, width + W + GAP * 2))
    cmap[ord(ch)] = index[key]
    if ch.lower() != ch and len(ch.lower()) == 1: cmap.setdefault(ord(ch.lower()), index[key])
digits = max(glyphs[cmap[ord(d)]][1] for d in '023456789')

def glyph(contours):
    if not contours: return b''
    pts = [p for c in contours for p in c]
    xs, ys = [p[0] for p in pts], [p[1] for p in pts]
    d = struct.pack('>hhhhh', len(contours), min(xs), min(ys), max(xs), max(ys))
    n = -1
    for c in contours:
        n += len(c)
        d += struct.pack('>H', n)
    d += struct.pack('>H', 0) + b'\x01' * len(pts)
    for vals in (xs, ys):
        last = 0
        for v in vals:
            d += struct.pack('>h', v - last)
            last = v
    return d + b'\0' * (-len(d) % 4)

glyf, loca, hmtx = b'', [0], b''
for contours, adv in glyphs:
    data = glyph(contours)
    glyf += data
    loca.append(len(glyf))
    hmtx += struct.pack('>Hh', adv, min((p[0] for c in contours for p in c), default=0))
allp = [p for c, _ in glyphs for k in c for p in k]
x0, y0, x1, y1 = min(p[0] for p in allp), min(p[1] for p in allp), max(p[0] for p in allp), max(p[1] for p in allp)
n = len(glyphs)
ASC, DESC = 930, -190

def cmap_table():
    codes = sorted(cmap)
    segs, start = [], codes[0]
    prev = start
    for c in codes[1:] + [None]:
        if c is None or c != prev + 1 or cmap[c] - c != cmap[prev] - prev:
            segs.append((start, prev, (cmap[start] - start) & 0xFFFF))
            start = c
        prev = c
    segs.append((0xFFFF, 0xFFFF, 1))
    k = len(segs)
    e = int(math.log2(k))
    body = struct.pack('>HHHH', k * 2, 2 ** e * 2, e, (k - 2 ** e) * 2)
    body += b''.join(struct.pack('>H', s[1]) for s in segs) + b'\0\0'
    body += b''.join(struct.pack('>H', s[0]) for s in segs)
    body += b''.join(struct.pack('>H', s[2]) for s in segs) + b'\0\0' * k
    body = struct.pack('>HHH', 4, len(body) + 6, 0) + body
    return struct.pack('>HHHHI', 0, 1, 3, 1, 12) + body

def name_table():
    names = {1: 'Shift', 2: 'Bold', 3: 'Shift Bold 1', 4: 'Shift Bold', 5: 'Version 1.0', 6: 'Shift-Bold'}
    rec, data = b'', b''
    for k, v in names.items():
        s = v.encode('utf-16-be')
        rec += struct.pack('>HHHHHH', 3, 1, 0x409, k, len(s), len(data))
        data += s
    return struct.pack('>HHH', 0, len(names), 6 + len(rec)) + rec + data

codes = [c for c in cmap if c < 0xFFFF]
os2 = struct.pack('>HhHHHhhhhhhhhhhh', 4, 520, 800, 5, 0, 650, 600, 0, 75, 650, 600, 0, 350, 50, 260, 0) + b'\0' * 10
os2 += struct.pack('>IIII', 0x201, 0, 0, 0) + b'HAND' + struct.pack('>HHHhhhHH', 0x20, min(codes), max(codes), ASC, DESC, 0, ASC, -DESC)
os2 += struct.pack('>IIhhHHH', 0x5, 0, 700, 700, 0, 32, 1)
tables = {
    b'OS/2': os2,
    b'cmap': cmap_table(),
    b'glyf': glyf,
    b'head': struct.pack('>IIIIHHQQhhhhHHhhh', 0x10000, 0x10000, 0, 0x5F0F3CF5, 0xB, 1000, 0, 0, x0, y0, x1, y1, 1, 8, 2, 1, 0),
    b'hhea': struct.pack('>IhhhHhhhhhhhhhhhH', 0x10000, ASC, DESC, 0, max(a for _, a in glyphs), 0, 0, x1, 1, 0, 0, 0, 0, 0, 0, 0, n),
    b'hmtx': hmtx,
    b'loca': b''.join(struct.pack('>I', o) for o in loca),
    b'maxp': struct.pack('>IHHHHHHHHHHHHHH', 0x10000, n, max(sum(len(k) for k in c) for c, _ in glyphs), max(len(c) for c, _ in glyphs), 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0),
    b'name': name_table(),
    b'post': struct.pack('>IIhhIIIII', 0x30000, 0, -100, 50, 0, 0, 0, 0, 0),
}
def total(b):
    b += b'\0' * (-len(b) % 4)
    return sum(struct.unpack('>%dI' % (len(b) // 4), b)) & 0xFFFFFFFF
k = len(tables)
e = int(math.log2(k))
head = struct.pack('>IHHHH', 0x10000, k, 2 ** e * 16, e, (k - 2 ** e) * 16)
offset, dirs, body = 12 + 16 * k, b'', b''
for tag in sorted(tables):
    d = tables[tag]
    dirs += tag + struct.pack('>III', total(d), offset + len(body), len(d))
    if tag == b'head': head_at = offset + len(body)
    body += d + b'\0' * (-len(d) % 4)
font = bytearray(head + dirs + body)
struct.pack_into('>I', font, head_at + 8, (0xB1B0AFBA - total(bytes(font))) & 0xFFFFFFFF)
open(OUT, 'wb').write(font)
print('glyphs', n, 'bytes', len(font), 'digit width', digits)
