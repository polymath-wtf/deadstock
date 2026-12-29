"""Shared language for angular faces, workwear and hands."""
from mesh import FRONT, HEAD, SPINE, RIGHT, add, cross, mul, sub, tone, unit


def ear(m,k,center,w,h,skin,shade,lean=0):
    """One closed ear with a bevelled rim and recessed inner face."""
    x,y,z = center
    outline = [(-.75,-.81),(.08,-1),(.86,-.33),(1,.77),(.4,1),(-.84,.58)]
    def contour(scale,d):
        row = [(k*(x+w*(scale*u+.60*d)+lean*v*scale), y+h*v*scale,
                z+w*(.80*d-.74*u*scale)) for u,v in outline]
        return row if k>0 else row[::-1]
    base,edge,rim,lip,inside = [contour(*p) for p in
        [(.76,-1.25),(1,0),(.82,.52),(.48,.52),(.37,.23)]]
    m.face(skin,HEAD,base[::-1])
    m.shell(skin,HEAD,[base,edge,rim,lip],caps=False)
    m.shell(shade,HEAD,[lip,inside],caps=False)
    m.face(shade,HEAD,inside)


def hand(m,b,k,at,scale,color,shade,spread=1):
    """A hooked thumb with three independently bent, block-cut fingers."""
    def pos(x,y,z):
        return add(at,mul((x*k,y,z),scale))
    def row(x,y,z,w,d):
        return (*pos(x,y,z),w*scale,d*scale,.65)
    m.loft(color,b,row(7,-88,20,52,62),row(10,-55,14,54,58),
           row(0,-6,0,39,45),row(-1,16,-1,31,34))
    m.cable(color,b,[pos(-20,-46,35),pos(-62,-53,60),pos(-83,-78,64),pos(-84,-109,55)],
            [r*scale for r in (30,24,20,16)],5)
    for i,(side,forward,length) in enumerate([(-30,64,62),(12,36,90),(46,-6,78)]):
        x = side*spread
        h = -72-length
        path = [pos(side*.7,-65,forward*.66),pos(x,-93,forward),
                pos(x+6,h+25,forward+10),pos(x-14,h,forward+21),pos(x-34,h+1,forward+22)]
        m.cable(color if i!=2 else shade,b,path,[v*scale for v in (22,22,19,17,13)],5)


def boot(m,b,k,x,scale,leather,sole,cap=None):
    def row(y,z,w,d):
        return k*x,y*scale,z*scale,w*scale,d*scale,.71,.62
    if cap:
        # Steel-toed work boots sit on a separate heel and raised tread.
        m.loft(sole,b,row(10,46,79,134),row(16,46,82,137),row(31,46,82,137))
        m.loft(sole,b,row(0,-40,76,46),row(14,-40,80,48))
        for z in (47,84,121):
            m.box(sole,b,(k*x,7*scale,z*scale),mul((157,14,30),scale))
        for dx in (-53,0,53):
            m.box(sole,b,(k*x+dx*scale,7*scale,(158 if dx else 162)*scale),
                  mul((44,14,34),scale))
    else:
        m.loft(sole,b,row(0,46,78,132),row(9,46,82,137),row(29,46,82,137))
    m.loft(leather,b,row(26,46,79,134),row(57,45,78,132),row(79,39,72,121),
           row(87,13,66,92),row(121,-6,61,73),row(148,-11,63,67))
    m.loft(tone(leather,.72),b,row(123,-9,65,73),row(146,-9,66,72))
    if cap:
        m.loft(cap,b,row(30,140,80,44),row(60,137,78,45),row(78,133,73,34),
               row(82,121,65,29))
    else:
        for y,z in [(92,96),(104,83)]:
            m.box(sole,b,(x*k,y*scale,z*scale),mul((76,7,12),scale))


def badge(m,x,y,z,scale=1):
    for col,dx,dy,dz,w,h,d in [('4c3530',0,0,0,91,54,10),('ebd9af',0,0,6,84,46,7),
                                ('4e3b33',0,25,10,24,24,9),('978575',0,30,15,17,8,4)]:
        m.box(col,SPINE,add((x,y,z),mul((dx,dy,dz),scale)),mul((w,h,d),scale))


