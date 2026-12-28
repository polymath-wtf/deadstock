"""Runner study. Millimetres, +Z forward, CharacterArt.Body bind positions."""
from math import sin, cos, radians, sqrt, pi
import json, struct
from pathlib import Path

bones = [('Hips',-1,(0,600,0)),('Spine',0,(0,680,0)),('Head',1,(0,940,0))]
for k,s in [(-1,'L'),(1,'R')]:
    i=len(bones)
    bones.extend([('Arm'+s,1,(165*k,900,0)),('Fore'+s,i,(195*k,660,0)),('Hand'+s,i+1,(205*k,410,0))])
for k,s in [(-1,'L'),(1,'R')]:
    i=len(bones)
    bones.extend([('Leg'+s,0,(80*k,600,0)),('Shin'+s,i,(80*k,335,0)),('Foot'+s,i+1,(80*k,70,0))])

skin,shade,ink,navy,orange,red,gold,white = 'adb991','85926e','292632','30314c','f47720','d62029','ffc51b','fff2da'
faces=[]
def sub(a,b): return tuple(x-y for x,y in zip(a,b))
def dot(a,b): return sum(x*y for x,y in zip(a,b))
def normal(p):
    x,y,z=sub(p[1],p[0])
    a,b,c=sub(p[2],p[0])
    v=y*c-z*b,z*a-x*c,x*b-y*a
    l=sqrt(dot(v,v))
    return tuple(t/l for t in v)

def face(color,bone,points):
    for i in range(1,len(points)-1):
        faces.append((color,bone,[points[0],points[i],points[i+1]]))

# Cross sections ordered from the front right around the back.
def ring(x,y,z,w,d,f=.56):
    return [(x+a*w,y,z+b*d) for a,b in [(f,1),(1,.48),(1,-.48),(f,-1),(-f,-1),(-1,-.48),(-1,.48),(-f,1)]]

def shell(c,b,rows):
    face(c,b,rows[0][::-1])
    for low,high in zip(rows,rows[1:]):
        for i in range(len(low)):
            face(c,b,[low[i-1],low[i],high[i],high[i-1]])
    face(c,b,rows[-1])

def loft(c,b,*rows):
    shell(c,b,[ring(*r) for r in rows])

def patch(c,b,z,points):
    # Convex facets, with winding corrected for the front/back of the vest.
    p=[(x,y,z) for x,y in points]
    if abs(z) in (101,102):
        p=[(x,y,(1 if z>0 else -1)*(85+(y-715)*.095+abs(z)-99)) for x,y in points]
    if normal(p)[2]*z<0: p.reverse()
    face(c,b,p)

def spike(c,x,y,z,w,d,tip):
    base=ring(x,y,z,w,d,.35)
    for i in range(8): face(c,2,[base[i-1],base[i],tip])
    face(c,2,base[::-1])

# Shorts, neckline and running vest.
loft(navy,0,(0,526,0,117,80),(0,590,0,129,95),(0,664,0,104,79))
loft(skin,1,(0,822,0,118,75),(0,905,0,158,72),(0,938,0,77,58),(0,961,4,49,45))
loft(shade,2,(0,922,0,53,48),(0,1005,15,48,50),(0,1040,27,58,51))
hem=ring(0,666,0,139,99,.72)
rag=[]
for i,(x,y,z) in enumerate(hem):
    a,_,d=hem[i-1]
    rag.extend([(a*.42+x*.58, [665,652,644,639,673,656,637,650][i],d*.42+z*.58),
                (x,[628,669,663,650,628,668,662,641][i],z)])
def split(row):
    return [p for i,q in enumerate(row) for p in [tuple((a+b)/2 for a,b in zip(row[i-1],q)),q]]
shell(orange,1,[rag,split(ring(0,715,0,106,85,.77)),split(ring(0,810,0,131,94,.68)),split(ring(0,857,0,133,98.5,.65))])
loft(orange,1,(0,846,0,122,96),(0,874,0,114,86),(0,892,0,108,69))
for k in [-1,1]:
    loft(orange,1,(89*k,840,0,41,96),(96*k,893,0,27,81),(105*k,930,0,25,54),(95*k,941,0,20,28))
