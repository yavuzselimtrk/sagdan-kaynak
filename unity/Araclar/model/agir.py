"""Otobüs, metrobüs, kamyon ve tır çekicisini yuvarlatılmış, ayrıntılı gövdelerle yeniden kurar;
hazır boyalı araçlara (taksi, minibüs, polis...) boya işareti koyar (alfa=100: rengi sabit ama vernikli).
Girdi: export.js çıktısı olan trafik.bytes ve oyuncu.bytes. Kullanım: python3 agir.py <girdi klasörü> <çıktı klasörü>"""
import sys,struct,numpy as np,collections
sys.path.insert(0,__file__.rsplit('/',1)[0] if '/' in __file__ else '.')
import arac
CAM=(13,17,21,0,1);KOYU=(22,23,26,0,0);KAUC=(12,13,15,0,0);KROM=(170,175,182,0,0);FAR=(250,250,240,0,3);SARI=(255,150,26,0,0);KABIN=dict(kamyon0=(201,38,44),kamyon1=(31,95,174),kamyon2=(241,242,242),kamyon3=(236,238,238),kamyon4=(240,176,26),kamyon5=(216,124,30),kamyon6=(208,32,42),tir0=(201,38,44),tir1=(31,95,174));STOP=(120,10,14,0,1);BEYAZ=(238,238,236,0,0)
class Kur:
    def __init__(s):s.P=[];s.N=[];s.C=[];s.O=[];s.n=0
    def ekle(s,p,n,c,o):
        p=np.asarray(p,'f4');s.P.append(p);n=np.asarray(n,'f4');n=n/np.maximum(np.linalg.norm(n,axis=1,keepdims=True),1e-6);c=np.asarray(c)
        s.N.append(np.c_[np.round(n*127),c[:,4]].astype('i1'));s.C.append(c[:,:4].astype('u1'));s.O.append(np.asarray(o,'i4').ravel()+s.n);s.n+=len(p)
    def dort(s,q,dis,c):
        q=np.asarray(q,'f4');n=np.cross(q[1]-q[0],q[2]-q[0]);o=[0,1,2,0,2,3]
        if np.dot(n,dis)<0:n=-n;o=[0,2,1,0,3,2]
        s.ekle(q,[n]*4,[c]*4,o)
    def kutu(s,a,b,c):
        a=np.array(a,float);b=np.array(b,float)
        for e in range(3):
            for y,v in((-1,a[e]),(1,b[e])):
                i,j=[k for k in range(3) if k!=e];q=[]
                for p,r in((a[i],a[j]),(b[i],a[j]),(b[i],b[j]),(a[i],b[j])):t=[0,0,0];t[e]=v;t[i]=p;t[j]=r;q.append(t)
                d=[0,0,0];d[e]=y;s.dort(q,d,c)
    def bitir(s):
        if not s.P:return dict(p=np.zeros((0,3),'f4'),n=np.zeros((0,4),'i1'),c=np.zeros((0,4),'u1'),op=np.zeros(0,'i4'),tr=np.zeros(0,'i4'))
        p=np.concatenate(s.P);n=np.concatenate(s.N);c=np.concatenate(s.C);o=np.concatenate(s.O);k=np.c_[np.round(p*2000).astype('i4'),n,c];_,i,j=np.unique(k,axis=0,return_index=True,return_inverse=True);o=j.ravel()[o].reshape(-1,3);o=o[(o[:,0]!=o[:,1])&(o[:,1]!=o[:,2])&(o[:,0]!=o[:,2])]
        return dict(p=p[i],n=n[i],c=c[i],op=o.ravel().astype('i4'),tr=np.zeros(0,'i4'))
def halka(w,z0,z1,ro,ra,bom,zs_sag,zs_sol,na=6,nf=6):
    """Üstten dış çizgi: (x,z,etiket). Etiket: ('sag',i) i. aralık başı, 'on','arka','kose'."""
    L=[];L+= [(w,z,('sag',i)) for i,z in enumerate(zs_sag)]
    for i in range(1,na+1):
        a=i/na*np.pi/2;L.append((w-ro+ro*np.cos(a),z1-ro+ro*np.sin(a),('okS',i)))
    for i in range(1,nf):
        x=(w-ro)*(1-2*i/nf);L.append((x,z1+bom*(1-(x/(w-ro))**2),('on',i)))
    for i in range(na,-1,-1):
        a=i/na*np.pi/2;L.append((-(w-ro+ro*np.cos(a)),z1-ro+ro*np.sin(a),('okL',i)))
    L+=[(-w,z,('sol',i)) for i,z in list(enumerate(zs_sol))[::-1]]
    for i in range(1,na+1):
        a=i/na*np.pi/2;L.append((-(w-ra+ra*np.cos(a)),z0+ra-ra*np.sin(a),('akL',i)))
    for i in range(1,3):L.append((-(w-ra)*(1-2*i/3),z0,('ark',i)))
    for i in range(na,0,-1):
        a=i/na*np.pi/2;L.append((w-ra+ra*np.cos(a),z0+ra-ra*np.sin(a),('akS',i)))
    return L
