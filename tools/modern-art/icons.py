"""The Modern interface's drawn pictures: potions, gold and fame, ray marched here once. python icons.py art.png [cell pixels=256]
Cells, 4 x 4 from the upper left: 1 gold, 2 fame, 3 health potion, 4 magic potion, 5..12 the stat potions in the Potion Storage's order (life, mana, attack, defense, speed, dexterity, vitality, wisdom)."""
import sys, numpy as np
from PIL import Image
SS=2
def norm(v): return v/np.maximum(np.linalg.norm(v,axis=-1,keepdims=True),1e-9)
def smin(a,b,k): h=np.clip(.5+.5*(b-a)/k,0,1); return b*(1-h)+a*h-k*h*(1-h)
def env(d):
    """A studio: a large soft box above left, a strip at the right, a warm floor."""
    y=d[...,1]; base=np.stack([.10+.16*np.clip(y,0,1),.11+.18*np.clip(y,0,1),.14+.24*np.clip(y,0,1)],-1); base+=np.clip(-y,0,1)[...,None]*np.array([.20,.12,.07])
    k=norm(np.array([-.55,.75,.45])); s=np.clip((d@k-.80)/.10,0,1); s=s*s*(3-2*s); base+=s[...,None]*np.array([3.2,3.1,2.9])
    r=np.clip(1-np.abs(d[...,0]-.86)/.10,0,1)*np.clip(1-np.abs(y-.1)/.75,0,1); return base+r[...,None]*np.array([1.5,1.7,2.1])
def march(sdf,ro,rd,tmax=8,n=140):
    t=np.zeros(ro.shape[:-1]); 
    for _ in range(n): d=sdf(ro+rd*t[...,None]); t=np.where(t<tmax,t+d*.8,t)
    return t, (sdf(ro+rd*t[...,None])<.004)&(t<tmax)
def grad(sdf,p,e=.002):
    return norm(np.stack([sdf(p+np.eye(3)[i]*e)-sdf(p-np.eye(3)[i]*e) for i in range(3)],-1))
def fresnel(c,f0): return f0+(1-f0)*np.clip(1-c,0,1)**5
def cam(S):
    y,x=np.mgrid[0:S,0:S]; x=(x+.5)/S*2-1; y=1-(y+.5)/S*2; z=3.9; ro=np.zeros((S,S,3)); ro[...]=[0,.25,z]; tgt=np.stack([x*1.24,y*1.24+.01,np.zeros_like(x)],-1); return ro,norm(tgt-ro)
def flask(kind):
    """The outside of the glass; every kind of potion has its own silhouette."""
    def f(p):
        x,y,z=p[...,0],p[...,1],p[...,2]; r=np.sqrt(x*x+z*z)
        if kind==0: b=np.sqrt(x*x+((y+.28)*1.04)**2+z*z)-.70; b=np.maximum(b,-(y+.90)) # round
        elif kind==1: q=np.clip((y+.92)/1.2,0,1); b=(r-(.70-.48*q**1.25))*.80; b=np.maximum(b,np.maximum(-(y+.92),y-.40)) # cone
        else: a=np.abs(x)-.50; c=np.abs(z)-.34; yy=np.abs(y+.32)-.50; b=np.sqrt(np.maximum(a,0)**2+np.maximum(c,0)**2+np.maximum(yy,0)**2)+np.minimum(np.maximum(a,np.maximum(c,yy)),0)-.12 # square
        neck=np.maximum(r-.20,np.abs(y-.50)-.26); lip=np.sqrt(np.maximum(r-.21,0)**2+(np.maximum(np.abs(y-.66)-.02,0))**2)-.065; return smin(smin(b,neck,.16),lip,.04)
    return f
