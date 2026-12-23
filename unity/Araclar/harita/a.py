import pyarrow.parquet as pq,shapely,collections,json
t=pq.read_table('seg.parquet').to_pylist();print(t[0].keys())
c=collections.Counter()
nm=collections.defaultdict(float);rt=collections.defaultdict(float)
for r in t:
    c[(r['subtype'],r['class'])]+=1
    if r['class'] in('motorway','trunk'):
        g=shapely.from_wkb(r['geometry']);n=(r['names'] or {}).get('primary');nm[(r['class'],r['subclass'],n)]+=g.length*100
        for q in r['routes'] or []:rt[(q['network'],q['ref'],q['name'])]+=g.length*100
print(c.most_common(50))
for k,v in sorted(nm.items(),key=lambda x:-x[1])[:60]:print(round(v,1),k)
print(sorted(rt.items(),key=lambda x:-x[1])[:25])
for r in t:
    if r['class']=='motorway':print({k:v for k,v in r.items() if k!='geometry'});break
