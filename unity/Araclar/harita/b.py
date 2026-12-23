import pyarrow.parquet as pq,shapely,collections
t=pq.read_table('seg.parquet').to_pylist()
q=shapely.box(28.914,41.014,28.921,41.020)
for r in t:
    g=shapely.from_wkb(r['geometry'])
    if r['class'] not in('residential','footway','steps') and g.intersects(q):print(r['class'],r['subclass'],(r['names'] or {}).get('primary'),[(f['values'],f['between']) for f in r['road_flags'] or []],[(f['value'],f['between']) for f in r['level_rules'] or []],[(a['access_type'],(a['when'] or {}).get('heading'),(a['when'] or {}).get('mode'),(a['when'] or {}).get('using')) for a in r['access_restrictions'] or []],round(g.length*1e5))
i=pq.read_table('infra.parquet').to_pylist();print(collections.Counter((r['subtype'],r['class']) for r in i).most_common(40))
for r in i:
    if r['class'] in('bridge','platform','bus_station','bus_stop') and shapely.from_wkb(r['geometry']).intersects(q):print(r['class'],r['names'] and r['names']['primary'],shapely.from_wkb(r['geometry']).geom_type)
b=pq.read_table('bina.parquet',columns=['height','num_floors','class','roof_shape']).to_pylist()
print(len(b),sum(r['height'] is not None for r in b),sum(r['num_floors'] is not None for r in b),collections.Counter(r['class'] for r in b).most_common(12))
for f in('su','arazi','ortu'):
    print(f,collections.Counter((r['subtype'],r.get('class')) for r in pq.read_table(f+'.parquet').to_pylist()).most_common(25))
