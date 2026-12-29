"""Check the exported assets without importing the modelling scripts."""
import json
import math
from pathlib import Path
import struct
import sys

ROOT = Path(__file__).resolve().parent
# Measurements from CharacterArt.Body in metres, plus a height range including hats.
EXPECTED = {
    'walker': (.62, 1.06, .21, 1., .095, .23, .22, .08, 1.35, 1.51),
    'electrician': (.64, 1.08, .2, 1.02, .095, .24, .22, .08, 1.46, 1.68),
    'heavy': (.66, 1.36, .42, 1.28, .17, .36, .34, .1, 1.66, 1.81),
    'boss': (.92, 1.74, .44, 1.62, .18, .42, .4, .12, 2.26, 2.43),
}


def load(path):
    data = path.read_bytes()
    magic, version, length, size, kind = struct.unpack_from('<4sIII4s', data)
    assert (magic, version, length, kind) == (b'glTF', 2, len(data), b'JSON')
    g = json.loads(data[20:20+size])
    buf = data[28+size:]
    assert struct.unpack_from('<I4s', data, 20+size) == (len(buf), b'BIN\0')
    assert len(buf) == g['buffers'][0]['byteLength'] and not len(buf) % 4
    values = []
    for a in g['accessors']:
        v = g['bufferViews'][a['bufferView']]
        start = v['byteOffset']
        fmt = '<' + {'SCALAR':'1','VEC3':'3','VEC4':'4','MAT4':'16'}[a['type']]
        fmt += {5121:'B', 5123:'H', 5126:'f'}[a['componentType']]
        assert not start % 4 and start + v['byteLength'] <= len(buf)
        rows = list(struct.iter_unpack(fmt, buf[start:start+v['byteLength']]))
        assert len(rows) == a['count'] and all(math.isfinite(x) for row in rows for x in row)
        if a.get('normalized'):
            rows = [tuple(x/255 for x in row) for row in rows]
        values.append(rows)
    return g, values


def verify_winding(faces):
    """Weld by position for this check: a hard edge uses separate GLB vertices."""
    edges = {}
    links = [[] for _ in faces]
    open_faces = set()
    for i,tri in enumerate(faces):
        for p,q in zip(tri,tri[1:]+tri[:1]):
            edges.setdefault((min(p,q),max(p,q)),[]).append((i,p<q))
    for edge,refs in edges.items():
        if len(refs)!=2:
            # Printed details can be single surfaces. Separate overlapping
            # garment panels may also share a seam with more than two faces.
            open_faces.update(i for i,_ in refs)
            continue
        (a,u),(b,v) = refs
        assert u!=v, ('inconsistent winding',edge)
        links[a].append(b)
        links[b].append(a)
    unseen = set(range(len(faces)))
    while unseen:
        component = [unseen.pop()]
        for i in component:
            for j in links[i]:
                if j in unseen:
                    unseen.remove(j)
                    component.append(j)
        if open_faces.isdisjoint(component):
            # Six times signed volume. An inverted solid can still have
            # perfectly consistent normals on every individual triangle.
            volume = 0
            for i in component:
                (x,y,z),(a,b,c),(u,v,w) = faces[i]
                volume += x*(b*w-c*v)+y*(c*u-a*w)+z*(a*v-b*u)
            assert volume>0, ('inverted shell',faces[component[0]])


