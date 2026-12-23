import re,base64,io
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer
from fontTools import merge
s=open('/home/user/sagdan-kaynak/index.html',encoding='utf8').read()
b=re.findall(r'url\(data:font/woff2;base64,([^)]+)\)',s)
for w,n in((800,'Kalin'),(600,'Orta')):
    ps=[]
    for i,x in enumerate(b):
        f=TTFont(io.BytesIO(base64.b64decode(x)));f=instancer.instantiateVariableFont(f,{'wght':w});f.flavor=None
        for t in('GPOS','GSUB','GDEF','STAT','MVAR','HVAR','avar'):
            if t in f:del f[t]
        p=f'/tmp/w/f{w}_{i}.ttf';f.save(p);ps.append(p)
    m=merge.Merger().merge(ps)
    for r in m['name'].names:
        if r.nameID in(1,4,16):r.string='Overpass '+n
        if r.nameID==6:r.string='Overpass-'+n
    m.save(f'/home/user/sagdan-kaynak/unity/Assets/Resources/Yazi/Overpass-{n}.ttf')
    c=m.getBestCmap();print(n,len(c),[ch for ch in 'ĞÜŞİÖÇğüşıöç₺−×’…♪◄►' if ord(ch) not in c])
