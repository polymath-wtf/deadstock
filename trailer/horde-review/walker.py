"""Ходок — продавец в бумажной пилотке."""
from mesh import Mesh, ROOT, bind, HIP, SPINE, HEAD, FRONT, BACK, SIDES, blend, ring
from details import Face, hand, boot, badge, strap, ear

SKIN, DARK, SHADOW = 'a3a65e','777b42','545334'
SHIRT, FOLD, LIGHT = 'ebce9d','b3936b','ffe6b7'
RED, WINE, BRIGHT = 'b02b24','761d1c','d13a2b'
PANTS, HAIR = '393746','352826'


def legs(m):
    m.loft(PANTS,HIP,(0,508,0,155,111),(0,609,0,190,143),(0,702,0,171,125))
    for k,_,leg in SIDES:
        m.loft(PANTS,leg,(134,292,28,84,75),(137,357,30,91,101),
               (121,403,16,100,99),(108,562,-4,102,127),(94,650,0,87,115),k=k)
        shin,foot = leg+1,leg+2
        if k<0:
            m.crease(PANTS,shin,[
                ((164,87,-6,100,106),[23,-7,5,12,3,-12,-8,-14]),
                ((160,131,7,98,102),[13,9,23,19,12,3,-6,-10]),
                ((155,169,-5,85,88),[-11,10,7,1,14,6,-12,20]),
                ((166,228,0,94,87),[-25,3,13,24,8,-12,6,28]),
                ((171,267,0,110,104),[-20,-39,5,20,-4,-15,1,27]),
                ((142,327,17,86,95),[31,-7,11,12,5,17,-8,-22]),
                ((139,373,23,80,83),[7,4,13,23,-4,18,12,-3])],k=k)
            boot(m,foot,k,163,1.1,'574038','2f2425')
        else:
            m.torn(PANTS,shin,(152,216,3,91,89),
                   [-32,-19,26,-16,-36,-15,33,-8,-19,11,-17,-2,20,-28,-22,-10],
                   (145,270,8,92,91),(137,300,24,80,87),(139,350,24,94,105),(129,378,30,78,86))
            m.patch('252430',shin,99,[(158,244),(188,291),(196,263),(171,230)])
            m.patch(SKIN,shin,100,[(164,245),(187,284),(186,258),(172,237)])
            m.loft(SKIN,shin,(143,38,3,61,63),(143,86,1,57,61),(151,155,0,65,72),(147,267,0,69,70))
            m.loft(SKIN,foot,(154,0,36,81,108),(155,32,45,83,113),
                   (154,52,35,76,98),(143,86,0,59,66),(143,106,-5,53,57))
            for i,(x,w) in enumerate([(101,24),(143,18),(180,16),(214,14)]):
                z = 164-8*i
                m.loft(SKIN,foot,(x,0,z,w,36),(x,24,z,w+1,36),(x,38-3*i,z-6,w-3,32))


