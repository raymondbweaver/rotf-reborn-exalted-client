"""The Modern menus' background: the scorched plains at dusk, a burning mountain over rivers of lava, ray marched here once.
python scene.py out_folder [width=2560 [land=2048]] writes scene.jpg. What burns in it is found again by its colour in Resources/UiModern.shader, which lets it breathe."""
import sys, numpy as np, time
from PIL import Image
rng=np.random.default_rng(11); N=int(sys.argv[3]) if len(sys.argv)>3 else 2048; L=16.0 # km
def grid(px,seed):
    r=np.random.default_rng(seed); g=r.random((px,px))*2*np.pi; return np.cos(g),np.sin(g)
def perlin(x,y,seed,px=256):
    gx,gy=G.setdefault(seed,grid(px,seed)); xi=np.floor(x).astype(int); yi=np.floor(y).astype(int); xf=x-xi; yf=y-yi; u=xf**3*(xf*(xf*6-15)+10); v=yf**3*(yf*(yf*6-15)+10)
    def d(i,j): a=(yi+j)%px; b=(xi+i)%px; return gx[a,b]*(xf-i)+gy[a,b]*(yf-j)
    return ((d(0,0)*(1-u)+d(1,0)*u)*(1-v)+(d(0,1)*(1-u)+d(1,1)*u)*v)*1.5
G={}
def fbm(x,y,o,seed,gain=.5,ridge=False):
    s=0;a=1;t=0
    for i in range(o):
        n=perlin(x,y,seed+i)
        if ridge: n=1-np.abs(n)*1.6; n=n*n*2-1
        s=s+a*n; t+=a; a*=gain; x,y=x*1.93+y*.31+7.1,y*1.93-x*.31+3.7
    return s/t
def blur(a,s):
    """Gaussian, by Fourier transform."""
    h,w=a.shape[:2]; fy=np.fft.fftfreq(h)[:,None]; fx=np.fft.rfftfreq(w)[None]; k=np.exp(-2*np.pi**2*s*s*(fx*fx+fy*fy))
    if a.ndim==2: return np.fft.irfft2(np.fft.rfft2(a)*k,(h,w))
    return np.stack([np.fft.irfft2(np.fft.rfft2(a[...,i])*k,(h,w)) for i in range(a.shape[2])],-1)
