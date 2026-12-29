"""Faceted character meshes. Author in mm (+Y up, +Z front), export in metres."""
from math import sin, cos, tau, sqrt
from pathlib import Path
import json
import struct

ROOT = Path(__file__).resolve().parent
HIP, SPINE, HEAD = 0, 1, 2
FRONT, BACK = (0,0,1), (0,0,-1)
UP, RIGHT = (0,1,0), (1,0,0)
# Unity's local X is reflected for right-handed glTF. In a front view ArmR
# appears to the viewer's left, including the Director's striking arm.
SIDES = [(-1,6,12), (1,3,9)]


def add(a,b):
    return tuple(x+y for x,y in zip(a,b))


def sub(a,b):
    return tuple(x-y for x,y in zip(a,b))


def mul(a,k):
    return tuple(x*k for x in a)


def mix(a,b,k):
    return add(mul(a,1-k),mul(b,k))


def dot(a,b):
    return sum(x*y for x,y in zip(a,b))


def cross(a,b):
    x,y,z = a
    u,v,w = b
    return y*w-z*v, z*u-x*w, x*v-y*u


def unit(v):
    return mul(v,1/sqrt(dot(v,v)))


def tone(color,factor):
    return bytes(max(0,min(255,round(v*factor))) for v in bytes.fromhex(color)).hex()


def linear(color):
    return tuple(((v/255+.055)/1.055)**2.4 if v>10 else v/3294.6 for v in bytes.fromhex(color))


def bind(hip,neck,sx,sy,lx,upper,lower,ankle=80):
    """CharacterArt.Body joint names, dimensions and hierarchy."""
    joints = [('Hips',-1,(0,hip,0)),('Spine',0,(0,hip+80,0)),('Head',1,(0,neck,0))]
    for k,side in [(1,'L'),(-1,'R')]:
        i = len(joints)
        joints.extend([('Arm'+side,1,(sx*k,sy,0)),
                       ('Fore'+side,i,((sx+30)*k,sy-upper,0)),
                       ('Hand'+side,i+1,((sx+40)*k,sy-upper-lower,0))])
    for k,side in [(1,'L'),(-1,'R')]:
        i = len(joints)
        joints.extend([('Leg'+side,0,(lx*k,hip,0)),
                       ('Shin'+side,i,(lx*k,(hip+ankle)/2,0)),
                       ('Foot'+side,i+1,(lx*k,ankle,0))])
    return joints


def blend(low,high,y0,y1):
    return lambda p: (low,high,min(1,max(0,(p[1]-y0)/(y1-y0))))


def ring(x,y,z,w,d,f=.58,s=.48):
    """Octagon, first edge 7→0 is flat at the front."""
    return [(x+u*w,y,z+v*d) for u,v in
            [(f,1),(1,s),(1,-s),(f,-1),(-f,-1),(-1,-s),(-1,s),(-f,1)]]


def rag(row, offsets):
    """Cut a non-repeating serrated silhouette into a garment hem."""
    assert len(offsets) == 2*len(row)
    cut = []
    for i,q in enumerate(row):
        for p,dy in [(mix(row[i-1],q,.48),offsets[i*2]), (q,offsets[i*2+1])]:
            cut.append(add(p,(0,dy,0)))
    return cut


def ellipse(origin,u,v,a,b,n,phase=0):
    return [add(origin,add(mul(u,a*cos(tau*i/n+phase)),mul(v,b*sin(tau*i/n+phase)))) for i in range(n)]


