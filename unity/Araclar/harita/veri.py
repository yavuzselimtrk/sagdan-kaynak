import pickle,numpy as np,shapely,struct,math,sys,collections,zlib,time
import pyarrow.parquet as pq,mapbox_earcut as ec
from shapely import STRtree
from scipy.ndimage import gaussian_filter1d as G,median_filter as MF,minimum_filter1d as mn,maximum_filter1d as mx
from rota import P,LA0,LO0,KX_,KY_,yukle
T0=time.time();ONB=pickle.load(open('onb.pkl','rb'))
def log(*a):print(f'{time.time()-T0:.0f}s',*a,flush=True)
D=pickle.load(open('rota.pkl','rb'));p=D['pts'];s0=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))];k=np.r_[True,np.diff(s0)>.01];p=p[k];s0=s0[k];TOP=s0[-1]
CH=int(round(TOP/40));N5=CH*8;ST=TOP/N5   # ST ~ 5 m
q=np.arange(N5)*ST;cx=G(np.interp(q,s0,p[:,0]),4,mode='wrap');cy=G(np.interp(q,s0,p[:,1]),4,mode='wrap')
tx=np.roll(cx,-1)-np.roll(cx,1);ty=np.roll(cy,-1)-np.roll(cy,1);tl=np.hypot(tx,ty);tx/=tl;ty/=tl;nx,ny=ty,-tx  # sağ normal
th=np.unwrap(np.arctan2(ty,tx));dh=-(np.roll(th,-1)-th);dh=(dh+np.pi)%(2*np.pi)-np.pi;dh=G(dh,2.5,mode='wrap');kap=dh/5
log('parça',CH,'toplam',TOP)
# --- bölüt bilgisi (sınıf, bayrak) ---
S=yukle();cls=np.zeros(N5,int);link=np.zeros(N5,bool);kop=np.zeros(N5,bool);tun=np.zeros(N5,bool);lvl=np.zeros(N5,int);adlar=[None]*N5
CK={'motorway':4,'trunk':3,'primary':3,'secondary':3,'tertiary':2};route_ids=set()
for a,b,i,fa,fb in D['seg']:
    r=S[i];route_ids.add(r['id']);j0,j1=int(math.ceil(a/ST)),int(math.ceil(b/ST))
    for j in range(j0,min(j1,N5)):
        t=(j*ST-a)/max(b-a,.01);f=fa+(fb-fa)*t
        cls[j]=CK[r['class']];link[j]=r['subclass']=='link';adlar[j]=(r['names'] or {}).get('primary')
        def IN(e):return e is None or e[0]<=f<=e[1]
        for x in r['road_flags'] or []:
            if IN(x['between']):
                kop[j]|='is_bridge' in x['values'];tun[j]|='is_tunnel' in x['values']
        for x in r['level_rules'] or []:
            if IN(x['between']):lvl[j]=x['value']
def araliklar(m):
    m=m.astype(int);d=np.flatnonzero(np.diff(np.r_[0,m,0]));return list(zip(d[::2],d[1::2]))
log('köprü',sum((b-a)>80 for a,b in araliklar(kop)),'tünel',[(round(a*ST/1000,2),round(b*ST/1000,2)) for a,b in araliklar(tun)])
# kısa alt geçitler tünel sayılmaz
for a,b in araliklar(tun):
    if (b-a)*ST<140 and a>0 and b<N5:tun[a:b]=False
# --- arazi ---
Y=np.load('yuk.npz');A=Y['a'];nz=2**int(Y['z'])
def dem(x,y):
    lo=x/KX_+LO0;la=y/KY_+LA0;X=((lo+180)/360*nz-Y['x0'])*256-.5;Yy=((1-np.arcsinh(np.tan(np.radians(la)))/np.pi)/2*nz-Y['y0'])*256-.5
    i=np.clip(np.floor(X).astype(int),0,A.shape[1]-2);j=np.clip(np.floor(Yy).astype(int),0,A.shape[0]-2);u=X-i;v=Yy-j
    return np.maximum(-1,(A[j,i]*(1-u)+A[j,i+1]*u)*(1-v)+(A[j+1,i]*(1-u)+A[j+1,i+1]*u)*v)
# --- su ---
su=[];
for r in pq.read_table('su.parquet').to_pylist():
    g=shapely.from_wkb(r['geometry'])
    if g.geom_type in('Polygon','MultiPolygon') and r['class'] in('water','ocean','sea','strait','bay','lake','reservoir','river','basin') and r['class']!='swimming_pool':
        for h in shapely.get_parts(g):
            h=shapely.Polygon(P(shapely.get_coordinates(h.exterior)),[P(shapely.get_coordinates(o)) for o in h.interiors])
            if h.area>8000:su.append(shapely.make_valid(h))
