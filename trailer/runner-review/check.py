import json, struct
from pathlib import Path

data = Path("runner.glb").read_bytes()
magic, version, length, size, kind = struct.unpack_from("<4sIII4s", data)
assert (magic, version, length, kind) == (b"glTF", 2, len(data), b"JSON")
g = json.loads(data[20:20+size])
buf = data[28+size:]
assert len(buf) == g["buffers"][0]["byteLength"]
names = ["Hips", "Spine", "Head"]
for group in (["Arm","Fore","Hand"], ["Leg","Shin","Foot"]):
    names.extend(b+s for s in "LR" for b in group)
assert [g["nodes"][i]["name"] for i in g["skins"][0]["joints"]] == names
def read(i):
    a = g["accessors"][i]
    v = g["bufferViews"][a["bufferView"]]
    fmt = "<"+{"VEC3":"3","VEC4":"4","MAT4":"16"}[a["type"]]+{5121:"B",5126:"f"}[a["componentType"]]
    result = list(struct.iter_unpack(fmt,buf[v["byteOffset"]:][:v["byteLength"]]))
    assert len(result) == a["count"]
    return result
matrices=read(g["skins"][0]["inverseBindMatrices"])
assert len(matrices) == 15
def check_bind(i,origin):
    node=g["nodes"][i]
    xyz=[a+b for a,b in zip(origin,node["translation"])]
    assert all(abs(a+b)<1e-6 for a,b in zip(xyz,matrices[i][12:15]))
    for child in node.get("children",[]): check_bind(child,xyz)
check_bind(0,(0,0,0))
a = g["meshes"][0]["primitives"][0]["attributes"]
p,n,c,j,w = (read(a[k]) for k in ("POSITION","NORMAL","COLOR_0","JOINTS_0","WEIGHTS_0"))
assert len(p)==len(n)==len(c)==len(j)==len(w) and len(p)%3==0
assert len(p)//3 == 2956
assert not any(all(.6551 < p[i+t][1] < .7149 and abs(p[i+t][2])>.08 for t in range(3))
               for i in range(0,len(p),3)), 'isolated print beneath number'
assert all(n[i]==n[i+1]==n[i+2] for i in range(0,len(n),3))
assert all(abs(sum(t)-1)<1e-5 and min(t)>=0 for t in w)
assert all(abs(sum(x*x for x in t)-1)<1e-5 for t in n)
assert {x for row in j for x in row} == set(range(15))
assert min(y for x,y,z in p)==0 and 1.25<max(y for x,y,z in p)<1.4
print(len(p)//3,"triangles, 15 joints, weights and normals OK")