def smooth(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
t0=time.time(); zz,xx=np.mgrid[0:N,0:N]*L/N
# the land: a plain between two walls of rock that open towards the mountain
wx=xx+.35*fbm(xx*.9,zz*.9,4,100); wz=zz+.35*fbm(xx*.9+5,zz*.9,4,110)
ridges=fbm(wx*.55,wz*.55,9,120,.52,True); rough=fbm(xx*2.2,zz*2.2,8,140,.5,True); small=fbm(xx*9,zz*9,6,160,.55)
VX,VZ=9.35,10.2; rx,rz=xx-VX,zz-VZ; r=np.sqrt(rx*rx+rz*rz); an=np.arctan2(rz,rx)
side=np.abs(xx-8-.5*np.sin(zz*.6)); wall=smooth(1.0+.10*zz,3.2+.12*zz,side); H=.05*rough+.012*small+wall*(.55+.75*(ridges*.5+.5)*(.6+.08*zz))+.18*(ridges*.5+.5)*smooth(6,14,zz)
gully=fbm(np.cos(an)*3.2+r*.35,np.sin(an)*3.2+r*.35,7,180,.55,True); cone=2.75*np.exp(-(r/1.75)**1.12)*(1+.05*gully)+.16*gully*np.exp(-(r/2.4)**2)*smooth(.15,.8,r); crater=.55*np.exp(-(r/.26)**4); H=np.maximum(H,0)*(1-.7*np.exp(-(r/2.6)**2))+cone-crater
# where it burns: the crater, streams down its flanks, and a river with cracks through the plain
stream=np.abs(fbm(np.cos(an)*2.1+.22*r,np.sin(an)*2.1+.22*r,4,200)+.05*small); E=np.exp(-(stream/(.020+.012*np.clip(1.6-r,0,2)))**2)*smooth(3.1,.5,r)*(.4+.9*(fbm(an*1.5,r*0+3,2,215)>-.12))
E=np.maximum(E,smooth(.27,.16,r)*1.6); mid=8+.75*np.sin(zz*.62+.5)+.35*np.sin(zz*1.7)+.12*fbm(xx*1.2,zz*1.2,4,220); dist=np.abs(xx-mid); width=.045+.018*zz+.05*(fbm(xx*2,zz*2,3,230)+.2); river=smooth(1.25,.75,dist/np.maximum(width,.03))*smooth(9.6,8.0,zz)
crack=np.abs(fbm(xx*2.6,zz*2.6,5,240)); cracks=np.exp(-(crack/.020)**2)*smooth(1.7,.2,dist)*(1-wall)*smooth(9.5,6,zz); H=H-.05*river*(1-wall)-.02*cracks; H=np.where(river>.5,np.minimum(H,.004+.004*small),H)
crust=smooth(-.10,.45,fbm(xx*6+.6*small,zz*6,6,260,.6)); E=np.maximum(E,river*(1.25-1.0*crust)); E=np.maximum(E,cracks*.75)
gz,gx=np.gradient(H,L/N); nrm=np.stack([-gx,np.ones_like(H),-gz],-1); nrm/=np.linalg.norm(nrm,axis=-1,keepdims=True)
light=(lambda k:blur(E,3*k)*.7+blur(E,10*k)*1.0+blur(E,34*k)*.8+blur(E,90*k)*.35)(N/2048); heat=np.array([1.0,.30,.06])
# a last cold light from the upper left, with its shadows
S=np.array([-.80,.36,-.48]); S/=np.linalg.norm(S); sh=np.ones_like(H); step=2
for i in range(1,130*N//2048):
    d=i*step*L/N*(1+i*.02); ix=np.clip(((xx+S[0]*d)*N/L).astype(int),0,N-1); iz=np.clip(((zz+S[2]*d)*N/L).astype(int),0,N-1); sh=np.minimum(sh,np.clip(1-(H[iz,ix]-H-S[1]*d)/(.02+.03*d),0,1))
ao=np.clip(1-(blur(H,9*N/2048)-H)*4.2,.25,1.15)*np.clip(1-(blur(H,40*N/2048)-H)*.8,.4,1.1); rock=(.085+.03*fbm(xx*14,zz*14,5,300)+.02*ridges)[...,None]*np.array([1.0,.93,.92]); ash=smooth(.72,.9,nrm[...,1])[...,None]*.035*np.array([1,1.0,1.08]); base=rock+ash
col=base*((np.clip(nrm@S,0,1)*sh)[...,None]*np.array([1.4,1.6,2.6])*.23+ao[...,None]*(.5+.5*nrm[...,1:2])*np.array([.30,.32,.66])*.34)
back=np.clip(nrm[...,2]*-.2+.8*nrm[...,1]+.25,0,1.2); col+=base*heat*(light*(.35+.65*back)*ao)[...,None]*5.8; hot=np.clip(E,0,1.6)[...,None]; col=col*(1-np.clip(hot*1.2,0,1))+hot**1.3*np.array([2.6,.62,.09])*1.5+np.clip(hot-.75,0,1)*np.array([2.5,1.7,.5])*1.8
print('land',round(time.time()-t0),flush=True)

W=int(sys.argv[2]) if len(sys.argv)>2 else 2560; Hh=W*9//16
py,px=np.mgrid[0:Hh,0:W]; sx=((px+.5)/W*2-1)*16/9; sy=1-(py+.5)/Hh*2; F=1.55; ro=np.array([7.75,.50,.55]); pitch=.035
d=np.stack([sx+.10,sy+F*np.tan(pitch),np.full(sx.shape,F)],-1); d/=np.linalg.norm(d,axis=-1,keepdims=True)
def samp(A,x,z):
    u=np.clip(x*N/L,0,N-1.001); v=np.clip(z*N/L,0,N-1.001); i=u.astype(int); j=v.astype(int); fu=u-i; fv=v-j
    if A.ndim==3: fu=fu[...,None]; fv=fv[...,None]
    return (A[j,i]*(1-fu)+A[j,i+1]*fu)*(1-fv)+(A[j+1,i]*(1-fu)+A[j+1,i+1]*fu)*fv
dd=d.reshape(-1,3); T=np.full(len(dd),1e9); alive=np.arange(len(dd)); t=np.full(len(dd),.12); prev=t.copy(); H32=H.astype('f4')
for i in range(620):
    q=ro+dd[alive]*t[alive][:,None]; h=q[:,1]-samp(H32,q[:,0],q[:,2]); hit=h<0; T[alive[hit]]=(t[alive[hit]]+prev[alive[hit]])/2; gone=(q[:,2]>L-.05)|(q[:,1]>3.4)|(q[:,0]<.02)|(q[:,0]>L-.02); keep=~hit&~gone; a2=alive[keep]; prev[a2]=t[a2]; t[a2]+=np.maximum(.0016*t[a2]+.0008,h[keep]*.33); alive=a2
    if not len(alive): break
T=T.reshape(Hh,W); q=ro+d*np.minimum(T,40)[...,None]; ground=T<1e8; print('rays',round(time.time()-t0),i,flush=True)
g=np.where(ground[...,None],samp(col,q[...,0],q[...,2]),0); det=fbm(q[...,0]*60,q[...,2]*60,5,400)*np.exp(-T*.5); g*=(1+.55*det)[...,None]
# the sky: dusk, torn clouds lit from below, a column of smoke
el=d[...,1]; az=np.arctan2(d[...,0],d[...,2]); vaz=np.arctan2(VX-ro[0],VZ-ro[2]); top=np.array([.016,.020,.050]); mid_=np.array([.060,.036,.080]); low=np.array([.34,.095,.045]); k=np.clip(el/.62,0,1)[...,None]
sky=top*smooth(.35,1.0,k)+mid_*(1-smooth(.35,1.0,k))*smooth(.0,.35,k)+low*(1-smooth(0,.35,k)); near=np.exp(-((az-vaz)/.42)**2-(el/.32)**2)[...,None]; sky=sky+near*np.array([.50,.13,.035])
cx=d[...,0]/(el+.11); cz=d[...,2]/(el+.11); c=fbm(cx*.55+.8*fbm(cx*.4,cz*.4,3,500),cz*1.0,8,520,.56); cl=smooth(-.05,.55,c)*smooth(.0,.10,el); under=np.exp(-((az-vaz)/.62)**2)[...,None]*np.exp(-el*2.2)[...,None]; edge=smooth(.7,.0,np.abs(c-.12)*3)[...,None]
clouds=np.array([.040,.030,.052])*(1.1-.5*cl[...,None])+under*np.array([.80,.21,.055])*(.28+.8*edge)+(1-under)*np.array([.07,.034,.055])*edge*.7; sky=sky*(1-.86*cl[...,None])+clouds*.86*cl[...,None]
star=(rng.random((Hh,W))>.99955)*rng.random((Hh,W))**3; sky+=(blur(star,.6*W/2560+.3)*3.0*smooth(.35,.8,el)*(1-cl))[...,None]*np.array([.9,.95,1.1])
# smoke, in the plane of the mountain
D=VZ-ro[2]; X=d[...,0]/d[...,2]*D+ro[0]-VX; Y=d[...,1]/d[...,2]*D+ro[1]-2.35; up=np.clip(Y,0,9); bend=.26*up**1.45; wide=.15+.36*up**.95; w1=fbm(X*1.1+3,Y*1.0,5,600)*.5; body=(X-bend)/wide+w1*1.1; puff=fbm((X-bend)*2.2+w1*2.2,Y*1.7-.4*np.abs(X-bend),8,620,.58,True)
dens=smooth(1.15,.15,np.abs(body)-.34*puff)*smooth(-.06,.12,Y)*np.exp(-up*.20); lit=np.exp(-up*.95)*(.65+.8*smooth(-.2,.7,puff)); side_=smooth(.6,-.8,body)*(.5+.5*puff); smoke=np.array([.030,.026,.040])*(1+1.3*np.clip(side_,0,1))[...,None]+lit[...,None]*np.array([1.55,.36,.07])*1.15; sky=sky*(1-.95*dens[...,None])+smoke*.95*dens[...,None]
# air: haze that thickens low down and takes the fire's colour
fog=1-np.exp(-np.minimum(T,40)*.115*np.exp(-np.clip(q[...,1],0,3)*1.15)); fcol=np.array([.050,.030,.050])+near*np.array([.55,.15,.04])*.55+np.exp(-(sx/1.1)**2)[...,None]*np.array([.05,.014,.006]); g=g*(1-fog[...,None])+fcol*fog[...,None]
img=np.where(ground[...,None],g,sky); bright=np.clip(img-.75,0,6)
def bloom(a,s):
    m=int(min(3*s+2,Hh-1)); w=((m,m),(m,m))+((0,0),)*(a.ndim-2); return blur(np.pad(a,w,'reflect'),s)[m:-m,m:-m]
s=W/2560; img+=bloom(bright,5*s)*.20+bloom(bright,18*s)*.16+bloom(bright,70*s)*.14+bloom(bright,240*s)*.10
img*=(1-.42*smooth(.75,2.1,np.sqrt((sx*.9)**2+(sy*1.15)**2)))[...,None]; img=img*1.16; img=(img*(2.51*img+.03))/(img*(2.43*img+.59)+.14); img=np.clip(img,0,1)**(1/2.2); lum=(img@np.array([.3,.59,.11]))[...,None]; img=np.clip(lum+(img-lum)*1.10,0,1); img=np.clip(img+rng.normal(0,.006,(Hh,W,1)),0,1)
Image.fromarray((img*255+.5).astype('uint8')).save(sys.argv[1]+'/scene.jpg',quality=93,subsampling=0); print('done',round(time.time()-t0),flush=True)