def cork(p): r=np.sqrt(p[...,0]**2+p[...,2]**2); y=p[...,1]; w=.165+.03*(y-.85); return np.maximum(r-w,np.abs(y-.86)-.15)-.02
def potion(S,col,kind=0,level=.02,glow=.35):
    ro,rd=cam(S); f=flask(kind); both=lambda p:np.minimum(f(p),cork(p)); t,hit=march(both,ro,rd); p=ro+rd*t[...,None]; n=grad(both,p); out=np.zeros((S,S,3)); al=hit.astype(float)
    is_cork=hit&(cork(p)<f(p)); L=norm(np.array([-.55,.75,.6])); dif=np.clip(n@L,0,1)
    # cork
    g=np.sin(p[...,1]*60+np.sin(p[...,0]*23)*2+np.sin(p[...,2]*31))*.5+.5; h=np.sin(p[...,0]*91+p[...,1]*57)*np.sin(p[...,2]*83-p[...,1]*39)*.5+.5; c=np.array([.56,.36,.19])*(.62+.3*g+.25*h)[...,None]; corkc=c*(.22+1.05*dif)[...,None]
    # glass: refract in, find the way out, and what liquid lies on it
    eta=1/1.25; c1=np.clip(-(n*rd).sum(-1),0,1); k=1-eta*eta*(1-c1*c1); ref=norm(rd*eta+n*(eta*c1-np.sqrt(np.maximum(k,0)))[...,None]); inner=lambda q:-(f(q)+.055)
    q0=p+ref*.075; ti=np.zeros((S,S)); 
    for _ in range(70): ti+=np.maximum(inner(q0+ref*ti[...,None]),0)*.8
    back=q0+ref*ti[...,None]; steps=36; dens=np.zeros((S,S)); lit=np.zeros((S,S)); surf=np.zeros((S,S)); bub=np.zeros((S,S)); rng=np.random.default_rng(5); B=[(rng.uniform(-.42,.42),rng.uniform(-.78,level-.06),rng.uniform(-.3,.45),rng.uniform(.018,.05)) for _ in range(16)]
    for i in range(steps):
        a=(i+.5)/steps; q=q0+ref*(ti*a)[...,None]; wave=level+.025*np.sin(q[...,0]*7+1)*np.cos(q[...,2]*6); inside=(q[...,1]<wave)&(ti>0); d=ti/steps; dens+=inside*d; depth=np.clip(wave-q[...,1],0,2); swirl=.5+.5*np.sin(q[...,0]*6+np.sin(q[...,1]*7+q[...,2]*5)*1.9+q[...,1]*4); lit+=inside*d*np.exp(-dens*1.4)*(np.exp(-depth*1.9)*1.15+.38*swirl+glow*.55); surf=np.maximum(surf,inside*np.exp(-np.abs(q[...,1]-wave)*42)); 
        for bx,by,bz,br in B: m=np.abs(np.sqrt((q[...,0]-bx)**2+(q[...,1]-by)**2+(q[...,2]-bz)**2)-br); bub=np.maximum(bub,inside*np.clip(1-m/.013,0,1)*.7)
    col=np.array(col); deep=col**1.7; T=np.exp(-dens[...,None]*(1.02-col)*3.6); nb=-grad(f,back); through=env(norm(ref+nb*-.25))*.42; body=through*T*np.where(dens[...,None]>0,col,np.array([.78,.86,.92]))
    body+=(col*.97+.01)*lit[...,None]*1.02+deep*np.clip(dens,0,1)[...,None]*.16; body+=surf[...,None]*(col*.55+.35)*.6+bub[...,None]*(col*.5+.5)*.45
    fr=fresnel(c1,.05)[...,None]; refl=env(rd+2*c1[...,None]*n); glass=body*(1-fr)+refl*fr*1.25+refl*.045; rim=(1-c1)**3; glass+=rim[...,None]*(col*.35+np.array([.25,.3,.36])*.6)
    out=np.where(is_cork[...,None],corkc,glass); return out*al[...,None],al
def disc_sdf(p,R=.86,T=.11): r=np.sqrt(p[...,0]**2+p[...,1]**2); a=r-R; b=np.abs(p[...,2])-T; return np.sqrt(np.maximum(a,0)**2+np.maximum(b,0)**2)+np.minimum(np.maximum(a,b),0)-.045
def rot(p,ax,ay):
    c,s=np.cos(ax),np.sin(ax); y=p[...,1]*c-p[...,2]*s; z=p[...,1]*s+p[...,2]*c; x=p[...,0]; c,s=np.cos(ay),np.sin(ay); return np.stack([x*c+z*s,y,-x*s+z*c],-1)
def poly(x,y,pts):
    """Signed distance to a closed outline."""
    pts=np.array(pts,float); d=np.full(x.shape,1e9); s=np.ones(x.shape); j=len(pts)-1
    for i in range(len(pts)):
        a,b=pts[i],pts[j]; e=b-a; wx,wy=x-a[0],y-a[1]; h=np.clip((wx*e[0]+wy*e[1])/(e@e),0,1); d=np.minimum(d,(wx-e[0]*h)**2+(wy-e[1]*h)**2); c1=y>=a[1]; c2=y<b[1]; c3=e[0]*wy>e[1]*wx; s=np.where((c1&c2&c3)|(~c1&~c2&~c3),-s,s); j=i
    return s*np.sqrt(d)
def metal(S,sdf,base,emit=None,rough=.10):
    ro,rd=cam(S); t,hit=march(sdf,ro,rd,n=170); p=ro+rd*t[...,None]; n=grad(sdf,p,.004); c1=np.clip(-(n*rd).sum(-1),0,1); r=rd+2*c1[...,None]*n; rng=np.random.default_rng(2); e=0
    for _ in range(14): e=e+env(norm(r+rng.normal(size=3)*rough))/14
    f=base+(1-base)*(np.clip(1-c1,0,1)**5)[...,None]; ao=np.clip(sdf(p+n*.09)/.09,0,1)*.6+.4; L=norm(np.array([-.55,.75,.6])); o=e*f*1.25+base*(np.clip(n@L,0,1)*.38+.12)[...,None]; o*=ao[...,None]
    if emit is not None: o+=emit(p,n)
    return o*hit[...,None],hit.astype(float)
