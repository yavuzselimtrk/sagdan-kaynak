import pickle,numpy as np,shapely,struct,collections,time,math,sys,os
import pyarrow.parquet as pq
from shapely import STRtree
from rota import P,yukle
T0=time.time()
def log(*a):print(f'{time.time()-T0:.0f}s',*a,flush=True)
A=pickle.load(open('ara.pkl','rb'));globals().update(A);XT=np.asarray(XT)
def terr(s,x):
    f=(s/ST)%N5;i=np.floor(f).astype(int)%N5;j=(i+1)%N5;u=f-np.floor(f);k=np.clip(np.searchsorted(XT,x)-1,0,len(XT)-2);v=np.clip((x-XT[k])/(XT[k+1]-XT[k]),0,1)
    return (R[i,k]*(1-v)+R[i,k+1]*v)*(1-u)+(R[j,k]*(1-v)+R[j,k+1]*v)*u
def izd(i0,i1,x,y,pay=24):
    J=np.arange(i0-pay,i1+pay);jj=J%N5;X=cx[jj];Yy=cy[jj];d=(x[:,None]-X)**2+(y[:,None]-Yy)**2;m=d.argmin(1);j=jj[m];dx=x-cx[j];dy=y-cy[j];u=dx*tx[j]+dy*ty[j];r=dx*nx[j]+dy*ny[j];kk=np.clip(1-kap[j]*r,.25,3)
    return J[m]*ST+np.clip(u/kk,-ST*.6,ST*.6),r,(m>0)&(m<len(J)-1),j
if os.path.exists('segl.pkl'):SG=pickle.load(open('segl.pkl','rb'))
else:
    SG=[];CL={'motorway','trunk','primary','secondary','tertiary','residential','unclassified','living_street'};hat=shapely.LineString(np.c_[cx,cy]);kut=shapely.buffer(shapely.simplify(hat,5),150);shapely.prepare(kut)
    for r in pq.read_table('seg.parquet').to_pylist():
        fb=r['class'] in('footway','path','steps','pedestrian') and any('is_bridge' in f['values'] for f in r['road_flags'] or [])
        if r['class'] not in CL and not fb:continue
        xy=P(shapely.get_coordinates(shapely.from_wkb(r['geometry'])));g=shapely.LineString(xy)
        if not kut.intersects(g):continue
        L=np.r_[0,np.cumsum(np.hypot(*np.diff(xy,axis=0).T))];bw=any(a['access_type']=='denied' and (a['when'] or {}).get('heading')=='backward' for a in r['access_restrictions'] or [])
        SG.append(dict(id=r['id'],c=r['class'],link=r['subclass']=='link',xy=xy,L=L,tek=bw,fb=fb,fl=[(f['values'],f['between'] or [0,1]) for f in r['road_flags'] or []],lv=[(f['value'],f['between'] or [0,1]) for f in r['level_rules'] or []],ad=(r['names'] or {}).get('primary'),con=[(c['connector_id'],c['at']) for c in r['connectors']]))
    pickle.dump(SG,open('segl.pkl','wb'))
log('yol',len(SG))
W={'motorway':11.5,'trunk':10.5,'primary':9,'secondary':8,'tertiary':7,'residential':6,'unclassified':6,'living_street':5.5}
KN={'motorway':0,'trunk':1,'primary':2,'secondary':3,'tertiary':4}
geo=[]
for r in SG:
    n=max(2,int(math.ceil(r['L'][-1]/7))+1);u=np.linspace(0,r['L'][-1],n);X=np.interp(u,r['L'],r['xy'][:,0]);Y=np.interp(u,r['L'],r['xy'][:,1]);f=u/max(r['L'][-1],.1)
    b=np.zeros(n,bool);t=np.zeros(n,bool);l=np.zeros(n,int)
    for v,(p0,p1) in r['fl']:
        m=(f>=p0-1e-6)&(f<=p1+1e-6)
        if not m.any():m[int(np.argmin(abs(f-(p0+p1)/2)))]=1
        if 'is_bridge' in v:b|=m
        if 'is_tunnel' in v:t|=m
    for v,(p0,p1) in r['lv']:l[(f>=p0-1e-6)&(f<=p1+1e-6)]=v
    r['p']=(X,Y,u,b,t,l);geo.append(shapely.LineString(np.c_[X,Y]))