def govde(L,sev,renk,hedef,merkez,yat=lambda y:0.,cati=True):
    """sev: (y, içeri) düzeyleri. renk(j,etiket,sonraki)->(renk,parça). Normaller alan ağırlıklı."""
    n=len(L);m=len(sev);X=np.array([q[0] for q in L]);Z=np.array([q[1] for q in L]);z1=Z.max();z0=Z.min();G=np.zeros((m,n,3));cz=merkez
    for j,(y,ic) in enumerate(sev):
        hx=np.abs(X).max();sx=(hx-ic)/hx;hz=(z1-z0)/2;sz=(hz-ic)/hz;G[j,:,0]=X*sx;z=cz+(Z-cz)*sz;f=np.clip((Z-(z1-1.1))/1.1,0,1);G[j,:,2]=z-yat(y)*f;G[j,:,1]=y
    A=G[:-1];B=np.roll(A,-1,1);C=np.roll(G[1:],-1,1);D=G[1:];fn=np.cross(C-A,B-A)+0.;ds=A*[1,0,1]-[0,0,cz];s=np.sign((fn*ds).sum(-1,keepdims=True)+1e-9);fn=fn*np.where(np.abs(fn[...,1:2])>.8*np.linalg.norm(fn,axis=-1,keepdims=True),np.sign(fn[...,1:2]),s)
    N=np.zeros_like(G)
    for a,b in((0,0),(0,1),(1,1),(1,0)):N[a:m-1+a]+=np.roll(fn,b,1)
    for j in range(m-1):
        for i in range(n):
            k=(i+1)%n;c,h=renk(j,L[i][2],L[k][2])
            if c is None:continue
            q=[G[j,i],G[j,k],G[j+1,k],G[j+1,i]];nn=[N[j,i],N[j,k],N[j+1,k],N[j+1,i]]
            if c[4]==1 and c==CAM:# cam hafif içeride
                e=fn[j,i]/max(np.linalg.norm(fn[j,i]),1e-6)*.012;q=[v-e for v in q]
            o=[0,1,2,0,2,3];t=np.cross(np.array(q[1])-q[0],np.array(q[2])-q[0]);o=o if np.dot(t,fn[j,i])>0 else [0,2,1,0,3,2];hedef[h].ekle(q,nn,[c]*4,o)
    if cati:
        c,h=renk(m-2,L[0][2],L[1][2]);y=sev[-1][0];p=np.r_[G[-1],[[0,y+.015,cz]]];o=[]
        for i in range(n):
            k=(i+1)%n;t=np.cross(p[i]-p[n],p[k]-p[n]);o+=[n,i,k] if t[1]>0 else [n,k,i]
        hedef[h].ekle(p,np.r_[N[-1]*0+[0,1,0],[[0,1,0]]],[c]*(n+1),o)
    return G
def yama(K,G,sev,L,ybas,x0,x1,y0,y1,c,ofs=.012,on=True,b=4):
    """Ön ya da arka yüze oturan küçük parça."""
    ys=[s[0] for s in sev];ix=[i for i,q in enumerate(L) if (q[2][0] in('on','okS','okL') if on else q[2][0] in('ark','akS','akL'))]
    def z(x,y):
        j=min(max(np.searchsorted(ys,y)-1,0),len(ys)-2);t=(y-ys[j])/(ys[j+1]-ys[j]);P=G[j,ix]*(1-t)+G[j+1,ix]*t;o=np.argsort(P[:,0]);return np.interp(x,P[o,0],P[o,2])+(ofs if on else -ofs)
    for i in range(b):
        a=x0+(x1-x0)*i/b;e=x0+(x1-x0)*(i+1)/b;K.dort([[a,y0,z(a,y0)],[e,y0,z(e,y0)],[e,y1,z(e,y1)],[a,y1,z(a,y1)]],[0,0,1 if on else -1],c)
