# Handmade pieces of the UI: plates with cut corners, stripes, glows, tiles. All white, colors are given by Game.uss.
# Usage: python Tools/build_ui_kit.py   (from the project root)
import math, os, struct, zlib

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', '_Game', 'Art', 'UI', 'Kit')
os.makedirs(OUT, exist_ok=True)

def clamp(v): return max(0.0, min(1.0, v))
def smooth(v): v = clamp(v); return v * v * (3 - 2 * v)

def save(name, w, h, f):
    """f(x, y) gives alpha, or (grey, alpha), for the center of a pixel. y goes down."""
    rows = bytearray()
    for y in range(h):
        rows.append(0)
        for x in range(w):
            v = f(x + 0.5, y + 0.5)
            g, a = v if isinstance(v, tuple) else (1.0, v)
            g = round(clamp(g) * 255)
            rows += bytes((g, g, g, round(clamp(a) * 255)))
    def chunk(t, d): return struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d))
    png = b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 6, 0, 0, 0)) + chunk(b'IDAT', zlib.compress(bytes(rows), 9)) + chunk(b'IEND', b'')
    open(os.path.join(OUT, name + '.png'), 'wb').write(png)

def plate(x, y, w, h, tl, br, tr=0, bl=0):
    """Distance to the edge of a plate with cut corners, positive inside."""
    d = min(x, y, w - x, h - y)
    s = math.sqrt(2)
    if tl: d = min(d, (x + y - tl) / s)
    if br: d = min(d, (w - x + h - y - br) / s)
    if tr: d = min(d, (w - x + y - tr) / s)
    if bl: d = min(d, (x + h - y - bl) / s)
    return d

N = 64
save('cut', N, N, lambda x, y: plate(x, y, N, N, 18, 18) + 0.5)
save('cut_line', N, N, lambda x, y: min(plate(x, y, N, N, 18, 18) + 0.5, 3.0 - plate(x, y, N, N, 18, 18)))
save('tab', N, N, lambda x, y: plate(x, y, N, N, 0, 0, 22, 0) + 0.5)
save('oct', N, N, lambda x, y: plate(x, y, N, N, 18, 18, 18, 18) + 0.5)
save('oct_line', N, N, lambda x, y: min(plate(x, y, N, N, 18, 18, 18, 18) + 0.5, 3.5 - plate(x, y, N, N, 18, 18, 18, 18)))
save('tag', 96, 48, lambda x, y: min(plate(x, y, 96, 48, 32, 0, 0, 32) + 0.5, math.hypot(x - 20, y - 24) - 4.5))
save('sheen', 4, 64, lambda x, y: (1 - y / 64) ** 1.6)
save('fade', 128, 4, lambda x, y: 1 - smooth(x / 128))
save('fall', 4, 128, lambda x, y: 1 - smooth(y / 128))
save('glow', 128, 128, lambda x, y: smooth(1 - math.hypot(x - 64, y - 64) / 63) ** 1.5)
save('vignette', 128, 72, lambda x, y: smooth((math.hypot((x - 64) / 64, (y - 36) / 36) - 0.55) / 0.85))

def rays(x, y):
    dx, dy = x - 128, y - 128
    r = math.hypot(dx, dy)
    k = math.sin(math.atan2(dy, dx) * 14) * r * 0.045
    return clamp(k + 0.5) * smooth(1 - r / 127) * smooth(r / 30)
save('rays', 256, 256, rays)

def stripes(x, y):
    p = ((x + y) % 32) - 16      # one dark and one light band on a tile of 32
    return clamp(8.3 - abs(p) + 0.2)
save('stripes', 32, 32, stripes)

def blueprint(x, y):
    d = min(x % 64, 64 - x % 64, y % 64, 64 - y % 64)
    e = min(x % 16, 16 - x % 16, y % 16, 16 - y % 16)
    return max(clamp(1.2 - d) * 0.9, clamp(1.0 - e) * 0.3)
save('grid', 64, 64, blueprint)
save('dots', 32, 32, lambda x, y: clamp(4.6 - math.hypot(x - 16, y - 16)))
print(sorted(os.listdir(OUT)))