tree=STRtree(geo);gapR=np.zeros(N5,bool);gapL=np.zeros(N5,bool);yaya=[];ustg=[];nseg=0;BLK=40
for i0 in range(0,N5,BLK):
    i1=i0+BLK
    if tun[i0:i1].all():continue
    J=np.arange(i0-2,i1+3)%N5;bl=shapely.box(cx[J].min()-125,cy[J].min()-125,cx[J].max()+125,cy[J].max()+125)
    for g in tree.query(bl,predicate='intersects'):
        r=SG[g]
        if r['id'] in route_ids:continue
        X,Y,u,b,t,l=r['p'];s,x,ic,j=izd(i0,i1,X,Y);ok=ic&(np.abs(x)<125)&~t&(s>i0*ST-9)&(s<i1*ST+9)&(np.hypot(X-cx[j],Y-cy[j])<140)
        if ok.sum()<2:continue
        # karşı ana yolun kendisi ayrıca çiziliyor
        if r['c'] in('motorway','trunk','primary') and not r['link'] and r['tek']:
            ds=np.diff(s,prepend=s[0]);ko=KO[j];m=(ko>0)&(np.abs(-x-ko)<6.5)&(ds<=0);ok&=~m
            if ok.sum()<2:continue
        if r['fb']:
            m=ok&b
            if m.sum()>=2 and x[m].min()<-4 and x[m].max()>4:
                k=np.argmin(abs(x+np.where(m,0,1e3)));yaya.append((s[k],max(-60,x[m].min()),min(45,x[m].max()),r['ad']))
            continue
        h=terr(s,x);
        # köprü aralıkları
        d=np.flatnonzero(np.diff(np.r_[0,(b&ok).astype(int),0]));hb=np.full(len(s),np.nan)
        for a,e in zip(d[::2],d[1::2]):
            e=min(e+1,len(s));a=max(a-1,0);xx=x[a:e];crs=xx.min()<7 and xx.max()>-7;lr=l[a:e].max();lo=lvl[j[a:e]].min()
            if crs and lr>lo:hb[a:e]=np.maximum(6.9+max(0,lr-lo-1)*5.5,h[a:e]+.3);ustg.append((s[a:e].mean(),r['ad']))
            elif crs:hb[a:e]=np.nan
            else:
                hh=np.linspace(h[a],h[e-1],e-a) if vv[j[a:e]].any() else h[a:e]+(5.5 if lr>0 else 0);hb[a:e]=np.maximum(h[a:e],np.maximum(hh,h[a:e]+np.minimum(5.5,18)*(lr>0)))
        v=np.flatnonzero(~np.isnan(hb))
        if len(v):
            q=v[np.abs(u[:,None]-u[v][None]).argmin(1)];dd=np.abs(u-u[q]);h=np.where(np.isnan(hb),h+(hb[q]-h[q])*np.clip(1-dd/85,0,1),hb)
        # viyadükten ayrılan rampalar ana yola kotunda bağlanır
        yk=np.abs(x)<15;m=yk&vv[j]&b&np.isnan(hb);h=np.where(m,0,h)
        if r['link'] and vv[j].any():
            c=ok&(np.abs(x)<13)&(l>=lvl[j])
            if c.any():
                v=np.flatnonzero(c);q=v[np.abs(u[:,None]-u[v][None]).argmin(1)];dd=np.abs(u-u[q]);h=np.where(c,0,h*np.clip(dd/130,0,1))
        c=ok&(np.abs(h)<1.5)
        gapR[j[c&(x>6)&(x<15.5)]]=1;gapL[j[c&(x<-5)&(x>-13)]]=1
        w=5.6 if r['link'] else W[r['c']]*(1 if r['tek'] or r['c'] not in('motorway','trunk') else 1.6)
        k=5 if r['link'] else KN.get(r['c'],6);cc=-1;run=[]
        def yaz():
            global nseg
            if len(run)>1 and 0<=cc<CH:out[cc]['r'].append((k,w,r['tek'],list(run)));nseg+=len(run)
        for a in range(len(s)-1):
            if not(ok[a] and ok[a+1]) or abs(s[a+1]-s[a])>30 or abs(x[a+1]-x[a])>25:yaz();run=[];cc=-1;continue
            ms=(s[a]+s[a+1])/2
            if not(i0*ST<=ms<i1*ST):yaz();run=[];cc=-1;continue
            q=int(ms//(8*ST))%CH;o=(ms//(8*ST))*8*ST
            if q!=cc:yaz();cc=q;run=[(s[a]-o,x[a],h[a],b[a])]
            run.append((s[a+1]-o,x[a+1],h[a+1],b[a+1]))
        yaz()
gR=np.convolve(gapR,np.ones(5),'same')>0;gL=np.convolve(gapL,np.ones(5),'same')>0
def tekil(L,d):
    o=[]
    for e in sorted(L,key=lambda t:t[0]):
        if not o or e[0]-o[-1][0]>d:o.append(e)
    return o
yaya=tekil(yaya,30);log('yan yol nokta',nseg,'üst geçit',len(yaya),'köprülü geçiş',len(tekil(ustg,25)))
# --- noktalar ---
from scipy.spatial import cKDTree
kc=cKDTree(np.c_[cx,cy]);dur=[];ist=[]
for r in pq.read_table('infra.parquet').to_pylist():
    if r['class'] not in('bus_stop','platform'):continue
    q=P(shapely.get_coordinates(shapely.from_wkb(r['geometry']))).mean(0);n=(r['names'] or {}).get('primary')
    seen=[]
    for j in sorted(kc.query_ball_point(q,42),key=lambda j:(cx[j]-q[0])**2+(cy[j]-q[1])**2):
        if any(abs(j-e)<200 for e in seen):continue
        seen.append(j);x=(q[0]-cx[j])*nx[j]+(q[1]-cy[j])*ny[j];s=j*ST
        if tun[j]:continue
        if r['class']=='platform' and mb[j] and n and x<0:ist.append((s,n))
        elif r['class']=='bus_stop' and n and 5<x<22 and tip[j]==0 and not vv[j]:dur.append((s,n))
DZ={'Ayvansaray Eyüpsultan':'Ayvansaray - Eyüpsultan','Okmeydanı Hastane Metrobüs durağı':'Okmeydanı Hastane','Bayrampaşa - Maltepe / Koç Üniversitesi Hastanesi':'Bayrampaşa - Maltepe'}
ist=[(s,DZ.get(n,n)) for s,n in tekil(ist,330)]
for s,n in((40.72*1000,'Altunizade'),(41.84*1000,'Acıbadem')):
    if not any(abs(s-e[0])<400 for e in ist):ist.append((s,n))
dur=tekil(dur,140);log('metrobüs',[(round(s/1000,1),n) for s,n in sorted(ist)],'durak',len(dur))
# --- çıkışlar ---
rc={};SID={r['id']:r for r in SG}
S_=yukle()
for a,b,i,fa,fb in pickle.load(open('rota.pkl','rb'))['seg']:
    for c in S_[i]['connectors']:
        f=(c['at']-fa)/(fb-fa) if fb!=fa else 0
        if -1e-6<=f<=1+1e-6:rc.setdefault(c['connector_id'],[]).append(a+(b-a)*f)
cik=[]
for r in SG:
    if r['link'] and r['id'] not in route_ids and r['ad'] and r['con'][0][0] in rc:
        for s in rc[r['con'][0][0]]:
            if not tun[int(s/ST)%N5]:cik.append((s,r['ad']))
cik=tekil(cik,500);log('çıkış',len(cik),[(round(s/1000,1),n) for s,n in cik][:70])
# --- mahalleler ---
M=[]
for r in pq.read_table('mah.parquet').to_pylist():
    n=(r['names'] or {}).get('primary');g=shapely.from_wkb(r['geometry'])
    if r['subtype'] in('macrohood','neighborhood') and 'Polygon' in g.geom_type and n:M.append((n,shapely.union_all([shapely.make_valid(shapely.Polygon(P(shapely.get_coordinates(h.exterior)))) for h in shapely.get_parts(g)])))
mt=STRtree([m[1] for m in M]);ic=np.full(N5,-1);sub=np.arange(0,N5,8);a,b=mt.query(shapely.points(cx[sub],cy[sub]),predicate='intersects')
for i,j in zip(a,b):
    if ic[sub[i]]<0 or M[j][1].area<M[ic[sub[i]]][1].area:ic[sub[i]]=j
ad=[]
for c in range(CH):
    j=ic[c*8];s=c*8;n=M[j][0].replace(' Mahallesi','').replace(' Mah.','') if j>=0 else None
    if tip[s+4]:n={3:'15 Temmuz Şehitler Köprüsü',4:'Fatih Sultan Mehmet Köprüsü',5:'Yavuz Sultan Selim Köprüsü'}[tip[s+4]]
    elif tun[s+4] and (s*ST<5400 or s*ST>TOP-4000):n='Avrasya Tüneli'
    elif tun[s+4] and 74e3<s*ST<80e3:n='Cebeci Tüneli'
    elif 27.2e3<s*ST<27.9e3:n='Haliç Köprüsü'
    ad.append(n)
SAB={'15 Temmuz Şehitler Köprüsü','Fatih Sultan Mehmet Köprüsü','Yavuz Sultan Selim Köprüsü','Avrasya Tüneli','Cebeci Tüneli','Haliç Köprüsü'}
for c in range(CH):
    if ad[c] is None:ad[c]=ad[c-1]
Z=[]
for c in range(CH):
    if Z and Z[-1][0]==ad[c]:Z[-1][2]+=1
    else:Z.append([ad[c],c,1])
ch=True
while ch:
    ch=False
    for i,z_ in enumerate(Z):
        if z_[2]<18 and z_[0] not in SAB and len(Z)>1:
            if i and Z[i-1][0] not in SAB:Z[i-1][2]+=z_[2]
            elif i+1<len(Z) and Z[i+1][0] not in SAB:Z[i+1][1]=z_[1];Z[i+1][2]+=z_[2]
            else:continue
            Z.pop(i);ch=True;break
        if i and Z[i-1][0]==z_[0]:Z[i-1][2]+=z_[2];Z.pop(i);ch=True;break
log('semt',len(Z),[(n,l) for n,_,l in Z])
# --- yaz ---
names=[];nid={}
def N(n):
    if n not in nid:nid[n]=len(names);names.append(n)
    return nid[n]
f=bytearray();w=lambda t,*v:f.extend(struct.pack('<'+t,*v));arr=lambda a,t:f.extend(np.asarray(a).astype(t).tobytes())
i2=np.arange(0,N5,2);nS=N5//2
w('iif',CH,nS,TOP)
arr((dh[i2]+dh[i2+1]),'<f4');arr(z[i2],'<f4');arr(KO[i2]*10,'<i2')
arr(np.clip(R[i2]*10,-1000,1000),'<i2')
arr((WS[i2]*(1<<np.arange(len(XT)))).sum(1),'<i2')
kind=np.where(tip>0,tip,np.where(tun,2,np.where(vv,1,0)));arr(kind[i2],'u1');arr(ser[i2],'u1')
arr(mb[i2]*1+gR[i2]*2+gL[i2]*4+(link[i2])*8,'u1');arr(np.clip(GR[i2]*255,0,255),'u1')
body=bytes(f);f.clear()
off=[];dat=bytearray()
bf=f
for c in range(CH):
    f.clear();o=out[c];w('H',len(o['b']))
    for t,h,V,tri,se in o['b']:
        w('BBBH',t,len(V),se,int(h*10));arr(np.round(V*10),'<i2');w('B',len(tri)//3);arr(tri,'u1')
    w('H',len(o['r']))
    for k,wd,tek,run in o['r']:
        run=run[:255];w('BBBB',k,int(wd*10),int(tek),len(run))
        for s,x,h,b in run:w('hhhB',int(round(s*10)),int(round(x*10)),int(np.clip(round(h*10),-32000,32000)),int(b))
    dat+=f
f.clear()
pts=[(s,1,0,0,N(n)) for s,n in dur]+[(s,2,0,0,N(n)) for s,n in ist]+[(s,3,a,b,N(n or '')) for s,a,b,n in yaya]+[(s,4,0,0,N(n)) for s,n in cik]
pts.sort();w('H',len(pts))
for s,k,a,b,n in pts:w('fBffH',s%TOP,k,a,b,n)
w('H',len(kopru))
for c,sp,dk,kk in kopru:w('ffB',c,sp,kk)
w('H',len(Z))
for n,c,l in Z:w('HHH',N(n),c,l)
w('H',len(names))
for n in names:b=n.encode();w('H',len(b));f.extend(b)
open('rota.bytes','wb').write(body+bytes(f));open('cevre.bytes','wb').write(dat)
log('boyut',len(body)+len(f),len(dat))
print([ (round(s/1000,1)) for s,*_ in yaya])
