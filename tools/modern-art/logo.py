"""The Modern title: EXALTED in chiselled metal over embers, ROTF above it, from the client's own bold font. python logo.py logo.png"""
import sys, struct, os, numpy as np
from PIL import Image
here=os.path.dirname(os.path.abspath(__file__)); d=open(here+'/../../client/Assets/StreamingAssets/Fonts/MyriadProBold.bin','rb').read(); p=4
def i32():
    global p; p+=4; return struct.unpack_from('<i',d,p-4)[0]
def i16(): 
    global p; p+=2; return struct.unpack_from('<h',d,p-2)[0]
em=i32(); [i32() for _ in range(3)]; font={}
for _ in range(i32()):
    c=chr(i16()&65535); adv=i16()/em; outs=[]
    for _ in range(i16()&65535):
        pts=[]; lx=ly=cx=cy=0; curve=False
        for _ in range(i16()&65535):
            x,y=i16()/em,i16()/em; on=d[p]; p+=1
            if not on: cx,cy,curve=x,y,True; continue
            if curve: pts+=[((1-t)**2*lx+2*(1-t)*t*cx+t*t*x,(1-t)**2*ly+2*(1-t)*t*cy+t*t*y) for t in (k/10 for k in range(1,10))]
            pts.append((x,y)); lx,ly,curve=x,y,False
        outs.append(np.array(pts))
    font[c]=(adv,outs)
W,H=1600,560; S=2; yy,xx=np.mgrid[0:H*S,0:W*S].astype('f4'); xx=(xx+.5)/S; yy=(yy+.5)/S
def word(text,size,space,cx,base,stretch=1.0):
    """Signed distance in pixels, positive inside."""
    w=sum(font[c][0]*stretch+space for c in text)*size-space*size; x=cx-w/2; dist=np.full(xx.shape,1e9,'f4'); wind=np.zeros(xx.shape,'i4')
    for c in text:
        adv,outs=font[c]; x0,x1=int(max(0,(x-60)*S)),int(min(W*S,(x+adv*size*stretch+60)*S)); X,Y=xx[:,x0:x1],yy[:,x0:x1]; D=dist[:,x0:x1]; N=wind[:,x0:x1]
        for o in outs:
            q=o*[size*stretch,size]+[x,base]; r=np.roll(q,-1,0)
            for a,b in zip(q,r):
                e=b-a; l=e@e
                if l<1e-9: continue
                wx,wy=X-a[0],Y-a[1]; h=np.clip((wx*e[0]+wy*e[1])/l,0,1); np.minimum(D,(wx-e[0]*h)**2+(wy-e[1]*h)**2,out=D)
                if a[1]!=b[1]: s=(Y>=min(a[1],b[1]))&(Y<max(a[1],b[1])); xi=a[0]+(Y-a[1])*e[0]/e[1]; N+=(s&(X<xi))*(1 if e[1]>0 else -1)
        x+=(adv*stretch+space)*size
    return np.sqrt(dist)*np.where(wind!=0,1,-1)
def noise(s,seed):
    r=np.random.default_rng(seed); g=r.random((int(H*S/s)+3,int(W*S/s)+3)); y=yy*S/s; x=xx*S/s; i=y.astype(int); j=x.astype(int); fy=y-i; fx=x-j; fy=fy*fy*(3-2*fy); fx=fx*fx*(3-2*fx); return (g[i,j]*(1-fx)+g[i,j+1]*fx)*(1-fy)+(g[i+1,j]*(1-fx)+g[i+1,j+1]*fx)*fy
def blur(a,s):
    f=np.fft.fftfreq(a.shape[0])[:,None]; g=np.fft.rfftfreq(a.shape[1])[None]; return np.fft.irfft2(np.fft.rfft2(a)*np.exp(-2*np.pi**2*(s*S)**2*(f*f+g*g)),a.shape)
main=word('EXALTED',250,.075,W/2,400,1.06); up=word('ROTF',92,.62,W/2,150)
dist=np.maximum(main,up*1.0); inside=np.clip(dist*S+.5,0,1); bevel=np.where(up>main,7,13.0); h=np.clip(dist,0,bevel); wear=(noise(70,1)*.4+noise(26,2)*.3+noise(9,3)*.2+noise(4,4)*.1)
h=h+(wear-.5)*2.2; gy,gx=np.gradient(blur(h,.8),1/S); n=np.stack([-gx,gy,np.full_like(gx,.95)],-1); n/=np.linalg.norm(n,axis=-1,keepdims=True); flat=np.clip((dist-bevel)/2,0,1)
t=np.clip((yy-200)/210,0,1); tu=np.clip((yy-80)/75,0,1); t=np.where(up>main,tu,t); L=np.array([-.45,.78,.43]); dif=np.clip(n@L,0,1); sky=np.clip(n[...,1]*.5+.5,0,1)
steel=np.stack([.80-.26*t,.79-.36*t,.80-.46*t],-1)*(.72+.45*(wear-.5))[...,None]; horizon=np.exp(-((t-.56)/.05)**2)*flat; col=steel*(.30+1.05*dif+.20*sky)[...,None]; col+=np.clip(n[...,1:2],0,1)**3*np.array([1.0,.96,.90])*.55; low=np.clip(-n[...,1],0,1)[...,None]; col=col*(1-.55*low)+low*np.array([1.15,.36,.07])*(.75+.5*t)[...,None]
col+=flat[...,None]*(np.clip(t-.45,0,1)**1.4*1.35)[...,None]*np.array([1.0,.34,.08]); col-=horizon[...,None]*.16
crack=np.abs(noise(46,7)-.5)+.35*np.abs(noise(17,8)-.5); vein=np.exp(-(crack/.022)**2)*np.clip((t-.35)*2.2,0,1)*inside; col+=vein[...,None]*np.array([2.6,.95,.22])
edge=np.clip(1-np.abs(dist-1.2)/1.2,0,1); col+=edge[...,None]*np.array([.42,.34,.26])*(1.2-t)[...,None]
# embers behind it, and a dark halo so that it stands on anything
g=blur(inside,16); g2=blur(inside*np.clip(t*1.6,0,1),34); halo=np.clip(blur(inside,9)*1.5,0,1)*.72; fire=np.clip(g*.35+g2*1.1,0,1)[...,None]*np.array([1.0,.30,.05])*.85
# hairlines beside ROTF
for s in(-1,1):
    x=(xx-W/2)*s; line=np.clip(1.1-np.abs(yy-118)/1.0,0,1)*np.clip((x-235)/6,0,1)*np.clip((640-x)/300,0,1); col=np.where(inside[...,None]>0,col,np.array([.95,.62,.32])); inside=np.maximum(inside,line*.9)
col=np.clip(col,0,4); col=col/(1+np.maximum(col-.8,0)*.45); a=inside+(1-inside)*halo; prem=np.clip(col,0,1)*inside[...,None]+(1-inside)[...,None]*fire*.9; a=np.maximum(a,prem.max(-1)); sh=lambda v:v.reshape(H,S,W,S,-1).mean((1,3)); prem=sh(prem); a=sh(a[...,None]); fade=np.clip(np.minimum(np.minimum(yy,H-yy),np.minimum(xx,W-xx))/60,0,1); fade=sh(fade[...,None]); a=a*fade; prem=prem*fade
out=np.concatenate([np.clip(prem/np.maximum(a,1e-3),0,1),a],-1); Image.fromarray((out*255+.5).astype('uint8'),'RGBA').save(sys.argv[1])
