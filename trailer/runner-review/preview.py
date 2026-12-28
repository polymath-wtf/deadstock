"""Orthographic review sheet. Requires Pillow."""
import sys
sys.path.insert(0,'.deps')
from PIL import Image
from runner import bones,faces,normal,dot,sub,sin,cos,radians

w,h=3600,1700
image=Image.new('RGB',(w,h),'#f6f4ee')
pixels=image.load()
depth=[-1e6]*(w*h)
def rotate(x,y,angle):
    a=radians(angle)
    return x*cos(a)-y*sin(a),x*sin(a)+y*cos(a)

def view(cx,angle,scale,pose=None,tilt=0):
    def transform(v,b):
        x,y,z=v
        while pose and b>=0:
            _,parent,(u,t,r)=bones[b]
            y,z=rotate(y-t,z-r,pose[b])
            y,z=y+t,z+r
            b=parent
        x,z=rotate(x,z,-angle)
        y,z=rotate(y,z,tilt)
        return x,y,z
    model=[(color,[transform(v,b) for v in p]) for color,b,p in faces]
    ground=min(y for _,tri in model for x,y,z in tri)
    for y in range(1540,1620):
        for x in range(max(0,cx-470),min(w,cx+470)):
            a=max(0,1-((x-cx)/(420 if pose else 335))**2-((y-1580)/36)**2)
            if a: pixels[x,y]=tuple(int(c-65*a) for c in (246,244,238))
    for color,tri in model:
        n=normal(tri)
        light=.68+.38*max(0,dot(n,(-.48,.72,.5)))+.16*max(0,dot(n,(.8,.4,-.44)))+.09*n[1]
        rgb=tuple(min(255,int(v*light)) for v in bytes.fromhex(color))
        (a,b,c),(d,e,f),(g,i,j)=[(cx+x*scale,1580-(y-ground)*scale,z) for x,y,z in tri]
        det=(e-i)*(a-g)+(g-d)*(b-i)
        if abs(det)<.001: continue
        for y in range(max(0,int(min(b,e,i))),min(h,int(max(b,e,i))+1)):
            for x in range(max(0,int(min(a,d,g))),min(w,int(max(a,d,g))+1)):
                u=((e-i)*(x-g)+(g-d)*(y-i))/det
                v=((i-b)*(x-g)+(a-g)*(y-i))/det
                if u<0 or v<0 or u+v>1: continue
                z=c*u+f*v+j*(1-u-v)
                if z>depth[y*w+x]:
                    pixels[x,y]=rgb
                    depth[y*w+x]=z

view(385,0,1.12)
view(1080,75,1.12)
view(1760,180,1.12)
view(2700,68,1.22,[0,54,-39, 49,-45,0, -79,-101,0, -79,117,9, 40,25,2])
image.resize((w//2,h//2),Image.Resampling.LANCZOS).save('runner.png')
