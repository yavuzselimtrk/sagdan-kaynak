"""Yüzey dokularını üretir (hepsi kendini tekrar eder, dış kaynak yok).
Kanal: R,G = eğim (normal x,y), B = parlaklık çarpanı (0,5 = değişmez), A = girinti/pürüz.
Çıktı: Assets/Resources/Doku/yuzey.png, 2 sütun x 4 satır, her kare 1024."""
import numpy as np,os
from PIL import Image,ImageDraw
from scipy.spatial import cKDTree
from scipy.ndimage import gaussian_filter as gf
N=1024;rng=np.random.default_rng(34)
fy,fx=np.meshgrid(np.fft.fftfreq(N)*N,np.fft.rfftfreq(N)*N,indexing='ij')
def bant(lo,hi,us=1.,sx=1.,sy=1.):
    """Frekansı lo..hi arası, tekrar eden gürültü; 0 ortalama, 1 sapma."""
    f=np.hypot(fx*sx,fy*sy);g=np.where((f>=lo)&(f<=hi),1/np.maximum(f,1)**us,0)
    a=np.fft.irfft2(np.fft.rfft2(rng.standard_normal((N,N)))*g,(N,N));return ((a-a.mean())/a.std()).astype('f4')
def hucre(n):
    """Tekrar eden hücre deseni: en yakın iki uzaklık ve hücre no."""
    p=rng.random((n,2))*N;t=cKDTree(p,boxsize=N);y,x=np.mgrid[0:N,0:N];d,i=t.query(np.c_[x.ravel()+.5,y.ravel()+.5]%N,k=2,workers=-1)
    return d[:,0].reshape(N,N).astype('f4'),d[:,1].reshape(N,N).astype('f4'),i[:,0].reshape(N,N)
def paket(h,alb,pur,guc):
    dx=(np.roll(h,-1,1)-np.roll(h,1,1))*guc;dy=(np.roll(h,-1,0)-np.roll(h,1,0))*guc;k=1/np.sqrt(1+dx*dx+dy*dy)
    # satırlar yukarıdan aşağı yazılır; v yukarı baktığı için y ters
    return (np.dstack([.5-.5*dx*k,.5+.5*dy*k,alb,pur]).clip(0,1)*255+.5).astype('u1')
def catlak(kalin,ad,uz):
    im=Image.new('L',(N,N),0);d=ImageDraw.Draw(im)
    for _ in range(ad):
        x,y=rng.random(2)*N;a=rng.random()*6.28
        for _ in range(uz):
            a+=rng.normal()*.45;x2,y2=x+np.cos(a)*9,y+np.sin(a)*9
            for ox in(-N,0,N):
                for oy in(-N,0,N):d.line([x+ox,y+oy,x2+ox,y2+oy],fill=255,width=kalin)
            x,y=x2,y2
    return gf(np.asarray(im,'f4')/255,.7,mode='wrap')
def asfalt():
    d1,d2,i=hucre(26000);u=((d2-d1)/4).clip(0,1);r=rng.random(26000)[i];tas=u*(.35+.65*r);d1,d2,i=hucre(90000);ince=((d2-d1)/2.4).clip(0,1)*rng.random(90000)[i]
    h=.7*tas+.35*ince;c=catlak(2,7,38);h-=c*1.2;alb=.5+.17*(r-.5)*u+.13*(ince-.4)+.1*(tas-.4)+.035*bant(2,18,1)-.3*c
    return paket(h,alb,.55+.35*(1-tas)+.05*bant(3,30),1.1)
def beton():
    h=.25*bant(40,400,.7)+.35*bant(4,40,1.1);p1,p2,_=hucre(420);cuk=(1-p1/ (3+5*rng.random(420)[_])).clip(0,1);h-=2.2*cuk;akma=bant(6,140,.9,1,12.);kal=np.abs(((np.arange(N)/N*2)%1)-.5);dik=np.exp(-((.5-kal)/.004)**2)[:,None]
    alb=.5+.05*bant(2,14,1.1)+.035*bant(30,300,.6)-.055*np.maximum(akma,0)-.22*cuk-.12*dik;return paket(h-1.5*dik,alb,.6+.1*bant(3,40),.45)
def toprak():
    # kısa çim: yönlü ince çizgiler, arada kuru toprak
    im=Image.new('F',(N,N),0);y=np.zeros((N,N),'f4');can=Image.new('L',(N,N),40);d=ImageDraw.Draw(can)
    for k in range(52000):
        x,yy=rng.random(2)*N;a=rng.random()*6.28;l=6+rng.random()*15;v=int(45+170*(k/52000)*(.5+.5*rng.random()));e=(x+np.cos(a)*l,yy+np.sin(a)*l)
        for ox in((0,-N) if x>N-30 else (0,N) if x<30 else(0,)):
            for oy in((0,-N) if yy>N-30 else (0,N) if yy<30 else(0,)):d.line([x+ox,yy+oy,e[0]+ox,e[1]+oy],fill=v,width=1+(k%3==0))
    g=gf(np.asarray(can,'f4')/255,.6,mode='wrap');ac=(bant(2,16,1.3)*.5+.35).clip(0,1);t=.5+.1*bant(8,300,.8);h=g*3*(1-.6*ac)+.3*bant(10,200,.8)*ac
    return paket(h,(.28+.62*g)*(1-ac)+t*ac+.03*bant(2,10),ac,.55)
