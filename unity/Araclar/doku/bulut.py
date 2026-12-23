"""Hacimli bulut paftası: yarım küre, 4096x1024. R=örtme, G/B/A = sabah/akşam/gece güneşine göre aydınlık.
Yatay = yön (0..360), dikey = (yükseklik/90)^0.6. Kendi gölgesi ve saçılması hacim içinde hesaplanır."""
import numpy as np,os,math
from numba import njit,prange
from scipy.ndimage import gaussian_filter as gf,zoom
from PIL import Image
rng=np.random.default_rng(7);G=768;K=44;B=30000.;Y0=1500.;Y1=2900.  # tekrar eden 30 km kare
def fft3(n,k,lo,hi,us):
    f=np.sqrt(np.fft.fftfreq(k)[:,None,None]**2*0+(np.fft.fftfreq(k)*k*21)[:,None,None]**2+(np.fft.fftfreq(n)*n)[None,:,None]**2+(np.fft.rfftfreq(n)*n)[None,None,:]**2)
    g=np.where((f>=lo)&(f<=hi),np.maximum(f,1)**-us,0).astype('f4');a=np.fft.irfftn(np.fft.rfftn(rng.standard_normal((k,n,n)).astype('f4'))*g,(k,n,n),axes=(0,1,2)).astype('f4');return a/a.std()