yk=shapely.box(cx.min()-300,cy.min()-300,cx.max()+300,cy.max()+300);su=[h for h in (shapely.intersection(shapely.simplify(g,1.5),yk) for g in su) if not h.is_empty]
hat=shapely.LineString(np.c_[cx,cy]);su=[h for h in su if h.distance(hat)<260];shapely.prepare(su);log('su poligonu',len(su))
def insu(x,y):
    r=np.zeros(len(x),bool)
    for h in su:
        a,b,c,d=h.bounds;m=np.flatnonzero((x>a)&(x<c)&(y>b)&(y<d)&~r)
        if len(m):r[m]=shapely.contains_xy(h,x[m],y[m])
    return r
WC=insu(cx,cy)&~tun
B3={}
for a,b in araliklar(WC):
    if (b-a)*ST>300:log('su geçişi',round(a*ST/1000,2),round((b-a)*ST),adlar[(a+b)//2])
XT=np.array([-180,-110,-65,-38,-16,16,38,65,110,180.])
E0=G(dem(cx,cy),8,mode='wrap')
# büyük köprüler
BK=[('15 Temmuz',1074,64,3),('Fatih',1090,64,4),('Yavuz Sultan',1408,72,5)];tip=np.zeros(N5,int);kopru=[]
for ad,span,dk,kk in BK:
    m=[(a,b) for a,b in araliklar(WC) if any(adlar[j] and ad in adlar[j] for j in range(a,b)) and (b-a)*ST>400]
    if not m:
        m=[(a,b) for a,b in araliklar(WC) if (b-a)*ST>550 and ({3:36,4:61,5:120}[kk]<a*ST/1000<{3:40,4:64,5:125}[kk])]
    a,b=max(m,key=lambda t:t[1]-t[0]);c=(a+b)//2;h=int(span/2/ST);yan={3:48,4:14,5:76}[kk]
    kopru.append((c*ST,span,dk,kk));tip[c-h-yan:c+h+yan]=kk;log(ad,round(c*ST/1000,2),'su',round((b-a)*ST))
z=E0.copy()
# hedef: köprülerde en az 6,8 m açıklık
via=kop&(tip==0)&~tun
low=np.full(N5,-1e9)
raw=dem(cx,cy)
for a,b in araliklar(via):
    L=(b-a)*ST
    if L<16:continue
    e0,e1=E0[a-1],E0[b%N5];ln=np.linspace(e0,e1,b-a);low[a:b]=np.maximum(ln,np.minimum(raw[a:b]+6.8,ln+9))
for c,span,dk,kk in kopru:
    i=int(c/ST);h=int(span/2/ST);x=(np.arange(-h,h)*ST)/(span/2);low[i-h:i+h]=dk+(1-x*x)*3.5;z[i-h:i+h]=0
def zarf(l,g):
    o=l.copy()
    for t in range(2):
        for i in range(1,N5*1):
            v=o[i-1]-g*ST
            if v>o[i]:o[i]=v
        for i in range(N5-2,-1,-1):
            v=o[i+1]-g*ST
            if v>o[i]:o[i]=v
        o[0]=max(o[0],o[-1]-g*ST);o[-1]=max(o[-1],o[0]-g*ST)
    return o
# tüneller: portallar arası, Avrasya deniz altı
tt=np.roll(tun,N5//2)
for a,b in araliklar(tt):
    ia=(np.arange(a,b)-N5//2)%N5;L=(b-a)*ST;u=np.linspace(0,1,b-a);e0,e1=z[ia[0]-1],z[(ia[-1]+1)%N5];log('tünel',round(ia[0]*ST/1000,2),round(L),adlar[ia[len(ia)//2]],round(e0),round(e1))
    ln=e0+(e1-e0)*u
    if L>4000:ln=ln-(84+(e0+e1)/2)*np.sin(np.pi*u)**1.25
    z[ia]=ln-5*np.clip(np.minimum(u,1-u)*L/80,0,1)
z=np.maximum(z,zarf(low,.042))
# eğim sınırı ve yumuşatma
z=G(z,9,mode='wrap');gmax=.062
z=np.maximum(z,zarf(np.where(low>0,low-.6,-1e9),.055));z=zarf(z,.06);z=G(z,8,mode='wrap')
eg=abs(np.diff(z))/ST;log('en dik',round(eg.argmax()*ST/1000,1));log('eğim max',abs(np.diff(z)).max()/ST,'z',z.min(),z.max())
R=np.empty((N5,len(XT)))
for i,x in enumerate(XT):R[:,i]=G(dem(cx+nx*x,cy+ny*x),3,mode='wrap')-z
# yakın çevre yol kotuna iner (viyadük değilse)
vv=(low>-1e8)|(tip>0)
for i,x in enumerate(XT):
    w=np.clip((abs(x)-14)/52,0,1);w=w*w*(3-2*w);R[:,i]=np.where(vv,np.minimum(R[:,i],-5.5),R[:,i]*w)
lim=np.interp(abs(XT),[16,38,65,110,180],[1,9,18,34,55])
R=np.where(vv[:,None],np.maximum(R,-95),np.clip(R,-lim,lim))
WS=np.stack([insu(cx+nx*x,cy+ny*x) for x in XT],1)
# --- karşı yön ---
KL=[];KD=[];
for r in S:
    if r['class'] in('motorway','trunk') and r['subclass']!='link' and r['fw']!=r['bw'] or (r['class'] in('primary',) and r['subclass']!='link' and r['fw']!=r['bw']):
        KL.append(shapely.LineString(r['xy'][::1] if r['fw'] else r['xy'][::-1]));KD.append(r)
kt=STRtree(KL);KO=np.zeros(N5)
ray=shapely.linestrings(np.stack([np.c_[cx-nx*5,cy-ny*5],np.c_[cx-nx*62,cy-ny*62]],1))
best=ONB['KO'].copy();best[best==0]=99
KO=np.where(best<98,best,0)
# boşlukları kapat
idx=np.arange(N5);ok=KO>0
for a,b in araliklar(~ok):
    if (b-a)*ST<160 and a>0 and b<N5:KO[a:b]=np.interp(idx[a:b],[a-1,b],[KO[a-1],KO[b]])
var=KO>0
for a,b in araliklar(var):
    if (b-a)*ST<200:var[a:b]=False
fl=np.interp(idx,idx[var],KO[var]);fl=G(MF(fl,21,mode='wrap'),10,mode='wrap')
# --- şeritler ---
ser=np.where(link,2,np.where(cls==4,4,3));AV=np.array([a is not None and 'Avrasya' in a for a in adlar])
ser[tun&((idx*ST<8000)|(idx*ST>TOP-4000))]=2;ser[tip==3]=3
for a,b in araliklar(np.r_[True,np.diff(ser)!=0]):pass
def kisa(v,n):
    c=np.flatnonzero(np.r_[True,np.diff(v)!=0]);e=np.r_[c[1:],len(v)]
    for x,y in zip(c,e):
        if (y-x)*ST<n and x>0:v[x:y]=v[x-1]
    return v
for t in range(3):ser=kisa(ser,220)
km=idx*ST/1000
MBS=[(18.4,37.0),(39.0,42.2)];mb=np.zeros(N5,bool)
for a,b in MBS:mb|=(km>=a)&(km<=b)
log('şerit',collections.Counter(ser.tolist()))
# --- yeşil ---
GR=ONB['GR'];tp_=0
# --- izdüşüm ---
def izd(i0,i1,x,y,pay=24):
    J=np.arange(i0-pay,i1+pay);jj=J%N5;X=cx[jj];Yy=cy[jj];d=(x[:,None]-X)**2+(y[:,None]-Yy)**2;m=d.argmin(1);j=jj[m];dx=x-cx[j];dy=y-cy[j];u=dx*tx[j]+dy*ty[j];r=dx*nx[j]+dy*ny[j];kk=np.clip(1-kap[j]*r,.25,3)
    return (J[m]*ST+np.clip(u/kk,-ST*.6,ST*.6)),r,np.sqrt(d.min(1)),(m>0)&(m<len(J)-1)
out=[dict(b=[],r=[],p=[]) for _ in range(CH)]
soln=np.where(var,-(np.maximum(fl,np.where(mb,25.5,16.5))+8.2),-10.5)
# binalar
bt=pq.read_table('bina.parquet',columns=['geometry','class','height','num_floors','names','subtype']);gw=shapely.from_wkb(bt['geometry'].to_numpy(zero_copy_only=False))
cc=shapely.get_coordinates(shapely.centroid(gw));cc=P(cc);BC=bt['class'].to_pylist();BH=bt['height'].to_pylist();BF=bt['num_floors'].to_pylist();BN=bt['names'].to_pylist()
from scipy.spatial import cKDTree
kd=cKDTree(cc);nB=0;atla=collections.Counter();rng=np.random.default_rng(5);BLK=40;tepe=[]
for i0 in range(0,N5,BLK):
    i1=i0+BLK
    if tun[i0:i1].all():continue
    m=(i0+i1)//2%N5;c=kd.query_ball_point((cx[m],cy[m]),BLK*ST/2+345)
    if not c:continue
    c=np.array(c);s,x,d,ic=izd(i0,i1,cc[c,0],cc[c,1]);sel=(s>=i0*ST)&(s<i1*ST)&(np.abs(x)<335)
    for j,sj,xj in zip(c[sel],s[sel],x[sel]):
        si=int(sj/ST)%N5
        if tun[si]:continue
        g=gw[j];g=max(shapely.get_parts(g),key=lambda q:q.area);xy=P(shapely.get_coordinates(g.exterior));pg=shapely.Polygon(xy);ar=pg.area
        if ar<28 or abs(xj)>95 and ar<70 or abs(xj)>165 and ar<110:continue
        pg=pg.simplify(.9)
        if abs(xj)>165:pg=shapely.minimum_rotated_rectangle(pg)
        if len(pg.exterior.coords)>13:pg=pg.simplify(2.2)
        if len(pg.exterior.coords)>19 or pg.geom_type!='Polygon' or not pg.is_valid:pg=shapely.minimum_rotated_rectangle(pg)
        xy=np.array(shapely.geometry.polygon.orient(pg,1).exterior.coords)[:-1]
        if len(xy)<3:continue
        S_,X_,_,_=izd(i0,i1,xy[:,0],xy[:,1]);R_=1/max(abs(kap[si]),1e-6)
        if (np.abs(X_)>R_*.75).any() and np.sign(xj)==np.sign(kap[si]):atla['kavis']+=1;continue
        sag=13.2;sl=soln[si]
        if X_.max()<0:
            if X_.max()>sl:
                if X_.max()-sl>9:atla['yol']+=1;continue
                X_=X_-(X_.max()-sl)-.5
        elif X_.min()>0:
            if X_.min()<sag:
                if sag-X_.min()>9:atla['yol']+=1;continue
                X_=X_+(sag-X_.min())+.5
        else:atla['üst']+=1;continue
        cl=BC[j] or '';h=BH[j];f=BF[j];nm=(BN[j] or {}).get('primary') if BN[j] else None
        if h is None:
            if f:h=f*3.1+1
            elif cl in('mosque',):h=9+min(8,ar**.5*.18)
            elif cl in('shed','garage','garages','carport','hut','roof','greenhouse','kiosk','service'):h=3.2
            elif cl in('industrial','warehouse','retail','supermarket','factory','hangar'):h=8.5
            elif cl in('house','detached','villa','semidetached_house','bungalow'):h=6.6
            elif cl in('school','university','hospital','commercial','office','hotel'):h=16+rng.integers(0,3)*3
            elif ar<70:h=3.5+rng.integers(0,2)*3
            elif ar>2600:h=11+rng.integers(0,3)*3
            else:h=(4+rng.integers(0,4))*3.05+1 if GR[si].mean()<.45 else (2+rng.integers(0,3))*3.05+1
        h=float(min(h,290));t=0
        if cl=='mosque':t=3
        elif cl in('industrial','warehouse','factory','hangar','supermarket','shed','garage','garages','roof','greenhouse','service','hut') or h<4.5:t=2
        elif h>42 or cl in('office',):t=1
        elif h<8:t=4
        if h>90 and nm:tepe.append((round(sj/1000,1),nm,round(h)))
        c0=int(sj//(8*ST))%CH;o=(sj//(8*ST))*8*ST
        V=np.c_[S_-o,X_]
        if shapely.Polygon(V).area<20 or not shapely.Polygon(V).is_valid:atla['bozuk']+=1;continue
        tri=ec.triangulate_float64(V,np.array([len(V)],np.uint32)) 
        out[c0]['b'].append((t,h,V,tri,int(rng.integers(0,256))));nB+=1
log('bina',nB,dict(atla),'en çok köşe/parça',max(sum(len(v[2]) for v in o['b']) for o in out));print(tepe[:80])
pickle.dump(dict(CH=CH,ST=ST,TOP=TOP,N5=N5,cx=cx,cy=cy,tx=tx,ty=ty,nx=nx,ny=ny,dh=dh,kap=kap,z=z,R=R,WS=WS,XT=XT,KO=np.where(var,fl,0),ser=ser,mb=mb,tun=tun,tip=tip,vv=vv,GR=GR,kopru=kopru,adlar=adlar,lvl=lvl,kop=kop,out=out,route_ids=route_ids,link=link,cls=cls,soln=soln),open('ara.pkl','wb'))
log('bitti')