def siva():
    h=.5*bant(60,420,.4)+.4*bant(8,60,1);akma=bant(5,90,1,1,14.);alb=.5+.03*bant(2,12,1.2)+.02*bant(60,400,.4)-.035*np.maximum(akma-.3,0);return paket(h,alb,.7+.05*bant(4,40),.28)
def tas():
    h=np.zeros((N,N),'f4');ton=np.zeros((N,N),'f4');s=8;H=N//s
    for q in range(s):
        x=int(rng.random()*200);k=[];top=0
        while top<N-120:w=int(110+rng.random()*110);k.append(w);top+=w
        k[-1]+=N-top
        for w in k:
            yy,xx=np.mgrid[0:H,0:w];e=np.minimum(np.minimum(xx,w-1-xx),np.minimum(yy,H-1-yy)).astype('f4');b=1-np.exp(-e/4.);ix=(x+np.arange(w))%N;h[np.ix_(np.arange(q*H,q*H+H),ix)]=b*(3+rng.random());ton[np.ix_(np.arange(q*H,q*H+H),ix)]=(b-.75)*.35+(rng.random()-.5)*.17;x+=w
    return paket(h+.35*bant(20,300,.7)+.4*bant(4,30,1),.5+ton+.05*bant(3,30,1)+.03*bant(40,300,.5),.7+.1*bant(4,60),.5)
def dalga():
    # yönlü dalga toplamı: rüzgâr x ekseninde
    f=np.hypot(fx,fy)+1e-6;yon=(np.abs(fx)/f)**2*.8+.2;g=np.where((f>2)&(f<220),f**-1.75*yon,0);a=np.fft.irfft2(np.fft.rfft2(rng.standard_normal((N,N)))*g,(N,N));a/=a.std();h=a+.35*np.maximum(a,0)**2
    dx=(np.roll(h,-1,1)-np.roll(h,1,1));return paket(h,.5+.16*h,.5+.2*bant(2,20,1),.5/dx.std()*.42)
def kiremit():
    s=16;yy,xx=np.mgrid[0:N,0:N]/(N/s);k=np.floor(yy);tx=xx%1;ty=yy%1;ro=rng.random((s,s))[k.astype(int),np.floor(xx).astype(int)];h=np.sqrt((.25-(tx-.5)**2).clip(0))*2+ty*.8;ar=(tx<.07)|(tx>.93);alt=ty<.1
    return paket(gf(h.astype('f4'),1,mode='wrap')*9,.5+.25*(ro-.5)-.22*ar-.2*alt+.05*bant(4,60,.9),.7+0*ty,.35)
def dukkan():
    """Dükkân tabelaları: 2 sütun x 8 satır; uydurma ve genel adlar."""
    from PIL import ImageFont
    ad=['MARKET','ECZANE','FIRIN','BERBER','KAFE','KEBAP SALONU','MANAV','KIRTASİYE','PASTANE','OTO YIKAMA','LOKANTA','KUAFÖR','ELEKTRİK','ÇİÇEKÇİ','TERZİ','BÜFE']
    rk=['#b3181f','#0f7a43','#7a4a1e','#1f3f7a','#2c2c30','#a8301c','#2f7d32','#1c5fa8','#8c2f5a','#123a5c','#b86a12','#27272b','#d0a514','#2e6b4f','#4a4a52','#c21f2b']
    im=Image.new('RGBA',(N,N));d=ImageDraw.Draw(im);yol=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Assets/Resources/Yazi/Overpass-Kalin.ttf')
    for i,(a,r) in enumerate(zip(ad,rk)):
        x,y=i%2*512,i//2*128;d.rectangle([x,y,x+511,y+127],fill=r);d.rectangle([x+5,y+5,x+506,y+122],outline=(255,255,255,120),width=3);b=84
        while True:
            t=ImageFont.truetype(yol,b);q=d.textbbox((0,0),a,font=t)
            if q[2]-q[0]<450:break
            b-=4
        d.text((x+256-(q[0]+q[2])/2,y+64-(q[1]+q[3])/2),a,font=t,fill=(24,24,26) if i==12 else (250,248,240))
    im.putalpha(255);return np.asarray(im)
k=[asfalt,beton,toprak,siva,tas,dalga,kiremit,dukkan]
if __name__=='__main__':
    o=np.zeros((4*N,2*N,4),'u1');o[...]=(128,128,128,180)
    for i,f in enumerate(k):o[i//2*N:(i//2+1)*N,i%2*N:(i%2+1)*N]=f()
    p=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Assets/Resources/Doku/yuzey.png');Image.fromarray(o).save(p)
    Image.fromarray(np.dstack([o[...,2]]*3)).resize((1024,2048)).save('/tmp/w/yz.jpg')