def yanyama(K,x,z0,z1,y0,y1,c):K.dort([[x,y0,z0],[x,y0,z1],[x,y1,z1],[x,y1,z0]],[np.sign(x),0,0],c)
def cember(K,x,z,y,r,c,alt,n=14):
    s=np.sign(x);p=[[x,max(y,alt),z]];o=[]
    for i in range(n+1):
        a=np.pi*i/n*1.28-.14*np.pi;p.append([x,max(y+np.sin(a)*r,alt),z+np.cos(a)*r])
    for i in range(1,n+1):o+=[0,i,i+1] if s<0 else [0,i+1,i]
    t=np.cross(np.array(p[2])-p[0],np.array(p[3])-p[0]);
    o=np.array(o).reshape(-1,3)
    q=np.array(p);tn=np.cross(q[o[5,1]]-q[o[5,0]],q[o[5,2]]-q[o[5,0]]);o=o if tn[0]*s>0 else o[:,[0,2,1]];K.ekle(p,[[s,0,0]]*len(p),[c]*len(p),o)
def ayna(K,s,x,y,z):
    K.kutu([min(s*(x-.02),s*(x+.12)),y+.42,z-.03],[max(s*(x-.02),s*(x+.12)),y+.47,z+.05],KOYU);K.kutu([min(s*(x+.08),s*(x+.30)),y,z-.02],[max(s*(x+.08),s*(x+.30)),y+.46,z+.10],KOYU);K.dort([[s*(x+.10),y+.03,z-.024],[s*(x+.28),y+.03,z-.024],[s*(x+.28),y+.43,z-.024],[s*(x+.10),y+.43,z-.024]],[0,0,-1],(143,176,196,0,1))