def strap(m,color,path,width,depth,across=None):
    """Keep a rectangular cross section as a strap folds over a shoulder."""
    rows = []
    for i,p in enumerate(path):
        tangent = sub(path[min(i+1,len(path)-1)],path[max(0,i-1)])
        side = unit(across[i]) if across else RIGHT
        normal = mul(unit(cross(side,tangent)),depth/2)
        rows.append([add(add(p,mul(side,u*width/2)),mul(normal,v))
                     for u,v in [(1,1),(1,-1),(-1,-1),(-1,1)]])
    m.shell(color,SPINE,rows)


class Face:
    """Local frame centred on the bridge of the nose. Positive Z comes out of the face."""
    def __init__(self,m,origin,sx=1,sy=1,sz=1):
        self.m,self.origin,self.scale = m,origin,(sx,sy,sz)

    def point(self,x,y,z,k=1):
        sx,sy,sz = self.scale
        return add(self.origin,(x*k*sx,y*sy,z*sz))

    def plane(self,c,pts,k=1,depth=0):
        self.m.panel(c,HEAD,[self.point(x,y,z,k) for x,y,z in pts],depth,FRONT)

    def flat(self,c,z,pts,k=1,depth=0):
        self.plane(c,[(x,y,z) for x,y in pts],k,depth)

    def glare(self,skin,shadow,rim,iris,core):
        for k in (-1,1):
            # Keep the graphic layers close to the broad front plane of the skull.
            self.flat(shadow,1,[(8,6),(78,24),(80,-6),(58,-31),(30,-27),(11,-12)],k)
            self.flat(rim,2,[(9,7),(73,21),(75,1),(60,-20),(35,-21)],k)
            self.flat(iris,3,[(18,2),(67,11),(59,-4),(47,-10),(33,-9)],k)
            self.flat(core,3.8,[(23,1),(61,8),(53,-3),(38,-6)],k)
            # The ridge tapers back into the temple at its outer end.
            self.plane(skin,[(2,12,11),(9,34,-2),(67,44,-5),(80,30,5)],k)
            self.plane(skin,[(80,30,5),(67,44,-5),(83,28,-33)],k)
            self.plane(shadow,[(2,12,11),(80,30,5),(77,16,3),(9,4,4)],k)
            self.plane(tone(skin,.87),[(80,30,5),(83,28,-33),(77,16,3)],k)
            self.plane(tone(skin,.82),[(11,-21,2),(39,-34,4),(79,-24,1),(51,-50,6)],k)
            self.plane(shadow,[(51,-50,6),(79,-24,1),(79,-43,5),(65,-66,10)],k)
            self.plane(shadow,[(79,-24,1),(94,-13,-36),(79,-43,5)],k)
            # Return the underside of the cheekbone into the jaw.
            self.plane(shadow,[(79,-43,5),(65,-66,10),(71,-57,-25)],k)
            self.plane(shadow,[(65,-66,10),(51,-50,6),(50,-50,-8)],k)
            self.plane(skin,[(51,-50,6),(11,-21,2),(50,-50,-8)],k)

    def nose(self,skin,shade):
        # The tip, bridge and two nostrils meet on the same edges. Only the
        # centre of the nose projects beyond the flat graphic eye sockets.
        bridge,ridge,tip = (0,13,-2),(0,-23,15),(0,-37,25)
        for k in (-1,1):
            side,wing,edge = (11,-12,-2),(23,-36,-1),(11,-33,13)
            self.plane(skin,[ridge,bridge,side],k)
            self.plane(skin,[ridge,side,wing,edge],k)
            self.plane(skin,[edge,wing,tip],k)
            self.plane(tone(skin,1.11),[ridge,edge,tip],k)
            self.plane(shade,[tip,wing,(13,-44,-1),(0,-47,-1)],k)

    def snarl(self,z,width,top,bottom,teeth='efce87',cavity='231c23'):
        w = width
        self.flat(cavity,z, [(-w,bottom-7),(-w*.88,top-12),(-w*.61,top-2),(-w*.2,top),
                             (w*.52,top-1),(w*.86,top-10),(w,bottom-7),
                             (w*.52,bottom-1),(0,bottom),(-w*.54,bottom-1)],depth=10)
        for i,x in enumerate([-.68,-.29,.4,.69]):
            y = top-2-abs(x)**3*18
            self.flat(teeth,z+1,[(w*(x-.11),y-2),(w*(x+.09),y-1),(w*(x-.02),y-10-(i%2)*3)])
        for x in [-.48,.08,.51]:
            self.flat(teeth,z+1,[(w*(x-.12),bottom-2),(w*x,bottom+8),(w*(x+.11),bottom-1)])
