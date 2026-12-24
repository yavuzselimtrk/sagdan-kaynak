"""Yaprak paftası, 2x2: geniş yapraklı dal, iğne yapraklı dal, ot öbeği, sık çalı. RGB = aydınlık/ton, A = örtme."""
import numpy as np,os,math
from PIL import Image,ImageDraw,ImageFilter
rng=np.random.default_rng(12);S=2048
def yap(d,x,y,a,l,w,v,sr):
    n=7;p=[];q=[]
    for i in range(n+1):
        t=i/n;g=math.sin(math.pi*t**.8)*w;cx=x+math.cos(a)*l*t;cy=y+math.sin(a)*l*t;p.append((cx-math.sin(a)*g,cy+math.cos(a)*g));q.append((cx+math.sin(a)*g,cy-math.cos(a)*g))
    m=[(x+math.cos(a)*l*i/n,y+math.sin(a)*l*i/n) for i in range(n+1)];r=lambda k:tuple(int(min(255,c*v*k)) for c in sr)+(255,)
    d.polygon(p+m[::-1],fill=r(1.));d.polygon(q+m[::-1],fill=r(.82));d.line(m,fill=r(1.25),width=2)
def ton():
    v=.86+.2*rng.random();s=rng.random();return (v*(188+34*s),v*222,v*(158-22*s))
def dal(ig=False,cali=False):
    im=Image.new('RGBA',(S,S),(110,115,80,0));d=ImageDraw.Draw(im);c=S/2;uc=[]
    for k in range(26 if cali else 17):
        a=rng.random()*6.28;x,y=c+rng.normal()*60,c+rng.normal()*60;L=(.62+.3*rng.random())*c
        for s in range(12):
            nx,ny=x+math.cos(a)*L/12,y+math.sin(a)*L/12;d.line([x,y,nx,ny],fill=(92,78,60,255),width=max(2,10-s));x,y=nx,ny;a+=rng.normal()*.16;uc.append((x,y,a,s/12))
    rng.shuffle(uc);T=[]
    for x,y,a,t in uc:
        for k in range(int(26 if ig else 15 if cali else 11)):T.append((x+rng.normal()*(26 if ig else 46),y+rng.normal()*(26 if ig else 46),a+rng.normal()*(.75 if ig else 1.3),t))
    n=len(T)
    for i,(x,y,a,t) in enumerate(T):
        if math.hypot(x-c,y-c)>c*.9:continue
        v=.42+.58*(i/n)*(.7+.3*rng.random())
        if ig:d.line([x,y,x+math.cos(a)*78,y+math.sin(a)*78],fill=tuple(int(q*v) for q in ton())+(255,),width=6)
        else:
            l=(62 if cali else 105)*(.7+.6*rng.random());yap(d,x,y,a,l,l*.27,v,ton())
    return im
def ot():
    im=Image.new('RGBA',(S,S),(120,120,80,0));d=ImageDraw.Draw(im)
    for k in range(330):
        x=S/2+rng.normal()*S*.17;h=S*(.35+.6*rng.random())*math.exp(-((x-S/2)/(S*.42))**2);b=(x-S/2)*.5+rng.normal()*170;w=9+rng.random()*9;v=.45+.55*k/330;L=[];R=[]
        for i in range(9):
            t=i/8;cx=min(max(x+b*t*t,30),S-30);cy=S-h*t;g=w*(1-t)+1;L.append((cx-g,cy));R.append((cx+g,cy))
        r=ton();
        if rng.random()<.25:r=(232,214,158)
        d.polygon(L+R[::-1],fill=tuple(int(q*v) for q in r)+(255,))
    return im
o=Image.new('RGBA',(2048,2048));
for i,im in enumerate([dal(),dal(ig=True),ot(),dal(cali=True)]):
    a=np.asarray(im).astype('f4');m=a[...,3:]/255;im8=a[...,:3]*m;
    # renkli kısmı saydam yere yay
    k=np.asarray(Image.fromarray(im8.astype('u1')).resize((64,64),1).resize((S,S),2)).astype('f4');w=np.asarray(Image.fromarray((m[...,0]*255).astype('u1')).resize((64,64),1).resize((S,S),2)).astype('f4')[...,None]/255+.02
    a[...,:3]=im8+(1-m)*np.clip(k/w,0,255);o.paste(Image.fromarray(a.astype('u1')).resize((1024,1024),Image.LANCZOS),((i%2)*1024,(i//2)*1024))
# saydam bölgeye yaprak rengi doldur: mip düzeylerinde kenarda siyah/beyaz saçak kalmasın
from scipy import ndimage as nd
q=np.array(o).astype('f4')
for y in(0,1):
    for x in(0,1):
        c=np.s_[y*1024:(y+1)*1024,x*1024:(x+1)*1024];p=q[c];w=(p[...,3]>150).astype('f4');B=nd.gaussian_filter(w,6);F=np.stack([nd.gaussian_filter(p[...,k]*w,6)/np.maximum(B,1e-3) for k in range(3)],-1);F=np.where(B[...,None]>.02,F,p[w>0][:,:3].mean(0));p[...,:3]=np.where(w[...,None]>0,p[...,:3],F);q[c]=p
o=Image.fromarray(np.clip(q,0,255).astype('u1'))
o.save(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Assets/Resources/Doku/yaprak.png'))
z=Image.new('RGBA',o.size,(60,90,140,255));z.alpha_composite(o);z.convert('RGB').resize((1024,1024)).save('/tmp/w/yp.jpg')