b=fft3(G,K,3,14,1.6)[K//2];orta=fft3(G,K,12,70,1.6);ince=fft3(G,K,50,380,1.35)
h=(np.arange(K)+.5)/K
ort=np.clip((b*.8+.45*orta[K//2]-.45)/1.3,0,1)                         # kümelerin yeri
tepe=.10+.9*np.clip(ort*1.15,0,1)**.75                                  # kalın yerde tepe yüksek
d=np.zeros((K,G,G),'f4')
for i,y in enumerate(h):
    q=y/tepe;pr=np.clip(y/.05,0,1)*np.sqrt(np.clip(1-q*q,0,1));v=pr*(.35+.9*ort)-.42+orta[i]*.20+ince[i]*.13*(.5+y);d[i]=np.clip(v*2.6,0,1)*(ort>0)
SIG=.0042
def isik(yon):
    """Güneşe doğru optik kalınlık: katmanları güneş yönünde kaydırarak yukarıdan aşağı toplar."""
    x,y,z=yon/np.linalg.norm(yon);y=max(y,.2);adim=(Y1-Y0)/K;sx=x/y*adim/(B/G);sz=z/y*adim/(B/G);yol=adim/y;T=np.zeros((K,G,G),'f4');t=np.zeros((G,G),'f4')
    from scipy.ndimage import shift
    for i in range(K-1,-1,-1):
        T[i]=t+d[i]*yol*.5;t=shift(t+d[i]*yol,(-sz,-sx),order=1,mode='grid-wrap')
    return T*SIG
YON=[np.array(v) for v in((.45,.62,.5),(-.5,.24,.75),(.35,.5,.7))];Ls=np.stack([isik(v) for v in YON],-1);V=np.concatenate([d[...,None],Ls],-1).astype('f4')
S=np.array([v/np.linalg.norm(v) for v in YON])
@njit(parallel=True,fastmath=True)
def ciz(V,S,W,H,N):
    o=np.zeros((H,W,4),np.float32)
    for r in prange(H):
        el=((r+.5)/H)**(1/.6)*math.pi/2;sy=math.sin(el);cy=math.cos(el);R=6.36e6
        def_=0
        t0=-R*sy+math.sqrt((R*sy)**2+2*R*Y0+Y0*Y0);t1=-R*sy+math.sqrt((R*sy)**2+2*R*Y1+Y1*Y1);dt=(t1-t0)/N
        for c in range(W):
            az=(c+.5)/W*2*math.pi;dx=math.sin(az)*cy;dz=math.cos(az)*cy;T=1.;a0=0.;a1=0.;a2=0.
            ph=[0.,0.,0.]
            for q in range(3):
                m=dx*S[q,0]+sy*S[q,1]+dz*S[q,2];ph[q]=.62+.38*(1-.36)/(1+.36-1.2*m)**1.5*.6
            j=((c*73856093^r*19349663)&1023)/1024.
            for i in range(N):
                t=t0+(i+j)*dt;yy=math.sqrt((t*cy)**2+(R+t*sy)**2)-R;k=(yy-Y0)/(Y1-Y0)*K-.5
                if k<0:k=0.
                if k>K-1.001:k=K-1.001
                x=(dx*t/B*G)%G;z=(dz*t/B*G)%G;xi=int(x);zi=int(z);ki=int(k);fx=x-xi;fz=z-zi;fk=k-ki;xi%=G;zi%=G;x2=(xi+1)%G;z2=(zi+1)%G;de=0.;l0=0.;l1=0.;l2=0.
                for u in range(8):
                    a=ki+(u&1);bb=z2 if u&2 else zi;cc=x2 if u&4 else xi;w=(fk if u&1 else 1-fk)*(fz if u&2 else 1-fz)*(fx if u&4 else 1-fx);de+=w*V[a,bb,cc,0];l0+=w*V[a,bb,cc,1];l1+=w*V[a,bb,cc,2];l2+=w*V[a,bb,cc,3]
                if de<.004:continue
                e=math.exp(-de*SIG*min(dt,700.));w=T*(1-e);hy=.30+.22*k/K
                # tek saçılma + yavaş sönen çoklu saçılma + gök ışığı
                a0+=w*((math.exp(-l0)*.55+math.exp(-l0*.18)*.5)*ph[0]+hy);a1+=w*((math.exp(-l1)*.55+math.exp(-l1*.18)*.5)*ph[1]+hy);a2+=w*((math.exp(-l2)*.55+math.exp(-l2*.18)*.5)*ph[2]+hy);T*=e
                if T<.01:break
            A=1-T;o[r,c,0]=A
            if A>1e-3:o[r,c,1]=a0/A;o[r,c,2]=a1/A;o[r,c,3]=a2/A
    return o
W,H=4096,1024;o=ciz(V,S,W,H,72)
# örtmesiz yerlere komşu aydınlık yayılır ki kenarlar kararmasın
# yüksekte ince tüy bulutlar
yy,xx=np.mgrid[0:H,0:W];el=((yy+.5)/H)**(1/.6)*np.pi/2;az=(xx+.5)/W*2*np.pi;t=7./np.tan(np.maximum(el,.03));ux=np.sin(az)*t;uz=np.cos(az)*t
from scipy.ndimage import map_coordinates as mc
q=lambda a,s1,s2:mc(a,[(uz*.92+ux*.4)*s1%G,(ux*.92-uz*.4)*s2%G],order=1,mode='grid-wrap')
ti=np.clip(q(orta[5],9,2.2)*.5+q(ince[9],9,2.)*.22+q(b,2,2)*.5-.25,0,1)*.42*np.clip((el-.12)/.25,0,1)
a0=o[...,0];A=a0+(1-a0)*ti
for i in(1,2,3):o[...,i]=np.where(A>1e-3,(o[...,i]*a0+(1-a0)*ti*.95)/np.maximum(A,1e-3),0)
o[...,0]=A*np.clip((el-.035)/.10,0,1)
a=o[...,:1];w=gf(a,(5,5,0),mode=('nearest','wrap','nearest'))+1e-4;y=gf(o[...,1:]*a,(5,5,0),mode=('nearest','wrap','nearest'))/w;o[...,1:]=np.where(a>.05,o[...,1:],y)
print(o.max((0,1)),o[...,0].mean(),[np.percentile(o[...,i][a[...,0]>.3],[5,50,95]) for i in(1,2,3)])
o=np.clip(np.concatenate([a,o[...,1:]*.8],-1),0,1);u=(o[::-1]*255+.5).astype('u1')
p=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Assets/Resources/Doku/bulut.png');Image.fromarray(u).save(p)
f=lambda i,g:(np.array(g)*(1-o[::-1,:,:1])+o[::-1,:,:1]*o[::-1,:,i:i+1]*1.15).clip(0,1)
Image.fromarray((np.vstack([f(1,(.35,.55,.85)),f(2,(.75,.55,.45))])*255).astype('u1')).resize((2048,1024)).save('/tmp/w/bl.jpg')