def otobus(H,L_,wz,boya,serit=None,ust=None,lod=False,koruk=False):
    K=collections.defaultdict(Kur);w=1.27;z1=L_/2-.10;z0=-L_/2+.03;na,nf=(3,4) if lod else (7,8)
    def yan(sag):
        # aralıklar: (z0,z1,tür) k: gövde, c: cam, p: direk, d: kapı camı
        kap=[(z1-1.52,z1-.46),(-.62,.62)] if sag else [];S=[];z=z0+.24;son=z1-.40
        if L_>14:kap=[(z1-1.52,z1-.46),(1.9,3.1),(-4.1,-2.9)] if sag else []
        kr=(-1.65,-.75) if koruk else None
        while z<son-.02:
            k=next((q for q in kap if z<q[1]-.02 and z>=q[0]-.02),None)
            if k:
                o=(k[0]+k[1])/2;S+=[(z,z+.05,'p'),(z+.05,o-.025,'d'),(o-.025,o+.025,'p'),(o+.025,k[1]-.05,'d'),(k[1]-.05,k[1],'p')];z=k[1];continue
            if kr and kr[0]-.02<=z<kr[1]-.02:
                n=2 if lod else 9
                for i in range(n):S.append((kr[0]+(kr[1]-kr[0])*i/n,kr[0]+(kr[1]-kr[0])*(i+1)/n,'r'))
                z=kr[1];continue
            sn=min([q[0] for q in kap+([kr] if kr else []) if q[0]>z+.02]+[son]);g=sn-z;n=max(1,round(g/1.45));e=g/n
            for i in range(n):S+=[(z+i*e,z+i*e+.045,'p'),(z+i*e+.045,z+(i+1)*e,'c' if e>.5 else 'k')]
            z=sn
        return S
    sa,so=yan(True),yan(False);zs=[q[0] for q in sa]+[z1-.40];zl=[q[0] for q in so]+[z1-.40];L=halka(w,z0,z1,.36,.20,.09,zs,zl,na,nf)
    ta={i:q[2] for i,q in enumerate(sa)};tl={i:q[2] for i,q in enumerate(so)}
    R=.27;ar=[(H-R+R*np.sin(a),R*(1-np.cos(a))) for a in np.linspace(0,np.pi/2,(3 if lod else 6))]
    sev=[(.30,.05),(.36,0),(.56,0),(.98,0),(1.12,0),(1.30,0),(2.48,0),(2.66,0)]+ar
    nr=len(sev)
    def renk(j,a,b):
        t=a[0];y=sev[j][0]
        if y>=2.65:return (ust or boya),''
        yan_=None
        if t=='sag' and b[0]=='sag':yan_=ta.get(a[1])
        elif t=='sol' and b[0]=='sol':yan_=tl.get(b[1])
        if yan_=='r':return ((30,31,34,0,0) if (a[1]%2) else (46,47,51,0,0)),''
        if yan_=='d' and y>=.36:return (CAM if y<2.47 else KOYU),''
        if yan_=='p' and y>=1.29:return KOYU,''
        if yan_=='c' and 1.29<=y<2.47:return CAM,''
        on=t in('on','okS','okL') and b[0] in('on','okS','okL');ark=t in('ark','akS','akL') and b[0] in('ark','akS','akL')
        if on:
            k=min(a[1],b[1]) if t!='on' and b[0]!='on' else 99
            if 1.11<=y<2.47:return (CAM,'gf') if k>=(1 if lod else 2) else (KOYU,'')
            if y>=2.47:return KOYU,''
        if ark and 1.55<y<2.4:pass
        if y<.35:return KOYU,('fb' if on else 'rb' if ark else '')
        if serit and .97<=y<1.11 and not on:return serit,''
        return boya,('fb' if on and y<.55 else 'rb' if ark and y<.55 else '')
    G=govde(L,sev,renk,K,0.,lambda y:.13*max(0,(y-1.12)/1.5)**1.6);g=K[''];Y=lambda *a,**k:yama(g,G,sev,L,0,*a,**k)
    for s in(-1,1):
        for z in(-wz,wz):cember(g,s*(w+.006),z,.48,.61,KAUC,.30,8 if lod else 16)
    Y(-.92,.92,2.50,2.72,(12,12,14,0,1),ofs=.02)
    for i,(a,e) in enumerate([(-.62,-.44),(-.36,.62)]):Y(a,e,2.55,2.67,(255,165,40,0,3),ofs=.03)
    for s in(-1,1):
        a,e=sorted((s*.62,s*1.06));Y(a,e,.62,.86,(16,17,20,0,1),ofs=.015);
        for q in(.72,.90):Y(s*q-.065,s*q+.065,.67,.81,FAR,ofs=.03,b=1)
        Y(min(s*.99,s*1.06),max(s*.99,s*1.06),.66,.82,SARI,ofs=.03,b=1);
        a,e=sorted((s*.90,s*1.12));Y(a,e,.80,1.52,(20,18,20,0,1),ofs=.012,on=False,b=2)
        for y0,y1,c in((.84,1.10,STOP),(1.13,1.24,SARI),(1.27,1.36,BEYAZ),(1.39,1.49,STOP)):Y(min(s*.93,s*1.09),max(s*.93,s*1.09),y0,y1,c,ofs=.024,on=False,b=1)
    yama(K['gr'],G,sev,L,0,-.98,.98,1.68,2.46,CAM,ofs=.012,on=False,b=4)
    Y(-.26,.26,.40,.52,BEYAZ,ofs=.02,b=1);Y(-.26,-.20,.40,.52,(26,72,176,0,0),ofs=.026,b=1);Y(-.26,.26,.62,.74,BEYAZ,ofs=.02,on=False,b=1);Y(.20,.26,.62,.74,(26,72,176,0,0),ofs=.026,on=False,b=1)
    if not lod:
        for i in range(6):Y(-.72,.72,.84+i*.10,.89+i*.10,KOYU,ofs=.012,on=False,b=2)
        Y(-.42,.42,.62,.80,(28,29,33,0,0),ofs=.012,b=3)
        for i in range(3):Y(-.42,.42,.645+i*.055,.665+i*.055,KROM,ofs=.022,b=3)
        for s in(-1,1):
            x=s*(w+.004)
            for z in np.arange(z0+.9,z1-1.7,1.3):
                if min(abs(z-wz),abs(z+wz))>.75:yanyama(g,x,z,z+.012,.40,.95,(60,60,62,0,0))
            yanyama(g,x,z0+.3,z1-1.6,.945,.957,(70,70,72,0,0))
            for z in np.linspace(z0+1.2,z1-2.,4):
                if min(abs(z-wz),abs(z+wz))>.7:yanyama(g,s*(w+.007),z,z+.12,.80,.85,SARI)
            for e in(-1,1):# silecekler
                pass
        for e in(-.75,.05):Y(e,e+.72,1.16,1.185,KAUC,ofs=.03,b=3)
    for s,n in((-1,'mL'),(1,'mR')):ayna(K[n],s,1.24,1.62,z1-.10)
    # klima ve tavan kapağı
    uk=ust or boya
    for zc,uz,h in([(1.6,2.6,.24),(-2.4,1.6,.18)] if L_<14 else [(4.6,2.8,.24),(-4.8,2.8,.24)]):
        l=halka(.82,zc-uz/2,zc+uz/2,.2,.2,0,[zc-uz/2+.2,zc+uz/2-.2],[zc-uz/2+.2,zc+uz/2-.2],2 if lod else 4,2);govde(l,[(H-.03,0),(H+h*.6,.02),(H+h*.9,.06),(H+h,.14)],lambda j,a,b:(uk[:3]+uk[3:] if j else KOYU,''),K,zc)
    return K
