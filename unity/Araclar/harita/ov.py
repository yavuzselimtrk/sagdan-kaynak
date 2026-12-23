import sys,re,requests,io,time,pyarrow as pa,pyarrow.parquet as pq,pyarrow.compute as pc
from concurrent.futures import ThreadPoolExecutor
B='https://overturemaps-us-west-2.s3.amazonaws.com/';REL='release/2026-12-16.0/'
S=requests.Session();S.mount('https://',requests.adapters.HTTPAdapter(pool_maxsize=40,max_retries=5))
class F(io.RawIOBase):
    def __init__(s,k,n):s.k=k;s.n=n;s.p=0
    def seekable(s):return True
    def readable(s):return True
    def tell(s):return s.p
    def seek(s,o,w=0):s.p=o if w==0 else s.p+o if w==1 else s.n+o;return s.p
    def read(s,n=-1):
        if n<0:n=s.n-s.p
        if n<=0:return b''
        for t in range(6):
            try:
                r=S.get(B+s.k,headers={'Range':f'bytes={s.p}-{s.p+n-1}'},timeout=120);r.raise_for_status();break
            except Exception as e:
                if t==5:raise
                time.sleep(1+t)
        s.p+=len(r.content);return r.content
    def readinto(s,b):d=s.read(len(b));b[:len(d)]=d;return len(d)
def ls(p):
    o=[];t=''
    while 1:
        q={'list-type':2,'prefix':REL+p}
        if t:q['continuation-token']=t
        x=S.get(B,params=q).text
        o+=[(k,int(z)) for k,z in re.findall(r'<Key>(.*?)</Key>.*?<Size>(\d+)</Size>',x)]
        m=re.search(r'<NextContinuationToken>(.*?)<',x)
        if not m:return o
        t=m[1]
def run(prefix,bb,cols,out):
    x0,y0,x1,y1=bb;fs=ls(prefix);print(len(fs),'files',flush=True)
    def foot(f):
        pf=pq.ParquetFile(F(*f),pre_buffer=False);md=pf.metadata;ix=None;r=[]
        names={md.row_group(0).column(i).path_in_schema:i for i in range(md.num_columns)} if md.num_row_groups else {}
        for g in range(md.num_row_groups):
            rg=md.row_group(g);st={c:rg.column(names['bbox.'+c]).statistics for c in('xmin','xmax','ymin','ymax')}
            if st['xmin'].min<=x1 and st['xmax'].max>=x0 and st['ymin'].min<=y1 and st['ymax'].max>=y0:r.append(g)
        return f,md,r
    with ThreadPoolExecutor(24) as ex:H=[h for h in ex.map(foot,fs) if h[2]]
    jobs=[(f,md,g) for f,md,r in H for g in r];print(len(jobs),'row groups',flush=True)
    def rd(j):
        f,md,g=j;t=pq.ParquetFile(F(*f),metadata=md,pre_buffer=True).read_row_group(g,columns=cols+['bbox']);b=t['bbox'].combine_chunks()
        fl=lambda n:pc.struct_field(b,n)
        m=pc.and_(pc.and_(pc.less_equal(fl('xmin'),x1),pc.greater_equal(fl('xmax'),x0)),pc.and_(pc.less_equal(fl('ymin'),y1),pc.greater_equal(fl('ymax'),y0)))
        return t.filter(m)
    with ThreadPoolExecutor(8) as ex:T=list(ex.map(rd,jobs))
    t=pa.concat_tables(T);pq.write_table(t,out);print(out,t.num_rows)
BB=(28.70,40.95,29.42,41.27)
if __name__=='__main__':
    w=sys.argv[1]
    if w=='seg':run('theme=transportation/type=segment/',BB,['id','geometry','subtype','class','subclass','names','connectors','routes','road_flags','level_rules','access_restrictions','subclass_rules','speed_limits','width_rules'],'seg.parquet')
    if w=='bina':run('theme=buildings/type=building/',BB,['id','geometry','subtype','class','names','height','num_floors','roof_shape','facade_color'],'bina.parquet')
    if w=='infra':run('theme=base/type=infrastructure/',BB,['id','geometry','subtype','class','names'],'infra.parquet')
    if w=='su':run('theme=base/type=water/',BB,['id','geometry','subtype','class'],'su.parquet')
    if w=='arazi':run('theme=base/type=land_use/',BB,['id','geometry','subtype','class','names'],'arazi.parquet');run('theme=base/type=land_cover/',BB,['id','geometry','subtype'],'ortu.parquet')
