"""trafik/oyuncu.bytes içindeki bir aracı önizleme dosyasına yazar: python3 arac.py oyuncu poyraz"""
import struct,sys,numpy as np
D='/home/user/sagdan-kaynak/unity/Assets/Resources/Veri/'
class R:
    def __init__(s,f):s.b=open(f,'rb').read();s.o=0
    def I(s):s.o+=4;return struct.unpack_from('<i',s.b,s.o-4)[0]
    def F(s,n):s.o+=4*n;return struct.unpack_from('<%df'%n,s.b,s.o-4*n)
    def Y(s):n=s.I();s.o+=n;return s.b[s.o-n:s.o].decode()
    def M(s):
        n=s.I();o=s.o;p=np.frombuffer(s.b,'<f4',n*3,o).reshape(-1,3);o+=n*12;nn=np.frombuffer(s.b,'i1',n*4,o).reshape(-1,4);o+=n*4;c=np.frombuffer(s.b,'u1',n*4,o).reshape(-1,4);o+=n*4;a,t=struct.unpack_from('<ii',s.b,o);o+=8;w=4 if n>65535 else 2;op=np.frombuffer(s.b,'<u%d'%w,a,o).astype('i4');o+=a*w;tr=np.frombuffer(s.b,'<u%d'%w,t,o).astype('i4');o+=t*w;s.o=o;return dict(p=p.copy(),n=nn.copy(),c=c.copy(),op=op,tr=tr)
    def A(s):
        f=s.F(8);k=(s.I(),s.I());g=[('',s.M())]
        for _ in range(s.I()):q=s.Y();g.append((q,s.M()))
        return dict(f=f,k=k,g=g,fren=s.M(),uzak=s.M())
def oku(d,yol=D):
    r=R(yol+d+'.bytes');L={}
    for _ in range(r.I()):
        ad=r.Y();b=r.I() if d=='trafik' else 1;m=r.A();m['boyali']=b
        if d=='oyuncu':
            m['tk']=r.M()
            if m['k'][1]:m['tka']=r.M();m['sur']=r.M();m['q']=r.F(5);m['ag']=r.M()
            else:m['tx']=r.F(1)[0]
        L[ad]=m
    return L
def birles(l):
    o=0;P=[];N=[];C=[];O=[];T=[]
    for m in l:P.append(m['p']);N.append(m['n']);C.append(m['c']);O.append(m['op']+o);T.append(m['tr']+o);o+=len(m['p'])
    return dict(p=np.concatenate(P),n=np.concatenate(N),c=np.concatenate(C),op=np.concatenate(O),tr=np.concatenate(T))
def yaz(f,L):
    with open(f,'wb') as w:
        w.write(struct.pack('<i',len(L)))
        for m,q in L:
            w.write(struct.pack('<i',len(m['p']))+m['p'].astype('<f4').tobytes()+m['n'].tobytes()+m['c'].tobytes()+struct.pack('<iii',len(m['op']),len(m['tr']),0)+m['op'].astype('<i4').tobytes()+m['tr'].astype('<i4').tobytes()+struct.pack('<3f',*q))
if __name__=='__main__':
    d=sys.argv[1];L=oku(d,sys.argv[3] if len(sys.argv)>3 else D)
    for a in sys.argv[2].split(','):
        m=L[a];g=[(birles([x for _,x in m['g']]),(0,0,0))]
        if d=='oyuncu' and not m['k'][1]:
            for s in(-1,1):
                for z in(-1,1):
                    t={k:v.copy() for k,v in m['tk'].items()}
                    if s<0:t['p'][:,[0,2]]*=-1;t['n'][:,[0,2]]=-t['n'][:,[0,2]]
                    g.append((t,(s*m['tx'],m['f'][3],z*m['f'][4])))
        yaz('/tmp/w/ar_'+a+'.bin',g)
