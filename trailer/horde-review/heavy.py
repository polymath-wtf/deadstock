"""Громила — грузчик с шиной через плечо и буксировочной цепью."""
from math import sin,cos,tau
from mesh import (Mesh, ROOT, bind, HIP, SPINE, HEAD, FRONT, BACK, SIDES,
                  blend, ring, add, sub, mul, cross, unit, ellipse)
from details import Face, boot, ear

SKIN, SHADE, DARK = 'ad83b6','815d88','563859'
VEST, GOLD, TAPE = 'f5ce14','c19b10','b6a996'
SHIRT, FOLD = 'd8bda0','997764'
GLOVE, PANTS, BELT = '5b4033','373648','241e28'


def trousers(m):
    m.loft(PANTS,HIP,(0,569,5,127,148),(0,629,0,264,188),
           (0,743,0,296,219,.66),(0,816,0,278,210))
    m.loft(BELT,HIP,(0,783,0,292,220,.7),(0,841,0,291,219,.7))
    m.box('766052',HIP,(0,806,224),(115,64,17),7)
    m.box('433136',HIP,(0,806,234),(81,40,8))
    for k,_,leg in SIDES:
        m.crease(PANTS,leg,[
            ((217,327,11,115,136),[8,-14,3,-12,6,31,-1,4]),
            ((224,382,24,142,162),[42,1,-27,21,27,12,15,-25]),
            ((197,533,3,150,173),[-16,-27,14,-9,-4,28,44,28]),
            ((168,696,1,159,194,.58),[28,35,-6,16,-15,12,18,4]),
            ((151,796,1,137,174,.55),[0]*8)],k)
        m.crease(PANTS,leg+1,[
            ((228,201,-12,109,128),[11,2,-13,17,9,-11,13,8]),
            ((226,243,-15,136,158),[37,0,-6,28,10,19,1,47]),
            ((221,298,-4,166,175),[32,38,29,-16,10,24,52,-11]),
            ((211,366,13,138,155),[-12,23,3,20,-21,4,6,8]),
            ((216,414,24,136,148),[5,-22,-8,0,13,17,10,11])],k)
        m.loft('372b29',leg+1,(224,159,0,111,111),(223,232,0,116,136),k=k)
        boot(m,leg+2,k,225,1.8,'4f3b34','251e20','95867e')
    # A split over the knee with fabric pulled down at one corner.
    m.panel('211b25',12,[(-298,540,178),(-237,613,185),(-188,551,182),(-247,498,181)],14)
    m.panel(SHADE,12,[(-291,542,179),(-237,588,186),(-195,551,183),(-245,510,182)])
    m.panel('544c5b',12,[(-298,540,178),(-258,531,189),(-245,495,180)])


def chain(m):
    # Elliptic links alternate their planes where the chain wraps around the belt.
    def curve(t):
        a = .14+1.98*t
        return 365*sin(a),854-214*sin(t*tau/2),264*cos(a)+92*sin(t*tau/2)
    for i in range(13):
        t = i/12
        p = curve(t)
        along = unit(sub(curve(t+.01),curve(t-.01)))
        radial = unit((p[0],0,p[2]))
        transverse = unit(cross(radial,along))
        if i%2:
            transverse = unit(add(mul(transverse,.28),cross(along,transverse)))
        loop = ellipse(p,along,transverse,48,25,8)
        m.cable('c1b09c' if i%2==0 else '998d82',HIP,loop,9,5,True,unit(cross(along,transverse)))