def kabin(zf,boya,yuksek,lod=False,ust=2.98):
    K=collections.defaultdict(Kur);w=1.25;zb=zf-1.86;z1=zf-.05;na,nf=(3,4) if lod else (6,8);zs=[zb+.10,zb+.42,zb+.48,z1-.52,z1-.44,z1-.26];L=halka(w,zb,z1,.24,.08,.07,zs,zs,na,nf)
    R=.24;sev=[(.46,.09),(.52,.05),(.80,.04),(1.02,.04),(1.05,0),(1.60,0),(2.52,.03),(2.66,.05)]+[(ust-R+R*np.sin(a),.05+R*(1-np.cos(a))) for a in np.linspace(.15,np.pi/2,3 if lod else 6)]
    def renk(j,a,b):
        y=sev[j][0];t=a[0];on=t in('on','okS','okL') and b[0] in('on','okS','okL');yan=t==b[0] and t in('sag','sol')
        if y<.51:return KOYU,('fb' if on else '')
        if y<.79:return (boya if on else KOYU),('fb' if on else '')
        if 1.59<=y<2.51:
            if on:
                k=min(a[1],b[1]) if t!='on' and b[0]!='on' else 99;return (CAM,'gf') if k>=1 else (KOYU,'')
            if yan:
                i=min(a[1],b[1]);return (CAM,'') if i==2 else (KOYU if i in(1,3) else boya,'')
        return boya,''
    G=govde(L,sev,renk,K,(zb+z1)/2,lambda y:.16*max(0,(y-1.5)/1.4)**1.5);g=K[''];Y=lambda *a,**k:yama(g,G,sev,L,0,*a,**k)
    Y(-.86,.86,1.08,1.52,(18,19,22,0,0),ofs=.014)
    for i in range(3 if lod else 5):Y(-.80,.80,1.12+i*(.16 if lod else .08),1.15+i*(.16 if lod else .08),KROM,ofs=.03)
    for s in(-1,1):
        a,e=sorted((s*.66,s*1.10));Y(a,e,.56,.78,(16,17,20,0,1),ofs=.014,b=3)
        for q in(.76,.93):Y(s*q-.06,s*q+.06,.60,.74,FAR,ofs=.028,b=1)
        Y(min(s*1.02,s*1.09),max(s*1.02,s*1.09),.60,.74,SARI,ofs=.028,b=1)
        if not lod:
            x=s*(w+.004);
            for z in(zb+.40,z1-.36):yanyama(g,x,z,z+.012,1.06,2.5,(30,30,32,0,0))
            yanyama(g,s*(w+.01),zb+.50,zb+.66,1.42,1.46,KOYU);yanyama(g,x,zb+.4,z1-.36,1.06,1.072,(30,30,32,0,0));K[''].kutu([min(s*1.0,s*1.2),.50,zb+.12],[max(s*1.0,s*1.2),.56,zb+.36],KROM)
            Y(s*.55-.05,s*.55+.05,ust-.20,ust-.14,SARI,ofs=.03,b=1)
        ayna(K['mL' if s<0 else 'mR'],s,1.18,1.72,z1-.12)
    Y(-.26,.26,.58,.70,BEYAZ,ofs=.02,b=1);Y(-.26,-.20,.58,.70,(26,72,176,0,0),ofs=.026,b=1)
    if not lod:
        for e in(-.72,.04):Y(e,e+.68,1.635,1.66,KAUC,ofs=.03,b=3)
        Y(-1.0,1.0,2.50,2.60,KOYU,ofs=.05,b=6)
    if yuksek:# rüzgâr kırıcı
        l=halka(1.16,zb+.04,z1-.22,.35,.05,.05,[zb+.12,z1-.62],[zb+.12,z1-.62],na,nf);t=yuksek-ust+.06;govde(l,[(ust-.08,0),(ust+t*.45,.02),(ust+t*.8,.06),(ust+t,.16)],lambda j,a,b:(boya,''),K,(zb+z1)/2,lambda y:max(0,(y-ust)/t)*.62)
    return K
def ayikla(m,tut):
    """Kabin bölgesindeki eski üçgenleri atar."""
    t=m['op'].reshape(-1,3);t=t[tut(m['p'][t],m['c'][t[:,0]])];return dict(m,op=t.ravel())
def sik(m):
    u=np.unique(np.r_[m['op'],m['tr']]);y=np.zeros(len(m['p']),'i4');y[u]=np.arange(len(u));return dict(p=m['p'][u],n=m['n'][u],c=m['c'][u],op=y[m['op']],tr=y[m['tr']])