class Mesh:
    def __init__(self, name, joints):
        self.name = name
        self.joints = joints
        self.tris = []

    def face(self, color, bone, points, toward=None):
        """Fan of a convex panel. Prefix a hex colour with + for luminous inlays."""
        for i in range(1,len(points)-1):
            tri = (points[0],points[i],points[i+1])
            n = cross(sub(tri[1],tri[0]),sub(tri[2],tri[0]))
            if dot(n,n) < 1e-10:
                continue
            if toward and dot(n,toward) < 0:
                tri = tri[::-1]
                n = mul(n,-1)
            self.tris.append((color,bone,tri,unit(n)))

    def panel(self,color,bone,points,depth=0,toward=FRONT):
        """Front plane with optional sides and backing, useful for lapels and labels."""
        # Mirroring a label reverses its outline. Normalize the loop before
        # extruding so both the visible face and the side walls point out.
        if sum(dot(cross(points[i-1],p),toward) for i,p in enumerate(points)) < 0:
            points = [points[0],*points[:0:-1]]
        # Choose a fan origin which sees the entire outline, including notches.
        # This keeps the triangles inside a concave mouth or lapel.
        for i in range(len(points)):
            fan = points[i:]+points[:i]
            rays = [sub(p,fan[0]) for p in fan[1:]]
            if all(dot(cross(a,b),toward)>0 for a,b in zip(rays,rays[1:])):
                points = fan
                break
        else:
            raise ValueError(f'Split this outline into smaller panels: {points}')
        self.face(color,bone,points,toward)
        if depth:
            rear = [sub(p,mul(toward,depth)) for p in points]
            self.face(color,bone,rear,mul(toward,-1))
            for i in range(len(points)):
                self.face(color,bone,[points[i-1],rear[i-1],rear[i],points[i]])

    def patch(self,color,bone,z,points,depth=0,side=1):
        self.panel(color,bone,[(side*x,y,z) for x,y in points],depth,FRONT if z>0 else BACK)

    def shell(self,color,bone,rows,caps=True,closed=False):
        """Skin parallel contours; short edges are bevels, long ones define the planes."""
        if caps and not closed:
            self.face(color,bone,rows[0][::-1])
            self.face(color,bone,rows[-1])
        for a,b in zip(rows,rows[1:]+(rows[:1] if closed else [])):
            assert len(a)==len(b)
            for i in range(len(a)):
                self.face(color,bone,[a[i-1],a[i],b[i],b[i-1]])

    def loft(self,color,bone,*rows,k=1):
        self.shell(color,bone,[ring(x*k,*rest) for x,*rest in rows])

    def crease(self,color,bone,rows,k=1):
        """Lift individual corners to shape diagonal folds across broad cloth panels."""
        shape = []
        for section,heights in rows:
            row = ring(section[0]*k,*section[1:])
            shape.append([add(p,(0,heights[(i if k==1 else 7-i)],0)) for i,p in enumerate(row)])
        self.shell(color,bone,shape)

    def torn(self,color,bone,hem,offsets,*rows,k=1):
        """Single jagged edge returning to regular topology on the next row."""
        shape = [ring(x*k,*rest) for x,*rest in (hem,*rows)]
        cut = rag(shape[0], offsets)
        row = shape[1]
        for i in range(8):
            a,b,c = cut[2*i-1],cut[2*i],cut[2*i+1]
            self.face(color,bone,[a,b,row[i-1]])
            self.face(color,bone,[b,row[i],row[i-1]])
            self.face(color,bone,[b,c,row[i]])
            self.face(tone(color,.55),bone,[b,a,hem_center(shape[0])])
            self.face(tone(color,.55),bone,[c,b,hem_center(shape[0])])
        self.shell(color,bone,shape[1:],caps=False)
        self.face(color,bone,shape[-1])

    def box(self,color,bone,center,size,bevel=0):
        x,y,z = center
        w,h,d = mul(size,.5)
        if bevel:
            b = min(bevel,.9*min(w,h,d))
            self.loft(color,bone,(x,y-h,z,w-b*.6,d-b*.6,.84,.8),
                      (x,y-h+b,z,w,d,1-b/w,1-b/d),
                      (x,y+h-b,z,w,d,1-b/w,1-b/d),
                      (x,y+h,z,w-b*.6,d-b*.6,.84,.8))
        else:
            self.shell(color,bone,[[(x+w*u,q,z+d*v) for u,v in [(1,1),(1,-1),(-1,-1),(-1,1)]]
                                   for q in (y-h,y+h)])

    def cable(self,color,bone,points,radius,sides=6,closed=False,guide=RIGHT):
        """Bent cable or finger. Parallel transport avoids twists across vertical sections."""
        rows = []
        radii = radius if isinstance(radius,(tuple,list)) else [radius]*len(points)
        assert len(radii)==len(points)
        for i,(point,r) in enumerate(zip(points,radii)):
            a = points[i-1] if i or closed else point
            b = points[(i+1)%len(points)] if i<len(points)-1 or closed else point
            tangent = unit(sub(b,a))
            if abs(dot(tangent,guide))>.98:
                guide = min((FRONT,RIGHT,UP),key=lambda v:abs(dot(tangent,v)))
            v = unit(cross(tangent,guide))
            guide = cross(v,tangent)
            rows.append(ellipse(point,guide,v,r,r,sides))
        self.shell(color,bone,rows,closed=closed)

    def pin(self,color,bone,base,end,r,top=None,sides=8):
        self.cable(color,bone,[base,end],[r, r if top is None else top],sides)

    def spike(self,color,bone,base,tip):
        normal = cross(sub(base[1],base[0]),sub(base[2],base[0]))
        if dot(normal,sub(tip,base[0])) < 0:
            base = base[::-1]
        for i in range(len(base)):
            self.face(color,bone,[base[i-1],base[i],tip])
        self.face(color,bone,base[::-1])

    def write(self,path):
        writer = GLB(self.name,self.joints)
        buckets = {}
        for color,bone,tri,n in self.tris:
            key = color[1:] if color.startswith('+') else ''
            bucket = buckets.setdefault(key,[])
            rgb = linear(key or color)
            for p in tri:
                weight = bone(p) if callable(bone) else bone
                if isinstance(weight,int):
                    weight = (weight,0,0)
                u,v,t = weight
                if t>=1:
                    u,v,t = v,0,0
                elif t<=0 or u==v:
                    v,t = 0,0
                bucket.append((mul(p,.001),tuple(round(q,7) for q in n),rgb,(u,v,0,0),(1-t,t,0,0)))
        for key,records in buckets.items():
            writer.primitive(key,records)
        writer.save(path)


