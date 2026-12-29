"""Orthographic turnarounds and pose checks. All triangles are read back from GLB."""
from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent/'.deps'))
import numpy as np
from PIL import Image, ImageFilter
from check import ROOT, EXPECTED, load


def rotation(pitch=0,yaw=0,roll=0):
    a,b,c = np.deg2rad((pitch,yaw,roll))
    x,y,z = np.cos([a,b,c])
    u,v,w = np.sin([a,b,c])
    return (np.array([[z,w,0],[-w,z,0],[0,0,1]]) @ np.array([[1,0,0],[0,x,u],[0,-u,x]])
            @ np.array([[y,0,-v],[0,1,0],[v,0,y]]))


def model(name,pose=None):
    path = ROOT/(name+'.glb') if name!='runner' else ROOT.parent/'runner-review'/'runner.glb'
    g,values = load(path)
    joints = g['skins'][0]['joints']
    nodes = g['nodes']
    parents = {c:i for i,n in enumerate(nodes) for c in n.get('children',[])}
    bind = np.array(values[g['skins'][0]['inverseBindMatrices']]).reshape(-1,4,4)
    transforms = []
    for i in joints:
        node = nodes[i]
        angles = (pose or {}).get(node['name'],(0,))
        local = np.eye(4)
        local[:3,:3] = rotation(*angles)
        local[3,:3] = node['translation']
        transforms.append(local@transforms[parents[i]] if i in parents else local)
    matrices = bind@np.array(transforms)
    triangles,colors,emission = [],[],[]
    for primitive in g['meshes'][0]['primitives']:
        a = primitive['attributes']
        p,c,j,w = [np.array(values[a[q]]) for q in ['POSITION','COLOR_0','JOINTS_0','WEIGHTS_0']]
        m = (matrices[j]*w[:,:,None,None]).sum(axis=1)
        pos = (p[:,None,:]@m[:,:3,:3])[:,0,:]+m[:,3,:3]
        idx = np.array(values[primitive['indices']]).reshape(-1,3) if 'indices' in primitive else np.arange(len(p)).reshape(-1,3)
        triangles.append(pos[idx]*1000)
        colors.append(c[idx[:,0]])
        light = g['materials'][primitive.get('material',0)].get('emissiveFactor',[0,0,0])
        emission.append(np.tile(light,(len(idx),1)))
    return np.concatenate(triangles),np.concatenate(colors),np.concatenate(emission)


def raster(points,width,height):
    depth = np.full((height,width),-1e6,np.float32)
    ids = np.full((height,width),-1,np.int32)
    lower = np.maximum(points[:,:,:2].min(axis=1).astype(int),0)
    upper = np.minimum(points[:,:,:2].max(axis=1).astype(int)+1,[width,height])
    for index in np.where((lower<upper).all(axis=1))[0]:
        (a,b,c),(d,e,f),(g,h,i) = points[index]
        factor = (e-h)*(a-g)+(g-d)*(b-h)
        if abs(factor)<.0001:
            continue
        l,t = lower[index]
        r,s = upper[index]
        x = np.arange(l,r)-g
        y = np.arange(t,s)[:,None]-h
        u = ((e-h)*x+(g-d)*y)/factor
        v = ((b-h)*-x+(a-g)*y)/factor
        z = i+u*(c-i)+v*(f-i)
        window = depth[t:s,l:r]
        hit = (u>=-1e-7)&(v>=-1e-7)&(u+v<=1.0000001)&(z>window)
        window[hit] = z[hit]
        ids[t:s,l:r][hit] = index
    return depth,ids


def soft_shadow(tris,xyz,normals,light):
    # Fit the light camera independently of the review camera's crop.
    size = 1152
    space = tris@light
    low,high = space.min(axis=(0,1)),space.max(axis=(0,1))
    scale = (size-16)/max(high-low)
    center = (low+high)*.5
    coords = (space-center)*scale + [size/2,size/2,0]
    depth,_ = raster(coords,size,size)
    local = (xyz-center@light.T+normals*2.5)@light*scale
    x,y = np.rint(local[:,:2]+size/2).astype(np.int32).T
    strength = np.zeros(len(local),np.float32)
    for dx,dy in [(0,0),(-1,-1),(1,-1),(-1,1),(1,1),(-2,0),(2,0),(0,-2),(0,2)]:
        strength += (depth[y+dy,x+dx]>local[:,2]+3)
    return 1-.56*strength/9