def verify(name):
    hip, neck, shoulder, y, leg, upper, lower, ankle, lo, hi = EXPECTED[name]
    g, values = load(ROOT / (name+'.glb'))
    assert len(g['skins']) == len(g['meshes']) == 1
    skin = g['skins'][0]
    assert skin['joints'] == list(range(15))
    positions = {'Hips':(0,hip,0), 'Spine':(0,hip+.08,0), 'Head':(0,neck,0)}
    for side, k in [('L',1),('R',-1)]:
        positions['Arm'+side] = (k*shoulder, y, 0)
        positions['Fore'+side] = (k*(shoulder+.03), y-upper, 0)
        positions['Hand'+side] = (k*(shoulder+.04), y-upper-lower, 0)
        positions['Leg'+side] = (k*leg, hip, 0)
        positions['Shin'+side] = (k*leg, (hip+ankle)/2, 0)
        positions['Foot'+side] = (k*leg, ankle, 0)
    names = ['Hips','Spine','Head','ArmL','ForeL','HandL','ArmR','ForeR','HandR',
             'LegL','ShinL','FootL','LegR','ShinR','FootR']
    matrices = values[skin['inverseBindMatrices']]
    assert len(matrices) == 15
    for i, parent in enumerate([-1,0,1,1,3,4,1,6,7,0,9,10,0,12,13]):
        node = g['nodes'][i]
        assert node['name'] == names[i]
        assert i in (g['scenes'][0]['nodes'] if parent < 0 else g['nodes'][parent]['children'])
        base = (0,0,0) if parent < 0 else positions[names[parent]]
        pos = positions[names[i]]
        assert math.dist(pos, [v+t for v,t in zip(base,node['translation'])]) < 1e-6
        assert math.dist(matrices[i], [1,0,0,0,0,1,0,0,0,0,1,0,*[-t for t in pos],1]) < 1e-6
    triangles = 0
    usage = [0]*15
    ground = [math.inf]*15
    bounds = []
    seen = set()
    faces = []
    wrist_pairs = set()
    assert g['nodes'][15]['mesh']==0 and g['nodes'][15]['skin']==0
    assert len(g['scenes'][0]['nodes']) == 2 and 15 in g['scenes'][0]['nodes']
    assert all('uri' not in buf for buf in g['buffers']) and not g.get('images')
    for prim in g['meshes'][0]['primitives']:
        a = prim['attributes']
        p, n, c, j, w = [values[a[k]] for k in ('POSITION','NORMAL','COLOR_0','JOINTS_0','WEIGHTS_0')]
        assert len(p) == len(n) == len(c) == len(j) == len(w)
        for key,fn in [('min',min),('max',max)]:
            assert math.dist(g['accessors'][a['POSITION']][key], list(map(fn,zip(*p)))) < 1e-6
        idx = [r[0] for r in values[prim['indices']]]
        assert len(idx)%3 == 0 and set(idx) == set(range(len(p)))
        triangles += len(idx)//3
        for i in range(0,len(idx),3):
            first,b,d = idx[i:i+3]
            coords = tuple(sorted((p[first],p[b],p[d])))
            assert coords not in seen, ('coincident triangles',coords)
            seen.add(coords)
            faces.append((p[first],p[b],p[d]))
            assert n[first] == n[b] == n[d], 'unintended smooth shading'
            x,y,z = [v-u for u,v in zip(p[first],p[b])]
            h,k,l = [v-u for u,v in zip(p[first],p[d])]
            cross = (y*l-z*k, z*h-x*l, x*k-y*h)
            area = math.hypot(*cross)
            assert area > 1e-9 and sum(x*y for x,y in zip(cross,n[first])) > .999*area
        assert all(abs(math.hypot(*v)-1) < 1e-5 for v in n)
        assert all(0 <= v <= 1 for rgb in c for v in rgb)
        bounds.extend(t[1] for t in p)
        for point,js,ws in zip(p,j,w):
            assert abs(sum(ws)-1) < 1e-6 and min(ws)>=0 and max(js)<15
            if 0 < ws[0] < 1:
                wrist_pairs.add(tuple(sorted(j for j,t in zip(js,ws) if t)))
            for joint,weight in zip(js,ws):
                if weight:
                    usage[joint] += 1
                    ground[joint] = min(ground[joint], point[1])
    assert min(usage)>0
    assert min(bounds) == ground[11] == ground[14] == 0
    assert lo < max(bounds) < hi, (name,max(bounds))
    verify_winding(faces)
    assert {(4,5),(7,8)} <= wrist_pairs, 'missing wrist blend'
    print(f'{name}: {triangles} tris, {max(bounds):.3f} m; 15 joints, bind, winding, normals, wrists, weights and soles OK')


if __name__ == '__main__':
    targets = sys.argv[1:] or list(EXPECTED)
    missing = [s for s in targets if not (ROOT / (s+'.glb')).is_file()]
    assert not missing, 'Missing GLB: ' + ', '.join(missing)
    for target in targets:
        verify(target)