def hem_center(row):
    return mix(row[0],row[4],.5)


class GLB:
    """Single skinned mesh, indexed triangles, linear vertex colours, no texture files."""
    def __init__(self,name,joints):
        self.buf = bytearray()
        self.g = dict(asset={'version':'2.0','generator':'Last Shift / Horde'},
                      scene=0,scenes=[dict(nodes=[0,len(joints)])],nodes=[],
                      accessors=[],bufferViews=[],materials=[],meshes=[dict(name=name,primitives=[])])
        matrices = []
        for i,(label,parent,pos) in enumerate(joints):
            local = pos if parent<0 else sub(pos,joints[parent][2])
            node = dict(name=label,translation=mul(local,.001))
            children = [j for j,(_,p,_) in enumerate(joints) if p==i]
            if children:
                node['children'] = children
            self.g['nodes'].append(node)
            matrices.append([1,0,0,0,0,1,0,0,0,0,1,0,*mul(pos,-.001),1])
        self.g['nodes'].append(dict(name=name,skin=0,mesh=0))
        self.g['skins'] = [dict(joints=list(range(len(joints))),skeleton=0,
                                inverseBindMatrices=self.stream(matrices,'f','MAT4'))]

    def stream(self,values,fmt,kind,target=None,bounds=False):
        self.buf.extend(bytes(-len(self.buf)%4))
        start = len(self.buf)
        pack = struct.Struct('<'+str(len(values[0]))+fmt).pack
        for row in values:
            self.buf.extend(pack(*row))
        view = dict(buffer=0,byteOffset=start,byteLength=len(self.buf)-start)
        if target:
            view['target'] = target
        self.g['bufferViews'].append(view)
        i = len(self.g['accessors'])
        a = dict(bufferView=i,type=kind,componentType={'f':5126,'B':5121,'H':5123}[fmt],count=len(values))
        if bounds:
            a.update(min=list(map(min,zip(*values))),max=list(map(max,zip(*values))))
        self.g['accessors'].append(a)
        return i

    def primitive(self,glow,records):
        unique = {}
        indices = [(unique.setdefault(r,len(unique)),) for r in records]
        p,n,c,j,w = zip(*unique)
        attrs = dict(POSITION=self.stream(p,'f','VEC3',34962,True),NORMAL=self.stream(n,'f','VEC3',34962),
                     COLOR_0=self.stream(c,'f','VEC3',34962),JOINTS_0=self.stream(j,'B','VEC4',34962),
                     WEIGHTS_0=self.stream(w,'f','VEC4',34962))
        mat = dict(name='Light '+glow if glow else 'Paint',doubleSided=True,
                   pbrMetallicRoughness=dict(metallicFactor=0,roughnessFactor=.86))
        if glow:
            mat['emissiveFactor'] = mul(linear(glow),.82)
        self.g['meshes'][0]['primitives'].append(dict(attributes=attrs,material=len(self.g['materials']),
                                                     indices=self.stream(indices,'H','SCALAR',34963)))
        self.g['materials'].append(mat)

    def save(self,path):
        self.buf.extend(bytes(-len(self.buf)%4))
        self.g['buffers'] = [dict(byteLength=len(self.buf))]
        raw = json.dumps(self.g,separators=(',',':')).encode()
        raw += b' '*(-len(raw)%4)
        path.write_bytes(struct.pack('<4sIII4s',b'glTF',2,28+len(raw)+len(self.buf),len(raw),b'JSON')
                         +raw+struct.pack('<I4s',len(self.buf),b'BIN\0')+self.buf)
