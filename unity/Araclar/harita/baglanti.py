"""Bağlantı yolları: veri2.py çıktısındaki yan yolları temizler, gerçek katılım ve çıkışları ayrı dosyaya yazar.
  python3 baglanti.py GİRDİ_KLASÖRÜ ÇIKTI_KLASÖRÜ
Girdi veri2.py'nin ham rota.bytes + cevre.bytes çıktısıdır (işlenmiş dosyaya ikinci kez uygulanmaz).
 - ana yolun ve karşı yönün üstünden aynı kotta geçen yan yol parçaları kesilir (yola taşan duvarların nedeni)
 - parçalara bölünmüş yollar birleştirilir, yumuşatılır, uçlarına komşu nokta eklenerek yeniden bölünür
 - baglanti.bytes: ana yola katılan/ayrılan kollar ve üstünde araç yürüyen çevre yolları
"""
import struct,sys,collections,numpy as np
G,C=sys.argv[1],sys.argv[2]
L1,LA,LT=60,110,50      # katılım: yanaşma, hızlanma, daralma (Baglanti.cs ile aynı)
E1,EA,ET=50,80,40       # çıkış: ayrılma, yavaşlama, genişleme
b=open(G+'/rota.bytes','rb').read();Tot,NS,TOP=struct.unpack_from('<iif',b,0);TUR=Tot*40.
o=12+NS*8;ko=np.frombuffer(b,'<i2',NS,o)/10.;o+=NS*2+NS*20+NS*2;tur,ser,bay=(np.frombuffer(b,'u1',NS,o+NS*i) for i in range(3))
# --- yol kenarları: Rota.cs ile aynı ---
YUM=lambda a,k:sum(np.roll(a,j) for j in range(-k,k+1))/(2*k+1)
mb=bay&1>0;hs=np.where(ser>=4,-7.1,-3.75);hg=np.where(ser==2,np.where(tur==2,4.35,6.2),np.where(tur==3,7.45,np.where(tur==2,8.2,9.95)))
kr=np.where(ko>0,np.maximum(ko,np.where(mb,25.8,np.where(ser>=4,17.2,14.2))),0);kr=np.where(tur==3,10.9,np.where(tur==4,15.6,np.where(tur==5,25.5,np.where(tur==2,0,kr))))
sol=YUM(hs,7);sag=YUM(hg,7);ks=kr.copy()
for i in np.flatnonzero(ks==0):
    for j in range(1,16):
        a=max(kr[i-j],kr[(i+j)%NS])
        if a>0:ks[i]=a;break
karsi=np.where(kr>0,YUM(ks,7),0);kh=np.where(tur==3,5.6,7.4)
# --- çevre dosyasını oku ---
c=open(G+'/cevre.bytes','rb').read();y=0;BINA=[];R=[]
for q in range(Tot):
    n,=struct.unpack_from('<H',c,y);y+=2;B=[]
    for i in range(n):
        y0=y;v=c[y+1];V=np.frombuffer(c,'<i2',v*2,y+5).reshape(-1,2)/10.;y+=5+v*4;y+=1+c[y]*3;B.append((c[y0:y],V+[q*40,0]))
    BINA.append(B);n,=struct.unpack_from('<H',c,y);y+=2
    for i in range(n):
        k,w,t,m=c[y:y+4];y+=4;P=[]
        for j in range(m):a,x,h,e=struct.unpack_from('<hhhB',c,y);y+=7;P.append((q*40+a/10,x/10,h/10,e))
        R.append((k,w/10,t,P))
# --- parçaları zincirle ---
bas=collections.defaultdict(list)
for i,r in enumerate(R):bas[r[0],round(r[3][0][0]/3),round(r[3][0][1]/3)].append(i)
kul=set();sonra={}
for i,(k,w,t,P) in enumerate(R):
    s,x=P[-1][:2]
    for a in(-1,0,1):
        for d in(-1,0,1):
            for j in bas.get((k,round(s/3)+a,round(x/3)+d),()):
                q=R[j][3][0]
                if i not in sonra and j not in kul and j!=i and abs(q[0]-s)<1.6 and abs(q[1]-x)<1.6 and R[j][2]==t and R[j][1]==w:sonra[i]=j;kul.add(j)