def vest(m):
    waist = blend(HIP,SPINE,706,836)
    m.loft(SHIRT,waist,(0,819,1,283,221,.69),(0,964,11,306,243,.65),
           (0,1160,4,340,259,.66),(0,1380,-33,337,224,.64),
           (0,1470,-41,205,161),(0,1483,-33,143,123))
    m.torn(VEST,waist,(0,824,4,332,248,.75,.62),
           [16,-20,35,-11,4,-13,12,19,-21,17,-47,9,-8,-13,14,-23],
           (0,946,2,326,269,.73,.64),(0,1077,6,353,278,.7),
           (0,1289,-11,385,268,.65),(0,1401,-38,365,249,.59),
           (0,1473,-35,229,182),(0,1509,-15,140,137))
    # The reflective band is continuous around the back and both sides.
    m.loft(TAPE,SPINE,(0,940,3,329,272,.73,.64),(0,1011,6,344,277,.716,.55))
    m.panel('33272c',SPINE,[(-6,835,259),(6,835,259),(4,1027,289),(-4,1027,289)],10)
    # Shirt follows the convex chest. Sharing a spine across the V prevents
    # the vest from punching through at the body's widest cross-section.
    m.panel('bea28b',SPINE,[(0,1016,293),(85,1160,291),(-85,1160,291)],18)
    m.panel('9f7e70',SPINE,[(-86,1160,291),(86,1160,291),(150,1338,267),(-150,1338,267)],21)
    m.panel(DARK,SPINE,[(0,1190,297),(48,1255,302),(104,1370,288),
                        (-104,1370,288),(-48,1255,302)],32)
    m.panel(DARK,SPINE,[(-104,1370,288),(104,1370,288),(78,1414,221),
                        (-78,1414,221)],24)
    for k,arm,_ in SIDES:
        def panel(c,pts,thickness=8):
            m.panel(c,SPINE,[(k*x,y,z) for x,y,z in pts],thickness)
        # Extra points and triangular flaps at the opening.
        panel(VEST,[(6,916,270),(144,926,273),(158,839,261),(74,747+25*k,258),(6,845,261)],8)
        panel('e9ceb1',[(47,1103,298),(122,1255,306),(48,1255,302)],12)
        panel(SHIRT,[(48,1255,302),(104,1370,288),(138,1381,285),(145,1263,308),(122,1255,306)],15)
        panel('ffe02b',[(145,1263,308),(138,1381,285),(206,1385,270),(232,1280,283)],21)
        panel('ffe02b',[(138,1381,285),(148,1462,170),(206,1385,270)],19)
        panel(GOLD,[(145,1263,308),(232,1280,283),(155,1236,291)],16)
        panel(VEST,[(0,1016,293),(122,1255,306),(145,1263,308),(155,1236,291)],10)
        # Frayed work shirt under the safety vest.
        m.torn(SHIRT,arm,(458,1232,0,169,173),
               [18,-41,-60,-9,47,-18,38,-31,22,-14,19,-44,-13,-51,17,-21],
               (435,1310,-6,161,175),(407,1375,-12,133,155),
               (365,1411,-15,106,121),(316,1420,-14,60,78),k=k)
        if k<0:
            m.panel('624255',arm,[(-524,1271,173),(-506,1310,171),(-448,1310,171),(-455,1277,173)])
            m.panel(SHADE,arm,[(-520,1274,174),(-502,1303,173),(-450,1306,173),(-462,1277,174)])
    m.panel('4e362c',SPINE,[(-196,797,263),(-233,840,258),(-187,888,272),(-169,833,268)])
    m.panel(PANTS,SPINE,[(-197,806,265),(-223,837,262),(-189,873,273),(-177,837,269)])
    # Cloth visible through the tears follows both slopes of the vest.
    m.panel(GOLD,SPINE,[(-245,1077,286),(-146,1173,274),(-98,1083,285)])
    m.panel(FOLD,SPINE,[(-235,1079,287),(-147,1157,277),(-107,1087,286)])
    def cut(c,d,points):
        m.panel(c,SPINE,[(x,y,-272-d-(y-1077)*7/212) for x,y in points],0,BACK)
    cut('645043',2,[(-134,1148),(-212,1100),(-170,1216),(-64,1275),(-90,1110)])
    cut(SHIRT,3,[(-135,1154),(-202,1113),(-164,1205),(-69,1263),(-96,1124)])
    cut(SHADE,4,[(-164,1205),(-69,1263),(-78,1209)])


def tyre(m):
    # Axis slopes toward the collar. The inner sidewall passes behind the deltoid.
    centre = (309,1243,5)
    axis = unit((1,-.32,.16))
    up = unit(cross(FRONT,axis))
    forward = cross(axis,up)
    def point(a,x,r):
        return add(centre,add(mul(axis,x),add(mul(up,r*cos(a)),mul(forward,r*1.03*sin(a)))))
    profile = [(-77,223),(-103,242),(-103,300),(-82,338),(-8,344),
               (0,333),(8,344),(82,338),(103,300),(103,241),(76,223)]
    count = 22
    rows = [[point(tau*i/count,x,r) for x,r in profile] for i in range(count)]
    for i,row in enumerate(rows):
        prev = rows[i-1]
        for j in range(len(row)):
            c = '211e20' if j in (0,1,5,6,10) else '302c2d' if j in (2,9) else '393435'
            m.face(c,SPINE,[prev[j-1],row[j-1],row[j],prev[j]])
        a = tau*i/count
        for k in (-1,1):
            # Chevron grooves bend over each shoulder of the rubber tread.
            for x0,r0,x1,r1,offset0,offset1 in [(10,345,82,339,0,.065),(82,339,105,301,.065,.078)]:
                m.face('1c191b',SPINE, [point(a+offset0,x0*k,r0),point(a+offset0+.033,x0*k,r0),
                                         point(a+offset1+.033,x1*k,r1),point(a+offset1,x1*k,r1)],
                       sub(point(a,0,1),centre))