def ground_shadow(world,width,height,pitch,sx,sy,scale):
    """Project the posed mesh onto the floor. Keep the darkest contact at the soles."""
    floor = world[:,:,1].min()
    h = world[:,:,1]-floor
    floor_points = world+h[:,:,None]*[.185,-1,-.34]
    points = (floor_points@rotation(pitch))*[scale,-scale,1]+[sx,sy,0]
    points[:,:,2] = -h
    depth,_ = raster(points,width,height)
    shadow = np.zeros((height,width),np.float32)
    for fade,blur,opacity in [(92,12,92),(1250,51,62)]:
        mask = Image.fromarray((255*np.exp(depth/fade)).astype('uint8'))
        shadow += np.array(mask.filter(ImageFilter.GaussianBlur(float(blur*scale))))*(opacity/255)
    # The detached shadow of a raised hand can reach the adjoining cell.
    y,x = np.ogrid[:height,:width]
    shadow *= np.clip(np.minimum(x,width-1-x)/(width*.09),0,1)
    shadow *= np.clip(np.minimum(y,height-1-y)/(height*.05),0,1)
    return shadow


def render(asset,width,height,yaw=0,pitch=0,scale=None,center=None,portrait=False,quality=2,paper=None):
    width,height = width*quality,height*quality
    tri,color,emission = asset
    world = tri@rotation(0,yaw)
    tri = world@rotation(pitch)
    low,high = tri.min(axis=(0,1)),tri.max(axis=(0,1))
    scale = quality*scale if scale else min(width*.9/(high[0]-low[0]),height*.865/(high[1]-low[1]))
    if center is None:
        center = ((high[0]+low[0])/2,low[1]+height*.425/scale)
    sx,sy = width/2-center[0]*scale,height/2+center[1]*scale
    points = tri*[scale,-scale,scale]+[sx,sy,0]
    depth,ids = raster(points,width,height)
    normal = np.cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0])
    normal /= np.maximum(np.linalg.norm(normal,axis=1,keepdims=True),1e-12)
    normal[normal[:,2]<0] *= -1  # doubleSided
    y,x = np.where(ids>=0)
    indices = ids[y,x]
    z = depth[y,x]
    xyz = np.column_stack([x-sx,sy-y,z])/scale
    n = normal[indices].astype(np.float32)
    # Direction toward an upper-left softbox.
    light = rotation(0,32)@rotation(43)
    lit = soft_shadow(tri,xyz,n,light)
    key = np.maximum(0,n@light[:,2])*lit
    edge = np.maximum(0,n@[.79,.48,-.39])**3
    fill = np.maximum(0,n@[.62,.04,.78])
    lum = .30+.115*n[:,1]+key*.82+fill*.16
    rgb = color[indices]*lum[:,None]+edge[:,None]*[.21,.17,.125]
    # Contact shading in the scale of the character, retaining hard face normals.
    ao = np.zeros(len(x),np.float32)
    for j in range(24):
        r = max(1,scale*(2+54*(j/24)**2))
        dx,dy = round(r*np.cos(j*2.4)),round(r*np.sin(j*2.4))
        dz = depth[np.clip(y-dy,0,height-1),np.clip(x+dx,0,width-1)]-z
        dist = np.sqrt(dx*dx+dy*dy+dz*dz)
        ao += np.clip((n[:,0]*dx+n[:,1]*dy+n[:,2]*dz)/dist-.06,0,1)*np.maximum(0,1-dist/(76*scale))
    rgb *= np.clip(1-.084*ao[:,None],.40,1)
    rgb += emission[indices]
    bg = np.ones((height,width,1),np.float32)*(paper or ([233,225,210] if portrait else [247,244,237]))
    if not portrait and pitch>2:
        bg -= ground_shadow(world,width,height,pitch,sx,sy,scale)[:,:,None]
    elif not portrait:
        yy,xx = np.ogrid[:height,:width]
        bg -= (np.exp(-((xx/width-.5)/.33)**2-((yy/height-.924)/.012)**2)*56)[:,:,None]
    bg[y,x] = 255*np.clip(1.055*np.maximum(rgb,.0)**(1/2.4)-.055,0,1)
    img = Image.fromarray(bg.astype('uint8'))
    return img.resize((width//quality,height//quality),Image.Resampling.LANCZOS)


def combine(images,path):
    canvas = Image.new('RGB',(sum(im.width for im in images),images[0].height))
    x = 0
    for img in images:
        canvas.paste(img,(x,0))
        x += img.width
    canvas.save(path)


def sheet(name,quality=2):
    asset = model(name)
    # Show the bare foot, cable clamps, tyre and striking arm on the near side.
    profile = {'walker':-78, 'electrician':76, 'heavy':-71, 'boss':78}
    angles = [0,profile[name],178]
    size = asset[0].max(axis=(0,1))[1]
    h = 940
    scale = .86*h/size
    views = []
    for angle in angles:
        rotated = asset[0]@rotation(0,angle)
        w = max(415,int(np.ptp(rotated[:,:,0])*scale)+65)
        paper = [221,218,211] if name=='electrician' else None
        views.append(render(asset,w,h,angle,scale=scale,quality=quality,paper=paper))
    portrait = {'walker':(30,7,1.40, (76,1084)),
                'electrician':(-27,5,1.19,(-7,1204)),
                'heavy':(24,6,1.02,(55,1308)),
                'boss':(-25,6,1.17,(-105,1972))}
    angle,tilt,zoom,focus = portrait[name]
    paper = [201,197,193] if name=='electrician' else None
    views.append(render(asset,590,h,angle,tilt,zoom,focus,True,quality,paper))
    combine(views,ROOT/(name+'.png'))


# Static review poses, based on the Gait and wind-up poses in Puppet/ZombieView.
# Nothing is baked into the rest pose or added to the game.
POSES = {
    'walker': dict(Spine=(15,4,-3),Head=(-10,-7,5),ArmL=(-48,0,6),ArmR=(-64,0,-7),
                   ForeL=(-17,),ForeR=(-19,),LegL=(-17,),ShinL=(8,),FootL=(7,),
                   LegR=(10,),ShinR=(6,),FootR=(-11,)),
    'electrician': dict(Spine=(10,-4,3),Head=(-8,12,-6),ArmL=(-26,-8,26),ArmR=(-42,8,-14),
                        ForeL=(-74,),ForeR=(-53,),LegL=(12,),ShinL=(9,),FootL=(-16,),
                        LegR=(-16,),ShinR=(11,),FootR=(5,)),
    'heavy': dict(Spine=(23,5,-2),Head=(-27,-9),ArmL=(6,0,18),ArmR=(-34,3,-21),
                  ForeR=(-41,),ForeL=(-33,),LegL=(-19,),ShinL=(13,),FootL=(5,),
                  LegR=(10,),ShinR=(17,),FootR=(-18,)),
    'boss': dict(Spine=(9,-5,1),Head=(-5,8),ArmL=(3,0,11),ArmR=(-24,-8,-16),
                 ForeL=(-26,),ForeR=(-43,),LegL=(10,),ShinL=(9,),FootL=(-14,),
                 LegR=(-15,),ShinR=(6,),FootR=(7,)),
}


def details(quality=2):
    """Head, neckline, and three angles on the Director's closed fist."""
    canvas = Image.new('RGB',(1600,1200))
    shots = [('boss',-37,0,1990,260,.59),('electrician',-48,0,1190,110,1.0),
             ('heavy',37,0,1445,216,.76),('walker',-40,0,1146,210,1.02),
             ('boss',0,0,1860,250,.69),('runner',-28,0,1010,40,.57),
             ('heavy',0,0,1335,235,.84),('walker',0,0,787,195,.83),
             ('boss',0,-552,830,258,.79),('boss',65,-552,830,258,.79),
             ('boss',152,-552,830,220,.79),('runner',0,0,796,90,1.16)]
    for i,(name,yaw,x,y,z,zoom) in enumerate(shots):
        center = (np.array([x,y,z])@rotation(0,yaw))[:2]
        tile = render(model(name),400,400,yaw,0,zoom,center,True,quality)
        canvas.paste(tile,(400*(i%4),400*(i//4)))
    canvas.save(ROOT/'details.png')


def lineup(quality=2):
    views = []
    scale = .39
    # The approved runner lives in its own directory. Only read its GLB here.
    sprint = dict(Spine=(48,),Head=(-39,),ArmL=(49,0,-10),ForeL=(-45,),
                  ArmR=(-79,0,12),ForeR=(-101,),LegL=(-79,),ShinL=(117,),FootL=(9,),
                  LegR=(40,),ShinR=(25,),FootR=(2,))
    for name,yaw in [('runner',52),('walker',28),('electrician',-21),('heavy',23),('boss',17)]:
        a = model(name,sprint if name=='runner' else POSES[name])
        w = int(np.ptp((a[0]@rotation(0,yaw))[:,:,0])*scale+70)
        views.append(render(a,w,1060,yaw,6,scale=scale,quality=quality,paper=[232,229,221]))
    combine(views,ROOT/'lineup.png')


def overhead(quality=2):
    canvas = Image.new('RGB',(2200,1100))
    for i,name in enumerate(POSES):
        a = model(name,POSES[name])
        for row,(yaw,tilt) in enumerate([(32,58),(-148,66)]):
            tile = render(a,550,550,yaw,tilt,quality=quality,paper=[214,211,202])
            canvas.paste(tile,(550*i,550*row))
    canvas.save(ROOT/'overhead.png')


def actions(quality=2):
    """Check the apron, moving cables, shoulder tyre and raised fist in larger poses."""
    poses = [
        ('walker',-24,dict(Spine=(20,-6,7),Head=(1,-3,-8),ArmL=(-46,0,4),ArmR=(-71,0,-4),
                           ForeL=(-17,),ForeR=(-21,),LegL=(-29,),ShinL=(4,),FootL=(19,),
                           LegR=(16,),ShinR=(4,),FootR=(-15,))),
        ('electrician',39,dict(Spine=(6,),Head=(-2,-16,3),ArmL=(-86,-14),ArmR=(-86,14),
                               ForeL=(-16,),ForeR=(-16,),LegL=(-16,0,5),ShinL=(20.8,),FootL=(-3.6,),
                               LegR=(11.2,0,-5),ShinR=(8,),FootR=(-14.4,))),
        ('heavy',8,dict(Spine=(46,-24),Head=(-24,),ArmL=(50,0,20),ArmR=(-70,50),
                        ForeR=(-110,),ForeL=(-24,),LegL=(-21,),ShinL=(17,),FootL=(4,),
                        LegR=(11,),ShinR=(14,),FootR=(-18,))),
        ('boss',16,dict(Spine=(-17,),ArmL=(-176,0,8),ArmR=(-176,0,-8),
                        ForeL=(-10,),ForeR=(-10,),LegL=(-22,0,12),ShinL=(39.6,),FootL=(-13.2,),
                        LegR=(-22,0,-12),ShinR=(39.6,),FootR=(-13.2,))),
    ]
    views = [render(model(name,pose),630,800,yaw,6,quality=quality,paper=[220,216,209])
             for name,yaw,pose in poses]
    combine(views,ROOT/'actions.png')


if __name__=='__main__':
    groups = {'lineup':lineup,'overhead':overhead,'actions':actions,'details':details}
    for target in sys.argv[1:] or [*EXPECTED,*groups]:
        if target in groups:
            groups[target]()
        else:
            sheet(target)