def sadece_tr(m):return sik(dict(m,op=np.zeros(0,'i4')))
def degistir(m,K,Kl,kalan):
    g=dict(m['g']);tek=[(k,v) for k,v in m['g'] if k.startswith('w')];yeni=[('',arac.birles([kalan,K[''].bitir()]))]
    for k in('gf','gr','fb','rb','mL','mR'):
        if k in K:yeni.append((k,K[k].bitir()))
        elif k in g and k!='gr':yeni.append((k,g[k]))
    for k in('bL','bR'):
        if k in g:yeni.append((k,g[k]))
    m['g']=yeni+tek;m['uzak']=arac.birles([sik(dict(kalan))]+[v.bitir() for v in Kl.values()]+[v for _,v in tek]+[g[k] for k in('bL','bR') if k in g])
LAS=(24,25,27,0,0);LASA=(34,35,37,0,0);JANT=(176,180,186,0,0);JANTK=(120,124,130,0,0);DISK=(92,91,90,0,0);IC=(12,12,14,0,0)
def cevir(K,pr,n,c,alt=None):
    """(x,r) kesitini dingil çevresinde döndürür; normaller kesitten yumuşak."""
    pr=np.array(pr,float);m=len(pr);t=np.gradient(pr,axis=0);nx,nr=t[:,1],-t[:,0];a=np.arange(n+1)/n*2*np.pi;ca,sa=np.cos(a),np.sin(a);P=[];N=[];C=[]
    for i in range(m):
        P.append(np.c_[np.full(n+1,pr[i,0]),pr[i,1]*ca,pr[i,1]*sa]);N.append(np.c_[np.full(n+1,nx[i]),nr[i]*ca,nr[i]*sa]);C+=[c[i] if isinstance(c,list) else c]*(n+1)
    P=np.concatenate(P);N=np.concatenate(N);o=[]
    for i in range(m-1):
        for j in range(n):
            q=i*(n+1)+j;w=q+n+1;e=[q,q+1,w+1,q,w+1,w];v=np.cross(P[q+1]-P[q],P[w+1]-P[q]);v=v if np.linalg.norm(v)>1e-9 else np.cross(P[w+1]-P[q],P[w]-P[q])
            if np.dot(v,N[q]+N[w])<0:e=[q,w+1,q+1,q,w,w+1]
            o+=e
    K.ekle(P,N,C,o)