def orn(P,ad):
    u=np.r_[0,np.cumsum(np.hypot(*np.diff(P[:,:2],axis=0).T))];k=np.r_[True,np.diff(u)>.05];P=P[k];u=u[k]
    if len(u)<2:return None
    n=max(2,int(round(u[-1]/ad))+1);v=np.linspace(0,u[-1],n);return np.c_[[np.interp(v,u,P[:,j]) for j in range(4)]].T
def yumus(P,sg):
    n=len(P);r=int(3*sg)
    if n<4:return P
    g=np.exp(-.5*(np.arange(-r,r+1)/sg)**2);g/=g.sum();Q=P.copy()
    for j in range(3):
        a=P[:,j];e=np.r_[2*a[0]-a[min(r,n-1):0:-1] if n>r else np.full(r,a[0]),a,2*a[-1]-a[-2:-r-2:-1] if n>r else np.full(r,a[-1])];Q[:,j]=np.convolve(e,g,'valid')
    return Q
Z=[]
for i in range(len(R)):
    if i in kul:continue
    P=list(R[i][3]);j=i;g={i}
    while j in sonra and sonra[j] not in g:j=sonra[j];g.add(j);P+=R[j][3][1:]
    P=orn(np.array(P,float),4.)
    if P is None:continue
    P[:,3]=P[:,3]>.5;Z.append(dict(k=R[i][0],w=R[i][1],t=R[i][2],p=yumus(P,1.6)))
