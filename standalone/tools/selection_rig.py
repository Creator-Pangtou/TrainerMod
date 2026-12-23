"""Build a Spine 4.2 rig using the original selection illustration as a shared atlas."""
import json, math, random
from pathlib import Path
from math import sin, cos, tau
out = Path(__file__).resolve().parents[1]/"game/TrainerMod/images/char_select/trainer"
W,H=1672,941
bones=[dict(name="root")]
anchors={"root":(0,0,0)}
skin, tracks, fades, slots = {}, {}, {}, []
def bone(name,x,y,parent="root",angle=None,move=None):
    _,px,py=anchors[parent]
    anchors[name]=(len(bones),x,y)
    bones.append(dict(name=name,parent=parent,x=x-px,y=py-y))
    frames={}
    if angle:
        frames["rotate"]=[dict(time=i/16,value=round(angle(tau*i/128),4)) for i in range(129)]
    if move:
        frames["translate"]=[dict(time=i/16,x=round(move(tau*i/128)[0],4),y=round(-move(tau*i/128)[1],4)) for i in range(129)]
    tracks[name]=frames
    return name

def mesh(name,pts,tri,weights,uv=None,hull=None,add=False):
    vertices=[]
    uvs=[]
    for x,y in pts:
        ws=[(b,w) for b,w in weights(x,y) if w>.0001]
        vertices.append(len(ws))
        total=sum(w for b,w in ws)
        for b,w in ws:
            idx,bx,by=anchors[b]
            vertices.extend([idx,round(x-bx,4),round(by-y,4),round(w/total,6)])
        u,v=uv(x,y) if uv else (x,y)
        uvs.extend([round(u/W,8),round(v/H,8)])
    skin[name]={name:dict(type="mesh",path="painting",width=W,height=H,hull=hull or len(pts),vertices=vertices,uvs=uvs,triangles=tri)}
    slots.append(dict(name=name,bone="root",attachment=name,blend="additive" if add else "normal"))

def smooth(z):
    z=max(0,min(1,z))
    return z*z*(3-2*z)

# Outer rings never move. The face, jaw and armour inside each ring follow rigid pivots.
def joint(name,cx,cy,rx,ry,pivot,angle=None,move=None,slant=0,core=.54):
    bone(name,*pivot,angle=angle,move=move)
    n=32
    pts=[]; tri=[]; table={}
    for j,r in enumerate([1,.87,.74,core]):
        for i in range(n):
            dx=rx*r*cos(tau*i/n)
            p=(cx+dx,cy+ry*r*sin(tau*i/n)+slant*dx)
            pts.append(p)
            w=smooth((1-r)/(1-core))
            table[p]=[("root",1-w),(name,w)]
            a=j*n+i;b=j*n+(i+1)%n
            if j<3:tri.extend([a,b,a+n,b,b+n,a+n])
            else:tri.extend([a,b,4*n])
    pts.append((cx,cy));table[pts[-1]]=[(name,1)]
    mesh(name,pts,tri,lambda x,y:table[x,y],hull=n)

def gust(t):
    return .56*sin(3*t)+.24*sin(5*t+.65)+.2*sin(7*t-.4)

# The shoulder moves under a stable mask. The extended hand stays on its sight line.
joint("mantle",1210,365,136,133,(1164,480),
      angle=lambda t:.12*sin(2*t),move=lambda t:(.24*cos(2*t),-1.75*sin(2*t)),slant=-.45)
joint("bracer",654,644,288,98,(850,573),angle=lambda t:.55*sin(2*t-.65),slant=-.36)
joint("wolf_ear",848,719,95,49,(805,747),angle=lambda t:4.8*math.exp(-32*(1-cos(t-1.8)))-2.2*math.exp(-54*(1-cos(t-2.18))),slant=-.13)
joint("wolf_chest",1080,785,184,137,(1150,873),move=lambda t:(0,-2.6*sin(3*t-.7)))
joint("bear_jaw",699,447,71,64,(736,425),angle=lambda t:2.3*sin(2*t+1.25)+.65*sin(4*t))
joint("wing",1013,86,424,99,(752,131),angle=lambda t:.78*sin(2*t+.6)+.21*sin(4*t),slant=-.19,core=.48)
joint("whip",1430,106,228,76,(1335,183),angle=lambda t:.97*gust(t-.15))
joint("whistle",1112,608,56,47,(1119,580),angle=lambda t:4.4*sin(4*t-.45)+1.6*sin(2*t),core=.55)

