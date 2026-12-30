"""Renders a vector symbol of the client's SWF (tools/unswf.py) to a PNG, for the few pictures that are Flash drawings rather than bitmaps.
usage: render_symbol.py client.swf ClassName out.png [pixels per unit=4]
Flat filled shapes only, which is all the symbols the port needs have (FameIconBackgroundDesign, StarGraphic)."""
import struct,sys
from PIL import Image,ImageDraw,ImageChops
b=open(sys.argv[1],'rb').read()[8:]; want=sys.argv[2]; K=float(sys.argv[4]) if len(sys.argv)>4 else 4; SS=4
class Bits:
    def __init__(s,b): s.b=b; s.p=0
    def u(s,n):
        v=0
        for _ in range(n): v=v<<1|(s.b[s.p>>3]>>(7-(s.p&7)))&1; s.p+=1
        return v
    def s(s,n):
        v=s.u(n); return v-(1<<n) if n and v>>(n-1) else v
    def align(s): s.p=(s.p+7)//8*8
    def byte(s): s.align(); return s.u(8)
def rect(r): n=r.u(5); v=[r.s(n)/20 for _ in range(4)]; r.align(); return v
def tags(b,p):
    while p<len(b):
        t=struct.unpack_from('<H',b,p)[0]; p+=2; n=t&63; t>>=6
        if n==63: n=struct.unpack_from('<I',b,p)[0]; p+=4
        yield t,b[p:p+n]; p+=n
r=Bits(b); rect(r); chars={}; ids={}
for t,x in tags(b,(r.p>>3)+4):
    if t in(2,22,32,39): chars[struct.unpack_from('<H',x)[0]]=(t,x)
    if t==76:
        q=2
        for _ in range(struct.unpack_from('<H',x)[0]): i=struct.unpack_from('<H',x,q)[0]; e=x.index(b'\0',q+2); ids[x[q+2:e].decode().split('.')[-1]]=i; q=e+1
def shapes(i):
    """The shapes a sprite places; these symbols place theirs untransformed."""
    t,x=chars[i]
    if t!=39: yield t,x; return
    for tt,y in tags(x,4):
        if tt==26 and y[0]&2: yield from shapes(struct.unpack_from('<H',y,3)[0])
def paths(t,x):
    r=Bits(x); r.p=16; box=rect(r); alpha=t==32
    def styles():
        n=r.byte(); f=[]
        for _ in range(n):
            assert r.byte()==0,'only solid fills'; c=[r.byte() for _ in range(4 if alpha else 3)]; f.append(tuple(c) if alpha else (*c,255))
        assert r.byte()==0,'no lines'; r.align(); return f,r.u(4),r.u(4)
    groups=[]; fills,nf,nl=styles(); edges=[[] for _ in fills]; X=Y=0; f0=f1=0
    def edge(pts):
        if f1: edges[f1-1].append(pts)
        if f0: edges[f0-1].append(pts[::-1])
    while True:
        if not r.u(1):
            f=r.u(5)
            if not f: break
            if f&1: n=r.u(5); X=r.s(n)/20; Y=r.s(n)/20
            if f&2: f0=r.u(nf)
            if f&4: f1=r.u(nf)
            if f&8: r.u(nl)
            if f&16: groups.append((fills,edges)); fills,nf,nl=styles(); edges=[[] for _ in fills]
        elif r.u(1):
            n=r.u(4)+2; a=(X,Y)
            if r.u(1): X+=r.s(n)/20; Y+=r.s(n)/20
            elif r.u(1): Y+=r.s(n)/20
            else: X+=r.s(n)/20
            edge([a,(X,Y)])
        else:
            n=r.u(4)+2; a=(X,Y); c=(X+r.s(n)/20,Y+r.s(n)/20); X=c[0]+r.s(n)/20; Y=c[1]+r.s(n)/20
            edge([((1-u)**2*a[0]+2*u*(1-u)*c[0]+u*u*X,(1-u)**2*a[1]+2*u*(1-u)*c[1]+u*u*Y) for u in [k/8 for k in range(9)]])
    groups.append((fills,edges)); return box,groups
def loops(edges):
    key=lambda p:(round(p[0]*20),round(p[1]*20)); at={}
    for e in edges: at.setdefault(key(e[0]),[]).append(e)
    while at:
        k=next(iter(at)); start=k; out=[]
        while k in at:
            e=at[k].pop()
            if not at[k]: del at[k]
            out+=e[:-1]; k=key(e[-1])
            if k==start: break
        if len(out)>2: yield out
img=None
for t,x in shapes(ids[want]):
    box,groups=paths(t,x); w,h=int(box[1]*K+.999),int(box[3]*K+.999); print(want,box)
    if img is None: img=Image.new('RGBA',(w,h))
    for fills,edges in groups:
        for color,es in zip(fills,edges):
            m=Image.new('1',(w*SS,h*SS))
            for l in loops(es): n=Image.new('1',m.size); ImageDraw.Draw(n).polygon([(px*K*SS,py*K*SS) for px,py in l],fill=1); m=ImageChops.logical_xor(m,n)
            layer=Image.new('RGBA',(w,h),color[:3]+(0,)); layer.putalpha(m.convert('L').resize((w,h),Image.BOX)); img=Image.alpha_composite(img,layer); print('  fill #%02x%02x%02x'%color[:3],len(es),'edges')
img.save(sys.argv[3])