def gold(S):
    crown=[(-.42,-.26),(-.48,.24),(-.22,.02),(0,.40),(.22,.02),(.48,.24),(.42,-.26)]
    def f(q):
        p=rot(q,-.22,.34); d=disc_sdf(p); r=np.sqrt(p[...,0]**2+p[...,1]**2); z=np.abs(p[...,2]); d=d+.030*np.clip((.70-r)/.03,0,1)*(z>.05); e=poly(p[...,0],p[...,1],crown); d=d-.055*np.clip(.5-e/.05,0,1)*(z>.05); a=np.arctan2(p[...,1],p[...,0]); return (d+.012*np.clip(np.sin(a*40)*2,-1,1)*(np.abs(p[...,2])<.12)*(r>.84))*.6
    return metal(S,f,np.array([1.0,.70,.20]),lambda p,n:np.clip(n[...,1:2]*.5-n[...,0:1]*.35,0,1)*np.array([.75,.50,.14]))
def fame(S):
    # a flame of polished copper and gold with a burning heart
    flame=[(0,-.86),(.34,-.78),(.58,-.50),(.64,-.14),(.50,.16),(.42,.42),(.30,.24),(.20,.46),(.10,.92),(-.10,.60),(-.26,.34),(-.40,.44),(-.46,.12),(-.62,-.14),(-.60,-.50),(-.34,-.78)]; core=[(0,-.66),(.24,-.56),(.32,-.30),(.18,-.02),(.10,.24),(-.06,.04),(-.24,-.16),(-.30,-.40),(-.20,-.58)]
    def f(q): p=rot(q,-.08,.26); e=poly(p[...,0],p[...,1],flame)-.02; w=.10+.16*np.clip(-e/.32,0,1)**.6; d=np.maximum(e,np.abs(p[...,2])-w); c=poly(p[...,0],p[...,1],core); return np.maximum(d,-np.maximum(c,.10-np.abs(p[...,2])))*.6
    def heat(p,n):
        q=rot(p,-.08,.26); c=poly(q[...,0],q[...,1],core); y=np.clip((q[...,1]+.7)/1.0,0,1)[...,None]; return np.clip(.5-c/.03,0,1)[...,None]*(np.array([1.6,1.05,.42])*(1-y)+np.array([1.3,.42,.10])*y)+np.exp(-np.maximum(c,0)*9)[...,None]*np.array([.75,.26,.05])*.55
    return metal(S,f,np.array([.98,.46,.15]),heat)
def finish(rgb,a,S):
    rgb=1-np.exp(-rgb*1.5); rgb=np.clip(rgb,0,1)**(1/1.55); g=rgb@np.array([.3,.59,.11]); rgb=np.clip(g[...,None]+(rgb-g[...,None])*1.38,0,1); rgb=rgb*rgb*(3-2*rgb)*.45+rgb*.55; rgb*=a[...,None]
    n=S//SS; sh=lambda v:v.reshape(n,SS,n,SS,-1).mean((1,3)); rgb=sh(rgb); a=sh(a[...,None])[...,0]
    k=np.exp(-np.arange(-12,13)**2/(2*4.5**2)); k/=k.sum(); s=np.apply_along_axis(lambda m:np.convolve(m,k,'same'),0,a); s=np.apply_along_axis(lambda m:np.convolve(m,k,'same'),1,s); s=np.roll(s,n//40,0)*.55; s[:n//30]=0; al=a+s*(1-a)
    c=rgb/np.maximum(al,1e-4)[...,None]; c=np.where(al[...,None]<.01,0,c); return np.concatenate([np.clip(c,0,1),al[...,None]],-1)
CELLS=[lambda S:gold(S),lambda S:fame(S),lambda S:potion(S,(1,.10,.08),0),lambda S:potion(S,(.16,.34,1),0),
 lambda S:potion(S,(.25,.95,.95),2),lambda S:potion(S,(1,.86,.20),2),lambda S:potion(S,(.92,.32,.95),1),lambda S:potion(S,(.62,.66,.74),1),
 lambda S:potion(S,(.28,.92,.45),1),lambda S:potion(S,(1,.52,.12),1),lambda S:potion(S,(1,.14,.14),1),lambda S:potion(S,(.32,.66,1),1)]
if __name__=='__main__':
    n=int(sys.argv[2]) if len(sys.argv)>2 else 256; sheet=np.zeros((4*n,4*n,4))
    for i,c in enumerate(CELLS): sheet[i//4*n:i//4*n+n,i%4*n:i%4*n+n]=finish(*c(n*SS),n*SS); print(i+1,flush=True)
    Image.fromarray((sheet*255+.5).astype('uint8'),'RGBA').save(sys.argv[1])