# Articulated ribbon chains. Outer vertices lock to the painting, so the
# forked tips, including their negative space, stay intact at maximum swing.
def ribbon(name,org,end,width,angles,phase):
    x0,y0=org
    dx,dy=end[0]-x0,end[1]-y0
    length=math.hypot(dx,dy)
    ux,uy=dx/length,dy/length
    joints=[]
    for i,amp in enumerate(angles):
        f=i/len(angles)
        joints.append(bone(name+str(i),x0+dx*f,y0+dy*f,joints[-1] if i else "root",
            angle=lambda t,i=i,amp=amp:amp*gust(t+phase-i*.132)))
    pts=[];tri=[];table={}
    nx,ny=32,18
    for j in range(ny+1):
        for i in range(nx+1):
            u=(i/nx*1.46-.16)
            v=(2*j/ny-1)
            p=(x0+dx*u-uy*v*width,y0+dy*u+ux*v*width)
            pts.append(p)
            w=smooth((1-abs(v))/.5)*smooth((u+.16)/.24)*smooth((1.3-u)/.26)
            f=max(0,min(len(angles)-1,u*len(angles)-.5))
            k=int(f)
            table[p]=[("root",1-w),(joints[k],w*(1-f+k)),(joints[min(k+1,len(angles)-1)],w*(f-k))]
            if i<nx and j<ny:
                a=j*(nx+1)+i;b=a+nx+1
                tri.extend([a,a+1,b,b,a+1,b+1])
    # Spine expects the hull first.
    hull=[i for i in range(nx+1)]+[j*(nx+1)+nx for j in range(1,ny+1)]
    hull+=[ny*(nx+1)+i for i in range(nx-1,-1,-1)]+[j*(nx+1) for j in range(ny-1,0,-1)]
    order=hull+[j*(nx+1)+i for j in range(1,ny) for i in range(1,nx)]
    mapping={v:k for k,v in enumerate(order)}
    mesh(name,[pts[i] for i in order],[mapping[i] for i in tri],lambda x,y:table[x,y],hull=len(hull))

ribbon("collar",(932,262),(1121,166),66,[.8,.95,1.2,1.5,1.8],.3)
ribbon("whip_tassel",(1635,196),(1541,273),59,[2.4,3.4,4.0,4.4],1.2)
ribbon("belt_ribbon",(1342,538),(1478,469),70,[2.15,2.7,3.2,4.0],-.95)

# Draw above the collar and shoulder. Every point of the helmet, including
# the long crest tips, has one rigid transform. Only the outside seam blends.
def helmet():
    bone("helmet",1024,422,move=lambda t:(0,-.48*sin(2*t-.24)))
    edge=[(903,545),(899,478),(934,344),(977,277),(1034,229),(1139,242),
          (1187,330),(1142,381),(1112,484),(1091,547),(993,526)]
    rim=[(880,566),(873,471),(904,333),(958,261),(1033,220),(1155,225),
         (1217,333),(1167,398),(1136,493),(1101,573),(995,554)]
    pts=rim+edge+[(1024,422)]
    tri=[]
    n=len(edge)
    for a in range(n):
        b=(a+1)%n
        tri.extend([a,b,a+n,b,b+n,a+n,a+n,b+n,2*n])
    mesh("helmet",pts,tri,lambda x,y:[("root" if (x,y) in rim else "helmet",1)],hull=n)

helmet()

# Small isolated warm flecks, with separate alpha keys and no global colour pulse.
rng=random.Random(71)
for i in range(27):
    x=rng.uniform(368,1620);y=rng.uniform(150,935)
    name="ash"+str(i)
    speed=rng.uniform(195,480)
    k=rng.choice([2,3,4])
    phase=rng.random()
    bone(name,x,y,move=lambda t: (speed*((t/tau*k+phase)%1-.5),-speed*.62*((t/tau*k+phase)%1-.5)))
    length=rng.uniform(2.6,7.5)
    pts=[(x-length,y+length*.62),(x-.68,y-1.17),(x+length,y-length*.62),(x+.68,y+1.17)]
    mesh(name,pts,[0,1,2,2,3,0],lambda x,y:[(name,1)],lambda x,y:(1002+x%2,474+y%2),add=True)
    fades[name]={"rgba":[dict(time=j/16,color="ffb155%02x"%int(196*smooth((.39-abs((j/128*k+phase)%1-.5))/.27))) for j in range(129)]}

data=dict(skeleton=dict(spine="4.2.80",width=W,height=H,x=0,y=-H,images="./",fps=30),
          bones=bones,slots=slots,skins=[dict(name="default",attachments=skin)],
          animations={"animation":dict(bones=tracks,slots=fades)})
(out/"selection.spine-json").write_text(json.dumps(data,separators=(',',':')))
(out/"selection.atlas").write_text("background.png\nsize: 1672,941\nfilter: Linear,Linear\npma: false\npainting\nbounds: 0,0,1672,941\n")
