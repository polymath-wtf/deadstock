# Text font of the game: Rubik (OFL, github.com/googlefonts/rubik) with one fixed weight and the signs it lacks.
# Usage: python Tools/build_text_font.py "Rubik[wght].ttf"   (needs fonttools)
import math, os, sys
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', '_Game', 'Art', 'UI', 'Rubik.ttf')
WEIGHT = 430  # a bit heavier than Regular: the text is light on dark plates

font = instancer.instantiateVariableFont(TTFont(sys.argv[1]), {'wght': WEIGHT})

def add(char, name, width, points):
    pen = TTGlyphPen(None)
    pen.moveTo(points[0])
    for p in points[1:]: pen.lineTo(p)
    pen.closePath()
    font.setGlyphOrder(font.getGlyphOrder() + [name])
    font['glyf'][name] = glyph = pen.glyph()
    glyph.recalcBounds(font['glyf'])
    font['hmtx'][name] = (width, glyph.xMin)
    for table in font['cmap'].tables:
        if table.isUnicode(): table.cmap[ord(char)] = name

def star(x, y, big, small):
    return [(round(x + math.sin(i * math.pi / 5) * r), round(y + math.cos(i * math.pi / 5) * r)) for i in range(10) for r in [small if i % 2 else big]]

add('★', 'star.game', 800, star(400, 340, 390, 175))
add('→', 'arrow.game', 760, [(60, 310), (60, 400), (510, 400), (360, 550), (425, 615), (685, 355), (425, 95), (360, 160), (510, 310)])
font.save(OUT)
print('saved', os.path.getsize(OUT))