def teker(R,x0,x1,stil,n=26,sade=False):
    """Dış yüzü +x'e bakan tekerlek: yuvarlak omuzlu lastik, jant çemberi, disk, derinlikli kollar."""
    K=Kur();g=x1-x0;rj=R*(.70 if stil!='kapak' else .64) if stil!='agir' else R*.62;X=lambda t:x1-g*t
    if sade:cevir(K,[(X(.98),rj),(X(1.),R*.88),(X(.90),R),(X(.10),R),(X(.02),R*.94),(X(.0),R*.86),(X(.08),rj)],n,[LAS,LAS,LASA,LASA,LAS,LASA,LAS])
    else:cevir(K,[(X(.98),rj),(X(1.),R*.86),(X(.96),R*.955),(X(.86),R),(X(.52),R*1.),(X(.50),R*.985),(X(.48),R),(X(.14),R),(X(.05),R*.955),(X(.0),R*.86),(X(.03),rj*1.03),(X(.10),rj)],n,[LAS,LAS,LAS,LASA,LASA,LAS,LASA,LASA,LAS,LASA,LAS,LAS])
    if stil=='agir':
        cevir(K,[(X(.04),rj*1.02),(X(.06),rj*.93),(X(.42),rj*.86),(X(.46),rj*.55),(X(.20),rj*.44),(X(.16),rj*.30),(X(.02),rj*.26),(X(.0),rj*.16),(X(0),.001)],n,[JANT,JANT,JANTK,JANT,JANT,JANT,JANTK,JANTK,JANTK])
        for i in range(8):
            a=i/8*2*np.pi;c=np.array([X(.435),0,0]);e=np.array([0,np.cos(a),np.sin(a)]);t=np.array([0,-np.sin(a),np.cos(a)]);r=rj*.71;h=rj*.085;K.dort([c+e*(r-h)-t*h,c+e*(r-h)+t*h,c+e*(r+h)+t*h,c+e*(r+h)-t*h],[1,0,0],IC)
        for i in range(10):
            a=(i+.5)/10*2*np.pi;e=np.array([0,np.cos(a),np.sin(a)])*rj*.37;K.kutu([X(.17),e[1]-.013,e[2]-.013],[X(.10),e[1]+.013,e[2]+.013],JANTK)
        return K.bitir()
    if stil=='kapak':
        cevir(K,[(X(.04),rj*1.03),(X(.02),rj*.96),(X(.10),rj*.90),(X(.02),rj*.62),(X(-.02),rj*.30),(X(-.05),rj*.16),(X(-.05),.001)],n,[JANTK,JANT,JANTK,JANT,JANT,JANT,JANT])
        for i in range(9):
            a=i/9*2*np.pi;e=np.array([0,np.cos(a),np.sin(a)]);t=np.array([0,-np.sin(a),np.cos(a)]);p=lambda r,s,x:np.array([X(x),0,0])+e*r*rj+t*s*rj;K.dort([p(.60,-.05,.005),p(.60,.05,.005),p(.84,.10,.06),p(.84,-.10,.06)],[1,0,0],IC)
        return K.bitir()
    cevir(K,[(X(.03),rj*1.03),(X(.02),rj*.975),(X(.07),rj*.93),(X(.125),rj*.90)],n,[JANT,JANT,JANTK,IC]);cevir(K,[(X(.132),rj*.92),(X(.132),.001)],n,IC);cevir(K,[(X(.12),rj*.74),(X(.12),rj*.34)],n,DISK)
    kol={'on':[(i/10,0,.055,.050) for i in range(10)],'bes':[(i/5,0,.15,.115) for i in range(5)],'cift':[(i/5+s*.030,s*.0,.062,.050) for i in range(5) for s in(-1,1)],'spor':[(i/7+s*.022,0,.050,.036) for i in range(7) for s in(-1,1)]}[stil]
    for f,_,g0,g1 in kol:
        a=f*2*np.pi;e=np.array([0,np.cos(a),np.sin(a)]);t=np.array([0,-np.sin(a),np.cos(a)]);p=lambda r,s,x:np.array([X(x),0,0])+e*r*rj+t*s*rj
        for (r0,h0,x0_),(r1,h1,x1_) in(((.12,g0*.9,.075),(.55,(g0+g1)/2,.062)),((.55,(g0+g1)/2,.062),(.955,g1*1.15,.02))):
            K.dort([p(r0,-h0,x0_),p(r0,h0,x0_),p(r1,h1,x1_),p(r1,-h1,x1_)],[1,0,0],JANT)
            for s in(-1,1):K.dort([p(r0,s*h0,x0_),p(r1,s*h1,x1_),p(r1,s*h1*.7,x1_+.05),p(r0,s*h0*.7,x0_+.05)],t*s,JANTK)
    cevir(K,[(X(.12),rj*.24),(X(.055),rj*.215),(X(.05),rj*.12),(X(.035),rj*.10),(X(.033),.001)],14,[JANTK,JANT,JANT,KOYU,KOYU])
    for i in range(5):
        a=(i+.5)/5*2*np.pi;e=np.array([0,np.cos(a),np.sin(a)])*rj*.165;K.kutu([X(.06),e[1]-.008,e[2]-.008],[X(.045),e[1]+.008,e[2]+.008],IC)
    return K.bitir()
STIL=dict(sedan='kapak',serce='kapak',station='kapak',hatch='on',poyraz='spor',devir='cift',modern='cift',suv='bes',cross='bes',ev='on',perf='spor',ticari='kapak',mini='cift',pikap='bes',arazi='bes',kupe='spor',kabrio='cift',kamyonet='bes',klasik0='kapak',makam0='on',limo0='on',taksi0='kapak',taksi1='on',polis='spor',polis2='bes',emektar='kapak',sehir='cift',taksi='cift',cross_='bes',kargo='kapak',dolmus='kapak',volt='on',makam='on',ucan='spor',klasik='kapak',otobus='agir',ambulans='kapak',limo='on',gt='spor',hyper='spor')
def stil(a):return 'agir' if a.startswith(('otobus','metrobus','kamyon')) and a!='kamyonet' or a.startswith('tir') else STIL.get(a,'kapak')
def tekerle(T,O):
    # trafikte sade lastik, oyuncuda dişli lastik
    for a,m in T.items():
        if m['k'][1]:continue
        for i,(n,x) in enumerate(m['g']):
            if not n.startswith('w'):continue
            q=x['p'];lo,hi=q.min(0),q.max(0);s=1 if lo[0]+hi[0]>0 else -1;R=(hi[1]-lo[1])/2;t=teker(R,*sorted((abs(lo[0]),abs(hi[0]))),stil(a),16 if stil(a)=='agir' else 18,True)
            if s<0:t['p'][:,0]*=-1;t['n'][:,0]=-t['n'][:,0];t['op']=t['op'].reshape(-1,3)[:,[0,2,1]].ravel()
            t['p']+=np.array([0,(lo[1]+hi[1])/2,(lo[2]+hi[2])/2],'f4');m['g'][i]=(n,t)
    for a,m in O.items():
        if m['k'][1]:continue
        q=m['tk']['p'];m['tk']=teker(q[:,1].max(),q[:,0].min(),q[:,0].max(),stil(a),32)