def body(m):
    waist = blend(HIP,SPINE,653,786)
    m.torn(SHIRT,waist,(0,652,0,230,169,.72),
           [-4,-16,-41,14,-27,-16,27,-4,-36,-19,16,-21,-43,15,-30,-28],
           (0,725,0,199,144,.65),(0,802,0,197,156),(0,918,0,229,171),
           (0,1036,-14,261,190),(0,1110,-25,226,175),
           (0,1164,-25,157,139),(0,1181,-8,74,98))
    # Collar folds and V of the open work shirt.
    m.panel(SHADOW,SPINE,[(-98,1091,188),(-58,1130,155),(58,1130,155),
                          (98,1091,188),(12,886,182),(-12,886,182)],22)
    m.panel('696637',SPINE,[(-73,1061,191),(74,1061,191),(17,929,185)])
    m.panel(DARK,SPINE,[(-73,1061,191),(17,929,185),(-24,946,185)])
    for k,arm,_ in SIDES:
        def cloth(c,points):
            m.panel(c,SPINE,[(k*x,y,z) for x,y,z in points],8)
        cloth(FOLD,[(16,891,187),(122,1095,181),(139,977,189),(83,945,193)])
        cloth(LIGHT,[(98,1100,201),(126,1092,187),(143,964,209),(88,990,208)])
        cloth(SHIRT,[(88,990,208),(143,964,209),(113,977,206),(64,945,197)])
        # Sleeves are cut to different heights so they stay readable on the arms.
        m.torn(SHIRT,arm,(285,867+12*k,2,113,124),
               [17,-18,31,-3,-41,-11,13,-22,4,32,-16,7,-24,9,-32,-8],
               (264,977,-4,111,130),(232,1060,-18,101,129),
               (205,1118,-28,73,102),(177,1139,-32,40,61),k=k)
        # Split the tear along the crease at y=977. One flat patch would
        # disappear into the fabric on both sides of this fold.
        def tear(c,depth,x0,y0,left,x1,y1,x2,y2,right,x3,y3):
            def corner(x,y):
                return (k*x,y,126+depth-15*max(0,y-977)/83)
            a,b = corner(left,977),corner(right,977)
            m.face(c,arm,[corner(x0,y0),a,b,corner(x3,y3)],FRONT)
            m.face(c,arm,[a,corner(x1,y1),corner(x2,y2),b],FRONT)
        tear('755e43',1.2,241,925,259,273,1001,308,1018,302,292,948)
        tear(DARK,2.2,246,930,263,277,992,305,1011,299,289,949)
        # Triangle folds gathered above the knot.
        m.panel('c7a77d',SPINE,[(k*48,799,-161),(k*128,958,-185),
                               (k*81,897,-173)],6,BACK)
        m.panel(FOLD,SPINE,[(k*52,799,-161),(k*149,869,-161),(k*112,851,-166)],8,BACK)
    m.loft(SHADOW,HEAD,(0,972,47,92,79),(0,1058,79,104,99),(0,1141,120,87,87))
    # A single unbroken apron loop, visible over the collar from above.
    side = [(131,879,180),(143,991,184),(146,1039,183),(140,1100,159),
            (131,1147,129),(121,1169,88),(110,1180,25),(91,1183,-15),(58,1185,-41)]
    across = [(1,0,0)]*6+[(1,0,-.26),(.83,0,-.55),(.32,0,-1)]
    def mirror(rows):
        return [(-x,y,z) for x,y,z in reversed(rows)]
    strap(m,RED,side+[(0,1185,-50)]+mirror(side),34,9,across+[(0,0,-1)]+mirror(across))
    # Sash, bib, scalloped hanging apron and its actual knots on the back.
    m.loft(WINE,waist,(0,747,0,196,158,.69),(0,769,0,210,171,.67),(0,801,0,205,167,.67))
    m.loft(RED,waist,(0,754,0,203,163,.69),(0,785,0,211,171,.67))
    rows = [[(-156,904,185),(-85,901,187),(10,898,190),(94,904,187),(155,913,184)],
            [(-159,838,184),(-85,834,192),(0,833,195),(86,837,192),(164,842,182)],
            [(-177,782,170),(-109,780,193),(0,778,201),(112,780,193),(177,782,170)],
            [(-179,772,147),(-129,758,185),(0,753,204),(129,758,185),(178,768,147)]]
    def strip(a,b,c,weights):
        for i in range(len(a)-1):
            m.face(c,weights,[a[i],b[i],b[i+1],a[i+1]],FRONT)
    for a,b in zip(rows[:2],rows[1:]):
        strip(a,b,RED,waist)
    def cloth_weights(p):
        if p[1]>653:
            return waist(p)
        # Allow each half of the apron to move with the corresponding thigh.
        return HIP,9 if p[0]>0 else 12,min(.77,(653-p[1])*.0038)*min(1,abs(p[0])/90)
    skirt = [[rows[-1][0],rows[-1][1],(-83,756,192),(-34,754,199),rows[-1][2],
              (92,757,190),(118,758,187),rows[-1][3],(157,764,163),rows[-1][4]],
             [(-198,563,166),(-145,581,210),(-100,535,210),(-39,602,183),(24,541,209),
              (90,567,189),(113,585,188),(130,539,191),(167,576,183),(199,573,168)],
             [(-216,414,189),(-153,448,225),(-128,404,214),(-40,399,187),(34,380,215),
              (100,373,196),(116,420,197),(127,362,205),(159,403,196),(206,398,187)]]
    # Join the five bib columns directly to the ten skirt columns.
    for i,(left,right) in enumerate([(0,1),(1,4),(4,7),(7,9)]):
        m.face(WINE,waist,[rows[2][i],skirt[0][right],rows[2][i+1]],FRONT)
        for j in range(left,right):
            m.face(WINE,waist,[rows[2][i],skirt[0][j],skirt[0][j+1]],FRONT)
    for a,b in zip(skirt,skirt[1:]):
        strip(a,b,RED,cloth_weights)
    m.panel('5f1d20',cloth_weights,[(-177,473,219),(-150,515,221),(-111,530,219),(-124,486,221)],12)
    m.panel(PANTS,cloth_weights,[(-172,477,221),(-150,506,223),(-118,523,221),(-126,488,223)])
    badge(m,111,854,196,.98)
    m.loft(RED,waist,(0,745,-181,20,22),(0,776,-184,34,30),(0,800,-174,26,24))
    for k in (-1,1):
        m.loft(RED,waist,(66,676+10*k,-224,24,14),(63,698,-225,37,23),
               (39,748,-207,32,23),(14,778,-187,13,13),k=k)
        m.panel(RED,waist,[(x*k,y,z) for x,y,z in [(5,766,-198),(30,759,-202),
                (63,559+27*k,-226),(12,584+20*k,-225)]],9,BACK)