for side in [-1,1]:
    patch(white,1,side*101,[(-76,715),(76,715),(76,855),(-76,855)])
    def digit(*pts): patch('292728',1,side*102,[(side*x,y) for x,y in pts])
    digit((-43,731),(-24,731),(-24,831),(-43,831))
    digit((-56,805),(-41,805),(-41,831),(-56,817))
    digit((-52,730),(-14,730),(-14,746),(-52,746))
    for y in [730,773,815]:
        digit((-2,y+6),(5,y),(43,y),(54,y+10),(46,y+17),(4,y+17))
    for y in [738,781]:
        digit((35,y),(54,y+2),(54,y+42),(35,y+44))
    # Follow the actual triangulated hem instead of floating above it.
    edge=rag[0 if side==1 else 8]
    top=split(ring(0,715,0,106,85,.77))
    u,v=top[0 if side==1 else 8],top[1 if side==1 else 9]
    def tear(a,b,offset):
        x,y,z=[p*a+q*b+r*(1-a-b) for p,q,r in zip(edge,u,v)]
        return x,y,z+side*offset
    face('863715',1,[tear(.51,.02,1),tear(.23,.55,1),tear(.19,.32,1)])
    face(shade,1,[tear(.44,.12,1.5),tear(.26,.46,1.5),tear(.23,.31,1.5)])

for k in [-1,1]:
    a=3 if k<0 else 6
    t=a+6
    def limb(c,b,*rows): loft(c,b,*[(x*k,y,z,w,d) for x,y,z,w,d in rows])
    limb(skin,a,(195,634,0,21,23),(195,660,0,32,34),(184,755,4,37,43),(171,826,0,39,45),
         (169,857,0,53,58),(164,896,0,57,62),(153,925,0,37,46),(144,933,0,16,22))
    limb(skin,a+1,(205,397,0,21,22),(205,426,0,24,25),(211,578,0,44,47),(200,630,3,43,43),(195,678,0,25,28))
    limb(skin,a+2,(209,310,9,25,25),(216,345,1,39,43),(211,405,0,27,33),(205,426,0,20,22))
    limb(shade,a+2,(200,305,24,19,18),(195,329,35,21,22),(199,347,35,18,16))
    limb(skin,a+2,(174,338,42,12,15),(177,375,33,17,19),(196,397,17,17,21))
    limb(navy,t,(86,502,0,78,89),(75,595,0,69,92),(75,623,0,55,74))
    limb('23243b',t,(86,493,0,76,87),(86,504,0,79,90))
    limb(skin,t,(80,309,0,31,32),(80,347,8,41,46),(90,439,1,57,64),(83,535,0,66,74))
    limb(skin,t+1,(80,173,0,36,37),(89,249,-11,56,58),(80,320,0,37,40),(80,361,7,33,35))
    limb(white,t+1,(80,55,0,30,32),(80,133,0,32,34),(81,191,0,40,41))
    for y,r in [(119,34),(156,38)]:
        limb('c73a31',t+1,(80,y,0,r,r+1),(80,y+16,0,r+1,r+2))
    foot=t+2
    limb(ink,foot,(80,0,46,60,116),(80,9,46,64,120))
    limb(white,foot,(80,9,46,64,120),(80,31,46,66,120),(80,40,44,63,114))
    limb('f7ea04',foot,(80,30,46,63,118),(80,56,45,62,114),(80,70,24,57,92),(80,100,1,46,59))
    limb(ink,foot,(80,98,0,41,53),(80,105,0,39,48))
    for i in range(3):
        limb('464358',foot,(80,69+i*9,114-i*17,29,7),(80,75+i*9,106-i*17,27,7))
    for h in [-1,1]:
        limb('565368',foot,(80+61*h,32,51,5,34),(80+58*h,58,23,5,24),(80+54*h,68,13,4,16))

# Angular cheeks and chin. Eye sockets and irises lie on the broad front plane.
loft(skin,2,(0,986,74,30,50),(0,1018,54,58,72,.7),(0,1072,40,74,88,.8),
     (0,1137,37,79,91,.8),(0,1179,30,70,79))
loft('dda015',2,(0,1025,-19,47,39),(0,1096,-9,79,68),(0,1161,8,87,89))
for k in [-1,1]:
    loft(skin,2,(75*k,1046,38,10,17),(84*k,1070,40,17,22),(89*k,1099,39,12,16))
    def eye(c,z,*xy): patch(c,2,z,[(k*x,y) for x,y in xy])
    eye('4a4838',129,(11,1099),(61,1115),(52,1080),(21,1078))
    eye(white,130,(15,1096),(55,1107),(49,1083),(23,1081))
    eye('ffa608',131,(22,1099),(45,1106),(43,1086),(34,1080),(24,1086))
    eye(ink,132,(30,1100),(37,1102),(37,1087),(30,1087))
    eye('272521',134,(8,1095),(11,1108),(63,1127),(60,1110))
    eye('687557',129,(14,1075),(50,1077),(57,1083),(46,1073))