print('koşu',len(R),'zincir',len(Z))
I=lambda s:np.floor(np.asarray(s)/10).astype(int)%NS
def bolge(tip,sn):return (sn,sn+L1+LA+LT) if tip==0 else (sn-E1-EA-ET,sn)
def uygun(tip,sn):
    a,e=bolge(tip,sn)
    if a<150 or e>TUR-150:return False
    i=np.arange(int((a-80)//10),int((e+80)//10)+1);return (tur[i]<2).all() and len(set((ser[i]==2).tolist()))==1
XN=lambda s:float(sag[I(s)])+2.95      # burun: kolun ekseni yol kenarından bu kadar dışarıda
# --- katılım ve çıkış adayları ---
ucl=collections.defaultdict(list)
for n,z in enumerate(Z):
    for uc in(0,-1):ucl[round(z['p'][uc][0]/8),round(z['p'][uc][1]/8)].append((n,uc))
def uzat(P,n):
    """Kolun geldiği yolu geriye doğru sürdür."""
    kull={n}
    while np.hypot(*np.diff(P[:,:2],axis=0).T).sum()<330:
        s,x,h,_=P[0];d=P[min(3,len(P)-1),:2]-P[0,:2];en=None
        for a in(-1,0,1):
            for e in(-1,0,1):
                for m,uc in ucl.get((round(s/8)+a,round(x/8)+e),()):
                    if m in kull or uc==0 and Z[m]['t']:continue
                    q=Z[m]['p'] if uc==-1 else Z[m]['p'][::-1]
                    if len(q)<4 or np.hypot(q[-1,0]-s,q[-1,1]-x)>5 or abs(q[-1,2]-h)>2:continue
                    f=P[0,:2]-q[-4,:2];cs=f@d/(np.hypot(*f)*np.hypot(*d)+1e-6)
                    if cs>.3 and(en is None or cs>en[0]):en=(cs,m,q)
        if en is None:break
        kull.add(en[1]);P=np.r_[en[2][:-1],P]
    return P
ad=[]
for n,z in enumerate(Z):
    for yon in((1,) if z['t'] else (1,-1)):
        for tip in(0,1):
            # tip 1 (çıkış) ters çevrilir: hep dışarıdan yola doğru bakılır
            q=z['p'][::yon] if tip==0 else z['p'][::-yon]
            if len(q)<4 or not -3<q[-1,1]<13.6 or abs(q[-1,2])>3.5:continue
            xn=XN(q[-1,0]);dis=np.flatnonzero(q[:,1]>=xn+.2)
            if not len(dis) or dis[-1]<2 or dis[-1]>=len(q)-1:continue
            m=dis[-1];u=(q[m,1]-xn)/max(q[m,1]-q[m+1,1],1e-3);sc=q[m,0]+(q[m+1,0]-q[m,0])*min(u,1);P=q[:m+1]
            yn=1 if tip==0 else -1
            # yaklaşma yönü: katılan araç ileri, çıkan araç ileri gitmeli
            ds=(P[-1,0]-P[max(0,m-5),0])*yn
            if ds<-6:continue
            P=uzat(P,n)
            # son 26 metre: dik gelen kol da yola teğet dönsün
            u=np.r_[0,np.cumsum(np.hypot(*np.diff(P[:,:2],axis=0).T))];k=int(np.searchsorted(u,u[-1]-26));k=max(1,min(k,len(P)-2));Q=P[k];tq=P[k,:2]-P[max(0,k-2),:2];tq=tq/(np.hypot(*tq)+1e-6)
            dik=abs(tq[1]);sn=sc+yn*(4+26*dik);xn=XN(sn);eg=.10+.05*dik
            D=np.hypot(sn-Q[0],xn-Q[1]);tn=np.array([yn,-eg]);tn/=np.hypot(*tn);v=np.linspace(0,1,max(4,int(D/4)))[1:,None]
            h00=2*v**3-3*v**2+1;h10=v**3-2*v**2+v;h01=-2*v**3+3*v**2;h11=v**3-v**2;e=h00*Q[:2]+h10*tq*D+h01*np.array([sn,xn])+h11*tn*D
            P=np.r_[P[:k+1],np.c_[e,np.full(len(e),Q[2]),np.full(len(e),P[-1,3])]]
            if (e[:-1,1]<xn-.05).any():continue
            P=orn(P,6.);u=np.r_[0,np.cumsum(np.hypot(*np.diff(P[:,:2],axis=0).T))];u=u[-1]-u;kes=u<=320;P=P[kes];u=u[kes]
            if u[0]<34 or P[:,1].max()<xn+4:continue
            ic=(P[:,1]<sag[I(P[:,0])]+2.9)&(u>8)
            if ic.any():
                a=np.flatnonzero(ic)[-1]
                if u[a]<60:P[:,1]=np.maximum(P[:,1],sag[I(P[:,0])]+2.95)
                else:P=P[a+1:];u=u[a+1:]
            t=np.clip(u/70,0,1);P[:,2]*=t*t*(3-2*t);P[-1,2]=0
            if abs(np.diff(P[:,2])/6).max()>.16:P=np.c_[P[:,:2],yumus(P,4)[:,2]*np.clip(u/30,0,1),P[:,3]]
            if uygun(tip,sn):ad.append((0 if z['k']==5 else 1 if z['t'] else 2,-min(u[0],200),tip,sn,xn,P,eg))
ad.sort(key=lambda a:a[:4]);sec=[]
for a in ad:
    l,r=bolge(a[2],a[3])
    if all(r+15<bolge(q[2],q[3])[0] or l-15>bolge(q[2],q[3])[1] for q in sec):sec.append(a)
sec.sort(key=lambda a:a[3]);print('aday',len(ad),collections.Counter(a[2] for a in ad),'seçilen',len(sec),collections.Counter(a[2] for a in sec))
print('10 km başına',np.histogram([a[3]/1000 for a in sec],18,(0,180))[0])
# --- kolun geçtiği yol genişler ---
genis=sag.copy()
for a in sec:
    l,r=bolge(a[2],a[3]);i=np.arange(int(l//10),int(r//10)+2)%NS;genis[i]=np.maximum(genis[i],a[4]+2.4)
Kp=[(a[5],a[4]) for a in sec]
from collections import defaultdict
kolk=defaultdict(list)
for n,(P,_) in enumerate(Kp):
    for p in P:kolk[int(p[0]//40)].append((n,p[0],p[1],p[2]))
def kolda(s,x,h,r):
    q=int(s//40)
    for d in(-1,0,1):
        for _,a,e,f in kolk.get(q+d,()):
            if (a-s)**2+(e-x)**2<r*r and abs(f-h)<3.2:return True
    return False
# --- yolun kendi yanından geçtiği yerler (halka kavşak) ---
kap=np.frombuffer(b,'<f4',NS,12)/10;kot=np.frombuffer(b,'<f4',NS,12+NS*4)
yn_=np.r_[0,np.cumsum(kap[:-1]*10)];yx=np.r_[0,np.cumsum(np.sin(yn_[:-1]+kap[:-1]*5)*10)];yz=np.r_[0,np.cumsum(np.cos(yn_[:-1]+kap[:-1]*5)*10)]
uz=np.r_[-80:-14,15:79]           # yolun 150-800 m ilerisi ve gerisi: aynı anda çizilen öteki geçiş
def oteki(P):
    """Nokta, yolun yakındaki başka bir geçişinin (ya da onun karşı yönünün) üstüne aynı kotta düşüyor mu?"""
    q=np.floor(P[:,0]/10).astype(int);e=P[:,0]-q*10;i=q%NS;f=yn_[i]+kap[i]*e;wx=yx[i]+np.sin(f)*e+np.cos(f)*P[:,1];wz=yz[i]+np.cos(f)*e-np.sin(f)*P[:,1]
    j=q[:,None]+uz;gec=(j>=0)&(j<NS);j=j.clip(0,NS-1);dx=wx[:,None]-yx[j];dz=wz[:,None]-yz[j];g=yn_[j];ile=dx*np.sin(g)+dz*np.cos(g);yan=dx*np.cos(g)-dz*np.sin(g)
    K=np.where(karsi[j]>0,-karsi[j]-9,sol[j]-3);return (gec&(np.abs(ile)<8)&(yan>K)&(yan<sag[j]+4)&(np.abs(kot[i][:,None]+P[:,2:3]-kot[j])<5.5)).any(1)
# --- yan yolları kes ---
def yasak(P,yr,hep=False):
    # yr: yolun kaldırım ya da banket dahil yarı genişliği
    i=I(P[:,0]);s,x,h=P[:,0],P[:,1],P[:,2];ana=(x>sol[i]-.9-yr)&(x<genis[i]+.8+yr);K=karsi[i];kv=K>0;kx=-K
    kar=kv&(x>kx-kh[i]-2.3-yr)&(x<kx+kh[i]+.6+yr);dar=kv&(mb[i]|(sol[i]-(kx+kh[i])<7));ara=dar&(x>kx-kh[i]-2.3-yr)&(x<genis[i]+.8+yr)
    if hep:return ana|kar|ara
    return (ana|kar|ara)&np.where(tur[i]==2,(h>-1.5)&(h<8),(h>-1.5)&(h<5.2))
ter=np.frombuffer(b,'<i2',NS*10,12+NS*10).reshape(NS,10)/10.;suM=np.frombuffer(b,'<i2',NS,12+NS*30);XT=np.array([-180,-110,-65,-38,-16,16,38,65,110,180.])
ara=np.where(suM[:,None]>>np.arange(10)&1,np.minimum(ter,-kot[:,None]-1.6),ter)
def yer(P):
    """Zeminin yola göre yüksekliği: Rota.cs Harita.Yer ile aynı."""
    def bir(i,x):
        i%=NS
        if tur[i]==0:
            l=-karsi[i]-kh[i]-2 if karsi[i]>0 else sol[i]-.7;g=sag[i]+.7
            if l<x<g:return 0.
            kl=[k for k in range(5) if XT[k]<=l-4] if x<=l else [k for k in range(5,10) if XT[k]>=g+4]
            X=[XT[k] for k in kl];H=[ara[i,k] for k in kl]
            return float(np.interp(x,X+[l],H+[0.])) if x<=l else float(np.interp(x,[g]+X,[0.]+H))
        return float(np.interp(x,XT,ara[i]))
    o=[]
    for s_,x in P[:,:2]:
        i=int(s_//10);t=s_/10-i;o.append(bir(i,x)*(1-t)+bir(i+1,x)*t)
    return np.array(o)
gecis=np.zeros(NS,bool)
for j in(-2,-1,0,1):gecis|=np.roll(tur,-j)!=np.roll(tur,-j-1)
def kaldir(P,y_):
    """Yolun üstünden alçak geçen üst geçidi kesmek yerine %6 eğimle yükselt."""
    d=np.flatnonzero(np.diff(np.r_[0,y_.astype(int),0]));u=np.r_[0,np.cumsum(np.hypot(*np.diff(P[:,:2],axis=0).T))];ek=np.zeros(len(P))
    for a,e in zip(d[::2],d[1::2]):
        if a>0 and e<len(P) and P[a:e,2].min()>=2.6 and (tur[I(P[a:e,0])]<2).all():
            g=5.6-P[a:e,2].min();ek=np.maximum(ek,g-.06*np.maximum(np.maximum(u[a]-u,u-u[e-1]),0))
        # viyadüğün altından geçen yol: yol tablasına değmesin diye alçalt
        elif a>0 and e<len(P) and P[a:e,2].max()<2.6 and max(P[a-1,2],P[e,2])<1.5 and (tur[I(P[a:e,0])]==1).all() and yer(P[a:e]).max()<-6.6:
            g=P[a:e,2].max()+6.6;P=P.copy();P[:,2]=np.maximum(np.minimum(P[:,2],yer(P)+.1),P[:,2]-np.maximum(g-.07*np.maximum(np.maximum(u[a]-u,u-u[e-1]),0),0))
            kaldir.alt+=1
    if ek.max()>0:P=P.copy();P[:,2]+=ek
    return P,True
kaldir.alt=0
yeni=[];kesik=0;atik=0;yuks=0;otek=0
for z in Z:
    P=z['p'];yr_=z['w']/2+(1.9 if 2<=z['k']!=5 else .8);y_=yasak(P,yr_);P,yk_=kaldir(P,y_)
    yuks+=(P[:,2]>z['p'][:,2]+.01).any();y_=yasak(P,yr_)
    kd=np.array([kolda(*p[:3],3.6) for p in P]);ot=oteki(P);otek+=ot.sum();ok=~(y_|kd|ot);kesik+=(~ok).sum()
    # ucu yolun üstünde havada kalan parça, yolun dışına çıkana dek atılır
    ust=yasak(P,yr_,True);uclar=[np.array([[Z[m]['p'][c_][:3]] for m,c_ in ucl.get((round(P[c][0]/8)+i,round(P[c][1]/8)+j),()) if Z[m] is not z]) for c in(0,-1) for i in(-1,0,1) for j in(-1,0,1)]
    bagli=[any(len(A) and (np.abs(A[:,0]-P[c][:3])<[5,5,1.5]).all(1).any() for A in uclar[9*n:9*n+9]) for n,c in((0,0),(1,-1))]
    for ters in(0,1):
        o_,u_,b_=(ok[::-1],ust[::-1],bagli[1]) if ters else (ok,ust,bagli[0])
        for j in range(len(o_)):
            if o_[j] and u_[j] and (not b_ if j==0 else not o_[j-1]):o_[j]=False
    d=np.flatnonzero(np.diff(np.r_[0,ok.astype(int),0]))
    for a,e in zip(d[::2],d[1::2]):
        Q=P[a:e]
        if e-a<4:continue
        # ana yol yüzünden kesilen uç: önüne yol sonu engeli konur; kısa artıklar atılır
        sb,ss=a>0 and ust[a-1] and not kd[a-1],e<len(P) and ust[e] and not kd[e];boy=(e-a-1)*4
        if boy<(90 if sb and ss else 55 if sb or ss else 0):atik+=1;continue
        yeni.append(dict(z,uc=(sb,ss),tam=Q,ust=ust[a:e]))
# --- havada biten uçlar: bağlı olmayan uç en çok %16 eğimle zemine iner, inemiyorsa parça kalkar ---
def izgara():
    g=defaultdict(list)
    for n,z in enumerate(yeni):
        if z is not None:
            for q in z['tam']:g[int(q[0]//20)].append((n,q[0],q[1],q[2],z['w']))
    for a in sec:
        for q in a[5]:g[int(q[0]//20)].append((-1,q[0],q[1],q[2],5.))
    return g
def bos_uc(g,n,q,w):
    return not any(m!=n and abs(h-q[2])<1.6 and (a-q[0])**2+(x-q[1])**2<(w/2+v/2+3)**2 for d in(-1,0,1) for m,a,x,h,v in g.get(int(q[0]//20)+d,()))
inen=silinen=0
for tur_ in range(12):
    g=izgara();deg=0
    for n,z in enumerate(yeni):
        if z is None:continue
        for ters in(0,1):
            Q=z['tam'][::-1] if ters else z['tam'];US=z['ust'][::-1] if ters else z['ust'];q=Q[0]
            if q[2]-yer(Q[:1])[0]<1.4 or not bos_uc(g,n,q,z['w']):continue
            deg+=1;u=np.r_[0,np.cumsum(np.hypot(*np.diff(Q[:,:2],axis=0).T))];Y=yer(Q);k=np.flatnonzero(US);k=k[0] if len(k) else len(Q);t=Y[0]+.1;eg=.08
            if k<len(Q) and Q[k,2]>t+eg*u[k]:eg=(Q[k,2]-t)/max(u[k],.1)
            if k==len(Q) and u[-1]<40 and Q[-1,2]>t+.16*u[-1] or eg>.16:
                # yolun üstünden geçip hemen biten tabla: tümüyle kalkar
                yeni[n]=None;silinen+=1;break
            Q=Q.copy();Q[:k,2]=np.minimum(Q[:k,2],np.maximum(t+eg*u[:k],Y[:k]+.1))
            z['tam']=Q[::-1] if ters else Q;inen+=1
    if not deg:break
yeni=[z for z in yeni if z is not None]
# köprüden iner inmez dikine düşen yol: iniş %9 eğimli dolguya çevrilir, uçlar yerinde kalır
for z in yeni:
    Q=z['tam'].copy();d_=np.hypot(*np.diff(Q[:,:2],axis=0).T);u=np.r_[0,np.cumsum(d_)];h=Q[:,2].copy()
    kb=np.convolve(Q[:,3]>.5,np.ones(41),'same')[:len(Q)]>0 if len(Q)>41 else np.full(len(Q),(Q[:,3]>.5).any())
    if not kb.any():continue
    for j in range(1,len(h)):
        if kb[j]:h[j]=max(h[j],h[j-1]-.09*d_[j-1])
    for j in range(len(h)-2,-1,-1):
        if kb[j]:h[j]=max(h[j],h[j+1]-.09*d_[j])
    ek=np.where(z['ust'],0,np.minimum(h-Q[:,2],.08*np.minimum(u,u[-1]-u)));Q[:,2]+=np.maximum(ek,0);z['tam']=Q
for z in yeni:
        Q=z['tam']
        # seyrelt: düz yerde 12 m, dönüşte sık
        tut=[0]
        for j in range(1,len(Q)-1):
            i0=tut[-1];v=Q[j+1,:3]-Q[i0,:3];l2=v@v;w=Q[i0+1:j+1,:3]-Q[i0,:3];f=w-np.outer(w@v/l2,v) if l2>0 else w
            if gecis[I(Q[j,0])] and abs(Q[j,1])<70 or abs(f).max()>.10 or np.hypot(*(Q[j+1,:2]-Q[i0,:2]))>13 or Q[j,3]!=Q[j+1,3] or Q[j,3]!=Q[j-1,3]:tut.append(j)
        z['p']=Q[tut+[len(Q)-1]]
print('zemine inen uç',inen,'kalkan parça',silinen,'alçalan alt geçit',kaldir.alt)
print('öteki geçişe binen',otek,'kol',sum(oteki(a[5]).any() for a in sec));print('kesilen nokta',kesik,'yükseltilen geçit',yuks,'atılan artık',atik,'yol sonu',sum(sum(z['uc']) for z in yeni),'yeni yol',len(yeni),'nokta',sum(len(z['p']) for z in yeni))
# --- binalar: kolun üstüne düşenler kalkar ---
sil=0
for q in range(Tot):
    L=[(a,e) for d in(-1,0,1) for _,a,e,f in kolk.get(q+d,())]
    zn=[a for a in sec if bolge(a[2],a[3])[0]-20<q*40+40 and bolge(a[2],a[3])[1]+20>q*40]
    if not L and not zn:continue
    kal=[]
    for ham,V in BINA[q]:
        kotu=any(V[:,1].min()<a[4]+3.6 and V[:,1].max()>0 for a in zn)
        if L and not kotu:
            A=np.array(L);W=np.roll(V,-1,0);d=W-V;l2=(d**2).sum(1)+1e-9
            m=(A[:,0]>V[:,0].min()-6)&(A[:,0]<V[:,0].max()+6)&(A[:,1]>V[:,1].min()-6)&(A[:,1]<V[:,1].max()+6);A=A[m]
            if len(A):
                t=np.clip(((A[:,None]-V)*d).sum(2)/l2,0,1);u=np.hypot(*np.moveaxis(A[:,None]-(V+t[...,None]*d),2,0)).min()
                s,x=A[:,0:1],A[:,1:2];v0,v1=V[:,1],W[:,1];ic=(((v0>x)!=(v1>x))&(s<d[:,0]*(x-v0)/np.where(v1==v0,1e-9,v1-v0)+V[:,0])).sum(1)%2;kotu=u<4.4 or ic.any()
        if kotu:sil+=1
        else:kal.append((ham,V))
    BINA[q]=kal
print('kaldırılan bina',sil)
# --- yeniden parçala; komşu noktalar da yazılır ki eklerde çatlak olmasın ---
out=defaultdict(list)
for z in yeni:
    P=z['p'];n=len(P);cc=[int((P[j,0]+P[j+1,0])/2//40) for j in range(n-1)];j=0
    while j<n-1:
        e=j
        while e+1<n-1 and cc[e+1]==cc[j] and e-j<240:e+=1
        a=j-(j>0);f=e+1+(e+1<n-1);out[cc[j]%Tot].append((z['k'],z['w'],(1 if z['t'] else 0)|(2 if j>0 else 0)|(4 if e+1<n-1 else 0)|(8 if j==0 and z['uc'][0] else 0)|(16 if e+1>=n-1 and z['uc'][1] else 0),P[a:f+1]-[cc[j]*40,0,0,0]));j=e+1
D=bytearray()
S=lambda v:int(np.clip(round(v),-32000,32000))
for q in range(Tot):
    D+=struct.pack('<H',len(BINA[q]))
    for ham,_ in BINA[q]:D+=ham
    D+=struct.pack('<H',len(out[q]))
    for k,w,t,P in out[q]:
        D+=struct.pack('<BBBB',k,int(round(w*10)),t,len(P))
        for s,x,h,e in P:D+=struct.pack('<hhhB',S(s*10),S(x*10),S(h*10),int(e))
F=bytearray(struct.pack('<H',len(sec)))
for pr,_,tip,sn,xn,P,eg in sec:
    if tip==1:P=P[::-1]
    F+=struct.pack('<fffBB',sn,xn,eg,tip,len(P))
    for s,x,h,e in P:F+=struct.pack('<hhhB',S((s-sn)*10),S(x*10),S(h*10),int(e))
# üstünde araç yürüyen yollar: yeterince uzun, geçitli ya da yola yakın olanlar
yr=[]
for z in yeni:
    Q=orn(np.c_[z['tam']],10.)
    if Q is None or z['k']>4:continue
    u=(len(Q)-1)*10
    if u<110 or any(z['uc']) and min(abs(Q[-j,1]) for j in(0,1) if z['uc'][j])<45 or np.abs(Q[:,1]).min()>70:continue
    for a in range(0,len(Q)-6,240):yr.append((z,Q[a:a+241]))
F+=struct.pack('<H',len(yr))
for z,Q in yr:
    F+=struct.pack('<fBBBB',Q[0,0],z['k'],int(round(z['w']*10)),z['t'],len(Q))
    for s,x,h,e in Q:F+=struct.pack('<hhhB',S((s-Q[0,0])*10),S(x*10),S(h*10),int(e))
open(C+'/cevre.bytes','wb').write(D);open(C+'/baglanti.bytes','wb').write(F)
print('cevre',len(c),'->',len(D),'baglanti',len(F),'araçlı yol',len(yr))