def arms(m):
    for k,arm,_ in SIDES:
        # The hand curves forward of the pivot. Share the same weight ramp
        # across both shells so the wrist stays closed as it flexes.
        wrist = blend(arm+2,arm+1,468,670)
        m.loft('898c4d',arm,(295,729,3,52,55),(302,771,13,74,78),
               (271,851,6,79,85),(248,970,0,85,89),k=k)
        m.crease(SKIN,wrist,[
            ((347,534,91,52,55),[4,8,9,-4,11,-5,2,5]),
            ((367,602,59,63,68),[18,19,8,-11,7,-7,-24,-16]),
            ((365,658,34,95,98),[32,2,21,20,-19,3,-15,13]),
            ((331,735,16,87,89),[15,5,-12,9,0,-6,-8,21]),
            ((297,788,10,67,68),[10,18,7,-6,-9,19,2,-8]),
            ((285,810,7,48,54),[0]*8)],k=k)
        hand(m,wrist,k,(347*k,553,89),1.39,SKIN,'969953',1.26)


def head(m):
    # Lean the whole jaw out in front of the collar, keeping the head pivot in the neck.
    m.loft(SKIN,HEAD,(0,1029,266,67,65,.8),(0,1045,236,88,98,.76),
           (0,1085,226,90,106,.74),(0,1118,208,96,123,.74),(0,1151,191,107,134,.73),(0,1168,186,109,139,.73),
           (0,1211,179,106,146,.76),(0,1248,182,96,127,.54),(0,1289,173,79,98))
    m.loft(HAIR,HEAD,(0,1138,103,82,68,.78),(0,1203,118,114,101,.78),
           (0,1221,136,112,111,.71),(0,1246,158,108,115,.54),(0,1276,165,87,108))
    for k in (-1,1):
        ear(m,k,(116,1166,207),18,32,SKIN,DARK,9)
        m.spike(HAIR,HEAD,ring(95*k,1240,190,20,68), (122*k,1202,136))
        m.spike(HAIR,HEAD,ring(88*k,1241,246,21,37), (97*k,1168,251))
    face = Face(m,(0,1179,326),1,1.13,1)
    face.glare(SKIN,'58522a','30281b','+ffcd00','+fff532')
    face.nose(SKIN,'514623')
    face.snarl(7,51,-55,-78)
    face.plane('858844',[(-53,-88,8),(0,-82,7),(54,-89,8),(26,-81,8),(-36,-81,8)],depth=5)
    face.plane('b2b464',[(-58,-117,8),(-39,-95,10),(2,-91,11),(51,-100,9),(59,-117,7)],depth=6)
    # The folded paper cap has a high ridge, turned-up corners and a continuous stripe.
    def contour(y,scale):
        pts = [(0,0,187),(94,12,149),(113,14,83),(113,13,-79),(0,3,-153),
               (-113,13,-79),(-113,14,83),(-94,12,149)]
        return [(x*scale,y+dy+x*.082,163+z*scale) for x,dy,z in pts]
    a,b,c,d = contour(1233,1.06),contour(1269,1.05),contour(1285,1.046),contour(1326,.97)
    e = [(-4,1341,328),(42,1356,283),(62,1363,222),(54,1387,76),(-8,1398,20),
         (-58,1374,71),(-71,1352,219),(-56,1346,287)]
    for color,low,high in [(RED,a,b),('ffe2b1',b,c),(BRIGHT,c,d),(RED,d,e)]:
        m.shell(color,HEAD,[low,high],caps=False)
    m.face(WINE,HEAD,a[::-1])
    m.face('a3241d',HEAD,e,(0,1,0))


def build():
    m = Mesh('Walker',bind(620,1060,210,1000,95,230,220))
    legs(m)
    body(m)
    arms(m)
    head(m)
    return m


if __name__ == '__main__':
    build().write(ROOT/'walker.glb')