for p in [[(-10,1092,129),(-10,1046,129),(0,1045,149)],[(10,1046,129),(10,1092,129),(0,1045,149)],
          [(-10,1092,129),(0,1045,149),(10,1092,129)]]:
    face(skin,2,p)
face('596246',2,[(-10,1046,129),(10,1046,129),(0,1045,149)])
patch('495037',2,128,[(-26,1018),(0,1027),(26,1018),(0,1023)])
loft(red,2,(0,1128,26,89,108,.72),(0,1169,22,96,112,.64))
loft('b81821',2,(-62,1132,-80,18,19),(-60,1151,-83,23,24),(-60,1167,-80,12,15))
for end,y,z in [(-191,1060,-211),(-136,1009,-178)]:
    loft(red,2,(end,y,z,19,26),((end-60)/2,(y+1150)/2+18,(z-80)/2,24,24),(-60,1150,-80,11,14))
loft(gold,2,(0,1164,22,94,111,.64),(0,1212,6,91,90),(0,1241,0,59,51))
for args in [(-52,1177,22,47,65,(-86,1268,-35)),(53,1170,0,46,67,(118,1251,-67)),
             (-21,1188,-34,65,52,(-64,1260,-156)),(23,1203,-18,59,58,(2,1318,-116)),
             (-31,1172,77,52,48,(-67,1276,54)),(24,1170,66,57,65,(77,1317,17))]:
    spike(gold,*args)

def export():
    buf=bytearray()
    g=dict(asset={'version':'2.0'},scene=0,scenes=[dict(nodes=[0,15])],nodes=[],accessors=[],bufferViews=[])
    def stream(values,fmt,kind):
        offset=len(buf)
        for row in values: buf.extend(struct.pack('<'+fmt*len(row),*row))
        g['bufferViews'].append(dict(buffer=0,byteOffset=offset,byteLength=len(buf)-offset))
        i=len(g['accessors'])
        g['accessors'].append(dict(bufferView=i,type=kind,componentType=5126 if fmt=='f' else 5121,count=len(values)))
        return i
    matrices=[]
    for i,(name,parent,pos) in enumerate(bones):
        v=pos if parent<0 else sub(pos,bones[parent][2])
        node=dict(name=name,translation=[x/1000 for x in v])
        children=[j for j,(_,p,_) in enumerate(bones) if p==i]
        if children: node['children']=children
        g['nodes'].append(node)
        matrices.append([1,0,0,0,0,1,0,0,0,0,1,0,*[-x/1000 for x in pos],1])
    g['nodes'].append(dict(name='Runner 13',skin=0,mesh=0))
    g['skins']=[dict(joints=list(range(15)),skeleton=0,inverseBindMatrices=stream(matrices,'f','MAT4'))]
    pts=[[x/1000 for x in p] for _,_,tri in faces for p in tri]
    idx=stream(pts,'f','VEC3')
    g['accessors'][idx].update(min=list(map(min,zip(*pts))),max=list(map(max,zip(*pts))))
    attr=dict(POSITION=idx,NORMAL=stream([normal(p) for _,_,p in faces for _ in p],'f','VEC3'),
              COLOR_0=stream([[(v/255)**2.2 for v in bytes.fromhex(c)] for c,_,p in faces for _ in p],'f','VEC3'),
              JOINTS_0=stream([(b,0,0,0) for _,b,p in faces for _ in p],'B','VEC4'),
              WEIGHTS_0=stream([(1,0,0,0)]*len(pts),'f','VEC4'))
    g['materials']=[dict(doubleSided=True,pbrMetallicRoughness=dict(metallicFactor=0,roughnessFactor=.88))]
    g['meshes']=[dict(primitives=[dict(attributes=attr,material=0)])]
    g['buffers']=[dict(byteLength=len(buf))]
    raw=json.dumps(g).encode()
    raw+=b' '*(-len(raw)%4)
    Path('runner.glb').write_bytes(struct.pack('<4sIII4s',b'glTF',2,28+len(raw)+len(buf),len(raw),b'JSON')+raw+struct.pack('<I4s',len(buf),b'BIN\0')+buf)

if __name__=='__main__': export()