def isle(gir,cik):
    T=arac.oku('trafik',gir);O=arac.oku('oyuncu',gir);B=lambda r,g,b:(r,g,b,100,0)
    for m,by,sr,us,kr in((T['otobus0'],B(231,176,22),None,B(236,236,232),0),(T['otobus1'],B(196,44,34),None,B(236,236,232),0),(T['metrobus'],B(226,228,230),B(190,26,32),B(190,26,32),1),(O['otobus'],(128,128,128,255,0),None,None,0)):
        L_=m['f'][0];wz=m['f'][4];H=m['f'][5]*0+(3.1 if kr else 3.05);k=sadece_tr(m['g'][0][1]);degistir(m,otobus(H,L_,wz,by,sr,us,koruk=kr),otobus(H,L_,wz,by,sr,us,lod=True,koruk=kr),k)
    for a in[x for x in T if x[:4]=='kamy' and x[4:5]=='o' and x[6:].isdigit() or x[:3]=='tir']:
        m=T[a];g=m['g'][0][1];zf=m['f'][0]/2-.05 if a[:3]=='tir' else 4.30;zb=zf-1.85;t=g['p'][g['op']].reshape(-1,3,3);c=g['c'][g['op'][::3]];on=t[:,:,2].min(1)>zb-.02
        by=KABIN[a];h=t[on][:,:,1].max()
        kal=ayikla(g,lambda p,c:p[:,:,2].min(1)<zb-.02);boya=B(*by);yk=h if h>3.1 else 0;degistir(m,kabin(zf,boya,yk),kabin(zf,boya,yk,lod=True),sik(kal))
    # sabit renkli araçlarda gövde boyasını işaretle
    for a,m in T.items():
        if m['boyali'] or a=='metrobus' or a.startswith('otobus') or m['k'][1]:continue
        sy=collections.Counter()
        for n,x in m['g']:
            if n in('hood','dL','dR','fb','boot') or a.startswith(('kamyon','tir')) and n in('bL','rb'):sy.update(map(tuple,x['c'][x['n'][:,3]==0][:,:3].tolist()))
        al={q for q,_ in sy.most_common(5) if max(q)>110 or a in('makam0','panel0') and 20<max(q)<60 and q==sy.most_common(1)[0][0]}
        for n,x in m['g']+[('uz',m['uzak'])]:
            if n.startswith('w'):continue
            for q in al:x['c'][(x['c'][:,:3]==q).all(1)&(x['c'][:,3]==0)&(x['n'][:,3]==0),3]=100
    tekerle(T,O)
    for d,L in(('trafik',T),('oyuncu',O)):
        w=open(cik+'/'+d+'.bytes','wb');I=lambda i:w.write(struct.pack('<i',i))
        def S(s):b=s.encode();I(len(b));w.write(b)
        def M(m):I(len(m['p']));w.write(m['p'].astype('<f4').tobytes()+m['n'].tobytes()+m['c'].tobytes());I(len(m['op']));I(len(m['tr']));t='<u4' if len(m['p'])>65535 else '<u2';w.write(m['op'].astype(t).tobytes()+m['tr'].astype(t).tobytes())
        F=lambda *f:w.write(struct.pack('<%df'%len(f),*f));I(len(L))
        for a,m in L.items():
            S(a)
            if d=='trafik':I(m['boyali'])
            F(*m['f']);I(m['k'][0]);I(m['k'][1]);M(m['g'][0][1]);I(len(m['g'])-1)
            for n,x in m['g'][1:]:S(n);M(x)
            M(m['fren']);M(m['uzak'])
            if d=='oyuncu':
                M(m['tk'])
                if m['k'][1]:M(m['tka']);M(m['sur']);F(*m['q']);M(m['ag'])
                else:F(m['tx'])
        w.close()
    for a in('sedan','modern','poyraz','otobus0','metrobus','kamyon0','tir0'):print(a,len(T[a]['g'][-1][1]['op'])//3,sum(len(x['op'])//3 for _,x in T[a]['g']),len(T[a]['uzak']['op'])//3)
if __name__=='__main__':isle(sys.argv[1].rstrip('/')+'/',sys.argv[2])
