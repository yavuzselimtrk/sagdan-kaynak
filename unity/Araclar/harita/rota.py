import pyarrow.parquet as pq,shapely,numpy as np,heapq,json,pickle
LA0,LO0=41.08,29.05;KX_=111320*np.cos(np.radians(LA0));KY_=110950
def P(a):a=np.asarray(a,float).reshape(-1,2);return np.c_[(a[:,0]-LO0)*KX_,(a[:,1]-LA0)*KY_]
SP={'motorway':33,'trunk':25,'primary':14,'secondary':6,'tertiary':3}
def yukle():
    t=[r for r in pq.read_table('seg.parquet').to_pylist() if r['class'] in SP]
    S=[]
    for r in t:
        xy=P(shapely.get_coordinates(shapely.from_wkb(r['geometry'])));L=np.r_[0,np.cumsum(np.hypot(*np.diff(xy,axis=0).T))]
        fw=bw=True
        for a in r['access_restrictions'] or []:
            w=a.get('when') or {}
            if a['access_type']=='denied' and not w.get('using') and not w.get('vehicle') and not w.get('during'):
                m=w.get('mode')
                if m and 'car' not in m and 'motor_vehicle' not in m and 'vehicle' not in m:continue
                h=w.get('heading')
                if h=='backward':bw=False
                elif h=='forward':fw=False
                elif not a.get('between'):fw=bw=False
        r['xy']=xy;r['L']=L;r['fw']=fw;r['bw']=bw;S.append(r)
    return S
if __name__=='__main__':
    S=yukle();G={};N={}
    for i,r in enumerate(S):
        v=SP[r['class']]*(.75 if r['subclass']=='link' else 1);c=r['connectors'];T=r['L'][-1]
        for a,b in zip(c,c[1:]):
            d=(b['at']-a['at'])*T
            if d<=0:continue
            if d>5:
                qq=np.arange(a['at']*T,b['at']*T,10.);X=np.interp(qq,r['L'],r['xy'][:,0]);Y=np.interp(qq,r['L'],r['xy'][:,1])
                if len(qq)>3:hh=np.unwrap(np.arctan2(np.diff(Y),np.diff(X)));dh=np.abs(np.diff(hh))/10;d+=v*400*(np.clip(dh-1/250,0,None)).sum()
            if r['fw']:G.setdefault(a['connector_id'],[]).append((b['connector_id'],d/v,i,a['at'],b['at']))
            if r['bw']:G.setdefault(b['connector_id'],[]).append((a['connector_id'],d/v,i,b['at'],a['at']))
        for a in c:
            s=a['at']*T;N[a['connector_id']]=(np.interp(s,r['L'],r['xy'][:,0]),np.interp(s,r['L'],r['xy'][:,1]))
    print(len(S),len(G))
    def git(A,B):
        Q=[(0,A)];D={A:0};O={}
        while Q:
            d,u=heapq.heappop(Q)
            if u==B:break
            if d>D[u]:continue
            for e in G.get(u,()):
                nd=d+e[1]
                if nd<D.get(e[0],1e18):D[e[0]]=nd;O[e[0]]=(u,e);heapq.heappush(Q,(nd,e[0]))
        o=[];u=B
        while u!=A:
            u,e=O[u];o.append(e)
        return o[::-1]
    # durak noktaları: (boylam, enlem, istenen yön vektörü)
    W=[('Avrasya',29.0,41.0036,(-1,0)),('Sahil',28.868,40.962,(-1,0)),('Merter',28.893,41.0085,(1,.5)),('Cevizlibag',28.9165,41.0165,(.4,1)),('Mecidiyekoy',28.992,41.0665,(1,0)),('15 Temmuz',29.034,41.0453,(1,-.6)),('Altunizade',29.0465,41.0215,(1,-.6)),('Camlica',29.075,41.012,(1,.3)),('Kavacik',29.0885,41.0905,(-1,0)),('Maslak',29.015,41.1025,(-1,0)),('Odayeri',28.98,41.24,(1,0)),('YSS',29.1115,41.2030,(1,0)),('Riva',29.17,41.185,(1,-1)),('Camlik',29.27,41.05,(0,-1)),('Goztepe',29.063,40.992,(-1,.3))]
    ids=[]
    for n,lo,la,y in W:
        TN=dict(Avrasya='Avrasya Tüneli',Odayeri='Kuzey Marmara Otoyolu',Camlica='O-1-O-2 Çamlıca Bağlantısı').get(n);q=P((lo,la))[0];y=np.array(y)/np.hypot(*y);best=None
        for u,es in G.items():
            p=np.array(N[u]);d=np.hypot(*(p-q))
            if d>2500:continue
            for e in es:
                r=S[e[2]]
                if r['class'] not in(('motorway','trunk','primary') if n=='Sahil' else ('motorway','trunk')) or r['subclass']=='link':continue
                k=np.array(N[e[0]])-p;k/=np.hypot(*k)+1e-9
                if TN and (r['names'] or {}).get('primary')!=TN:continue
                if k@y>.5 and (best is None or d<best[0]):best=(d,u,r['names'] and r['names']['primary'])
        print(n,best);ids.append(best[1])
    E=[]
    for i,(a,b) in enumerate(zip(ids,ids[1:]+ids[:1])):
        o=git(a,b);E+=[(i,)+e for e in o]
    pts=[];pr=[];seg=[]
    s=0;last=None
    for w,_,_,i,a,b in E:
        r=S[i];T=r['L'][-1];lo,hi=sorted((a*T,b*T));m=(r['L']>lo+.01)&(r['L']<hi-.01)
        q=np.r_[[lo],r['L'][m],[hi]];xy=np.c_[np.interp(q,r['L'],r['xy'][:,0]),np.interp(q,r['L'],r['xy'][:,1])]
        if b<a:xy=xy[::-1]
        L=np.hypot(*np.diff(xy,axis=0).T).sum();n=(r['names'] or {}).get('primary');key=(r['class'],r['subclass'],n)
        if key!=last:print(f"{s/1000:7.2f} km  {W[w][0]:14s}",key);last=key
        seg.append((s,s+L,i,a,b));s+=L
        pts+=list(xy if not pts else xy[1:])
    pts=np.array(pts);print('toplam km',s/1000)
    pickle.dump(dict(pts=pts,seg=seg),open('rota.pkl','wb'))