def glove(m,k,b):
    # Padded palm, thick fingers curling inwards. Keep a notch between
    # the thumb and the first finger, readable against the dark trousers.
    m.loft(GLOVE,b,(508,464,173,98,103,.67),(512,502,175,115,124,.68),
           (509,559,161,113,118,.69),(495,614,137,87,96,.7),(488,657,123,72,84),k=k)
    def digit(c,pts,r):
        m.cable(c,b,[(x*k,y,z) for x,y,z in pts],r,6)
    digit('604434',[(440,561,208),(395,532,233),(360,480,239),(366,434,231)],
          [60,52,44,34])
    digit(GLOVE,[(476,513,246),(472,446,254),(468,402,251),(426,364,235),(406,368,232)],
          [54,51,47,39,29])
    digit('573b2f',[(549,510,193),(554,426,199),(532,364,196),(472,326,184),(439,342,185)],
          [59,52,49,41,31])
    digit('50352c',[(569,514,111),(575,434,111),(559,388,99),(514,350,96),(481,365,99)],
          [51,46,42,37,29])


def arms(m):
    for k,arm,_ in SIDES:
        m.crease(SKIN,arm,[
            ((506,907,13,92,109),[0]*8),
            ((523,979,6,121,140),[15,-21,9,-12,21,3,-11,7]),
            ((484,1082,35,144,163),[33,-13,12,13,-30,8,6,-29]),
            ((457,1194,4,135,153),[5,1,7,-2,13,2,8,-2]),
            ((437,1311,-9,122,140),[0]*8)],k)
        wrist = blend(arm+2,arm+1,478,729)
        m.crease(SKIN,wrist,[
            ((497,676,129,91,99),[0]*8),
            ((527,774,95,114,131),[27,-13,-16,33,6,22,-9,-22]),
            ((537,869,60,141,155),[-22,42,15,-30,21,-7,-27,42]),
            ((524,943,20,133,139),[5,6,-8,15,11,-30,18,32]),
            ((505,1001,17,104,116),[16,-4,0,-4,-7,6,10,-17])],k)
        m.crease(GLOVE,wrist,[
            ((495,622,137,114,129),[-24,-24,-18,-12,19,22,25,23]),
            ((504,713,115,124,142),[-28,-23,-18,-11,18,21,28,24]),
            ((504,724,115,115,127),[-28,-23,-18,-11,18,21,28,24])],k)
        m.crease('372524',wrist,[
            ((495,607,137,107,122),[-24,-24,-18,-12,19,22,25,23]),
            ((497,644,128,109,122),[-24,-24,-18,-12,19,22,25,23])],k)
        glove(m,k,wrist)


def head(m):
    m.loft(DARK,blend(SPINE,HEAD,1305,1380),(0,1243,114,90,124),(0,1386,90,133,185),
           (0,1519,78,113,131))
    m.loft(SKIN,HEAD,(0,1357,231,110,112,.81),(0,1386,209,143,139,.76),
           (0,1441,172,135,158,.78),(0,1478,165,126,175,.77),(0,1505,151,123,169,.75),
           (0,1562,141,125,179,.81),(0,1635,126,116,190,.77),(0,1681,100,106,144,.66))
    f = Face(m,(0,1562,321),1.23,1.16,1.2)
    f.glare(SKIN,DARK,'2c152b','+f00027','+ff1534')
    f.nose(SKIN,DARK)
    # An oversized, projecting lower jaw and two tusks growing from its corners.
    m.loft('996ba2',HEAD,(0,1354,278,103,84,.79),(0,1386,284,144,97,.82),
           (0,1446,277,126,92,.84),(0,1461,262,87,83,.81))
    m.panel('412335',HEAD,[(-106,1458,364),(-89,1475,349),(-34,1480,342),
                            (37,1480,342),(96,1472,349),(110,1454,364)],38)
    m.panel('c18ac1',HEAD,[(-108,1448,371),(-64,1463,368),(18,1468,365),
                             (100,1451,372),(40,1448,377),(-73,1446,377)],25)
    for k in (-1,1):
        m.pin('ffe8bd',HEAD,(78*k,1451,358),(88*k,1529,345),22,1,5)
        m.pin('e5c599',HEAD,(44*k,1460,358),(47*k,1473,351),7,1,4)
        ear(m,k,(139,1543,139),26,46,SHADE,DARK,10)
    hair = '48244e'
    m.loft(hair,HEAD,(0,1545,41,97,105),(0,1607,64,135,132),
           (0,1660,117,137,183,.73),(0,1704,95,97,125))
    for k in (-1,1):
        m.spike(hair,HEAD,ring(108*k,1658,208,29,90),(119*k,1588,218))
        m.spike(hair,HEAD,ring(91*k,1655,142,44,101),(146*k,1627,5))
    for i,(x,z,u,v,w) in enumerate([(-70,157,-124,1703,67),(-53,249,23,1734,180),
                                    (31,228,92,1733,95),(74,133,138,1694,19),
                                    (0,73,28,1722,-53),(0,255,16,1632,323)]):
        m.spike('572c60' if i%2 else hair,HEAD,ring(x,1667,z,52,48),(u,v,w))


def build():
    m = Mesh('Heavy',bind(660,1360,420,1280,170,360,340,100))
    trousers(m)
    chain(m)
    vest(m)
    arms(m)
    tyre(m)
    head(m)
    return m


if __name__ == '__main__':
    build().write(ROOT/'heavy.glb')
