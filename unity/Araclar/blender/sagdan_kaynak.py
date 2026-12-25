"""Sağdan Kaynak araç modelleri: oyunun .bytes dosyaları <-> Blender.

Blender'da eklenti olarak kurulur (Düzenle > Tercihler > Eklentiler > Diskten kur) ve 3B görünümün
yan çubuğunda "Sağdan Kaynak" sekmesini açar; donustur.py ve aktar.py aynı işlevleri komut satırından kullanır.

Eksenler: oyunda x sağ, y yukarı, z ileri (sol el). Blender'da araç -Y'ye bakar, Z yukarıdır.
Dönüşüm (x,y,z) -> (-x,-z,y) aynalama içerir, bu yüzden üçgen yönleri de çevrilir."""
bl_info = {"name": "Sağdan Kaynak araçları", "author": "Sağdan Kaynak", "version": (1, 0, 0), "blender": (4, 2, 0),
           "location": "3B görünüm > Yan çubuk > Sağdan Kaynak", "category": "Import-Export"}
import math, os, struct
import bpy
import numpy as np
from mathutils import Matrix

# ---------------------------------------------------------------- .bytes

class Okuyucu:
    def __init__(s, yol):
        with open(yol, 'rb') as d:
            s.b = d.read()
        s.o = 0

    def tam(s):
        s.o += 4
        return struct.unpack_from('<i', s.b, s.o - 4)[0]

    def ondalik(s, n):
        s.o += 4 * n
        return struct.unpack_from('<%df' % n, s.b, s.o - 4 * n)

    def yazi(s):
        n = s.tam()
        s.o += n
        return s.b[s.o - n:s.o].decode('utf8')

    def _dizi(s, tur, n):
        a = np.frombuffer(s.b, tur, n, s.o)
        s.o += a.nbytes
        return a

    def orgu(s):
        n = s.tam()
        p = s._dizi('<f4', n * 3).reshape(-1, 3).copy()
        nn = s._dizi('i1', n * 4).reshape(-1, 4).copy()
        c = s._dizi('u1', n * 4).reshape(-1, 4).copy()
        a, b = s.tam(), s.tam()
        t = '<u4' if n > 65535 else '<u2'
        return dict(p=p, n=nn, c=c, op=s._dizi(t, a).astype('i4'), tr=s._dizi(t, b).astype('i4'))


def bytes_oku(yol, dosya):
    """dosya: 'oyuncu' ya da 'trafik'. Sıra korunur."""
    r = Okuyucu(yol)
    L = {}
    for _ in range(r.tam()):
        ad = r.yazi()
        boyali = r.tam() if dosya == 'trafik' else 1
        f = r.ondalik(8)
        k = (r.tam(), r.tam())
        g = [('', r.orgu())]
        for _ in range(r.tam()):
            q = r.yazi()
            g.append((q, r.orgu()))
        m = dict(boyali=boyali, f=f, k=k, g=g, fren=r.orgu(), uzak=r.orgu())
        if dosya == 'oyuncu':
            m['tk'] = r.orgu()
            if k[1]:
                m['tka'] = r.orgu()
                m['sur'] = r.orgu()
                m['q'] = r.ondalik(5)
                m['ag'] = r.orgu()
            else:
                m['tx'] = r.ondalik(1)[0]
        L[ad] = m
    if r.o != len(r.b):
        raise ValueError('%s: beklenmeyen dosya sonu' % yol)
    return L


def bytes_yaz(yol, dosya, L):
    gecici = yol + '.yeni'
    with open(gecici, 'wb') as w:
        def tam(i): w.write(struct.pack('<i', i))
        def ondalik(*f): w.write(struct.pack('<%df' % len(f), *f))
        def yazi(s):
            b = s.encode('utf8')
            tam(len(b))
            w.write(b)
        def orgu(m):
            n = len(m['p'])
            tam(n)
            w.write(m['p'].astype('<f4').tobytes() + m['n'].astype('i1').tobytes() + m['c'].astype('u1').tobytes())
            tam(len(m['op']))
            tam(len(m['tr']))
            t = '<u4' if n > 65535 else '<u2'
            w.write(m['op'].astype(t).tobytes() + m['tr'].astype(t).tobytes())
        tam(len(L))
        for ad, m in L.items():
            yazi(ad)
            if dosya == 'trafik':
                tam(m['boyali'])
            ondalik(*m['f'])
            tam(m['k'][0])
            tam(m['k'][1])
            orgu(m['g'][0][1])
            tam(len(m['g']) - 1)
            for n, x in m['g'][1:]:
                yazi(n)
                orgu(x)
            orgu(m['fren'])
            orgu(m['uzak'])
            if dosya == 'oyuncu':
                orgu(m['tk'])
                if m['k'][1]:
                    orgu(m['tka'])
                    orgu(m['sur'])
                    ondalik(*m['q'])
                    orgu(m['ag'])
                else:
                    ondalik(m['tx'])
    os.replace(gecici, yol)

# ---------------------------------------------------------------- adlar

PARCA = {'': 'Gövde', 'fb': 'Ön tampon', 'rb': 'Arka tampon', 'hood': 'Kaput', 'boot': 'Bagaj', 'dL': 'Kapı L', 'dR': 'Kapı R',
         'mL': 'Ayna L', 'mR': 'Ayna R', 'gf': 'Ön cam', 'gr': 'Arka cam', 'eg0': 'Fabrika egzozu', 'sp': 'Kanat', 'ust': 'Tavan üstü',
         'kutu': 'Kurye kutusu', 'egz': 'Egzoz', 'rd': 'Sürücü', 'wf': 'Ön teker', 'wr': 'Arka teker', 'gv': 'Boyalı gövde',
         'bL': 'Kasa L', 'bR': 'Kasa R', 'fr': 'Grenaj', 'tk': 'Depo'}
BOLUM = {'fren': 'Fren ışığı', 'uzak': 'Uzak', 'tk': 'Teker', 'tka': 'Arka teker', 'sur': 'Sürücü', 'ag': 'Yer gölgesi'}
# rgb, alfa, tür -> malzeme adı; listede olmayanlar renk koduyla adlanır
MALZEME = {(128, 128, 128, 255, 0): 'Boya', (13, 17, 21, 0, 1): 'Cam', (22, 23, 26, 0, 0): 'Koyu plastik', (40, 41, 44, 0, 0): 'Gri plastik',
           (172, 177, 184, 0, 0): 'Krom', (205, 212, 222, 0, 1): 'Far camı', (250, 250, 240, 0, 3): 'Far ışığı', (120, 10, 14, 0, 1): 'Stop camı',
           (225, 110, 20, 0, 0): 'Sinyal', (215, 215, 212, 0, 1): 'Beyaz lamba', (143, 176, 196, 0, 1): 'Ayna', (96, 98, 102, 0, 0): 'Metal',
           (15, 16, 18, 0, 0): 'Alt taban', (238, 238, 236, 0, 0): 'Plaka', (26, 72, 176, 0, 0): 'Plaka mavisi', (255, 198, 26, 100, 0): 'Taksi sarısı',
           (255, 36, 36, 0, 3): 'Fren ışığı', (255, 24, 20, 0, 3): 'Fren ışığı', (77, 77, 77, 0, 8): 'Yer gölgesi', (0, 0, 0, 0, 7): 'Yer ışığı'}
BOLUMLER = {'oyuncu': ('g', 'fren', 'uzak', 'tk', 'tka', 'sur', 'ag'), 'trafik': ('g', 'fren', 'uzak')}
F_AD = ('L', 'w', 'r', 'wr', 'wz', 'H', 'plakaY', 'pz')

# ---------------------------------------------------------------- malzeme

def _dogrusal(b):
    s = np.asarray(b, float) / 255
    return np.where(s <= .04045, s / 12.92, ((s + .055) / 1.055) ** 2.4)


def _bayt(l):
    l = np.clip(np.asarray(l, float), 0, 1)
    return np.round(np.where(l <= .0031308, l * 12.92, 1.055 * l ** (1 / 2.4) - .055) * 255).astype(int)


def _bsdf(mt):
    return next((n for n in mt.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None) if mt.use_nodes else None


def malzeme(k):
    """k: (r,g,b,alfa,tür); renk None ise köşe renginden okunan geçişli malzeme."""
    r, g, b, alfa, tur = k
    gecis = r is None
    for mt in bpy.data.materials:
        if mt.get('sk') == list(-1 if v is None else v for v in k):
            return mt
    ad = 'Geçişli renk (tür %d)' % tur if gecis else MALZEME.get(k) or ('Boya %d' % r if alfa == 255 else ('Sabit boya ' if alfa == 100 else 'Işık ' if tur == 3 else 'Parlak ' if tur == 1 else 'Renk ') + '%02x%02x%02x' % (r, g, b))
    mt = bpy.data.materials.new(ad)
    mt['sk'] = [-1 if v is None else v for v in k]
    mt['tur'] = tur
    mt['alfa'] = -1 if gecis else alfa
    mt.use_nodes = True
    s = _bsdf(mt)
    G = s.inputs
    if gecis:
        n = mt.node_tree.nodes.new('ShaderNodeVertexColor')
        n.layer_name = 'Renk'
        n.location = (-300, 200)
        mt.node_tree.links.new(n.outputs['Color'], G['Base Color'])
        G['Roughness'].default_value = .7
        renk = (.05, .05, .05)
    elif alfa == 255:  # rengi oyuncu seçer; dosyadaki renk yalnız Blender'da görünür
        mt['ton'] = [r, g, b]
        renk = tuple(np.clip(np.array([.45, .012, .015]) * r / 128, 0, 1))
    else:
        renk = tuple(_dogrusal((r, g, b)))
    G['Base Color'].default_value = (*renk, 1)
    mt.diffuse_color = (*renk, 1)
    if not gecis:
        G['Roughness'].default_value = .28 if alfa else .06 if tur == 1 else .5
        if alfa:
            G['Coat Weight'].default_value = 1
            G['Coat Roughness'].default_value = .04
        if k[:3] in ((172, 177, 184), (176, 180, 186)):
            G['Metallic'].default_value = 1
            G['Roughness'].default_value = .18
        if tur == 3:
            G['Emission Color'].default_value = (*renk, 1)
            G['Emission Strength'].default_value = 2
    return mt


def malzeme_kodu(mt):
    """Malzemeden (r,g,b,alfa,tür); geçişli malzemede renk None. Oyunda yeri olmayan ayarlar yok sayılır."""
    if mt is None:
        return (128, 128, 128, 0, 0)
    s = _bsdf(mt)
    l = s.inputs['Base Color'].default_value[:3] if s else mt.diffuse_color[:3]
    if 'tur' in mt:
        tur, alfa = int(mt['tur']), int(mt['alfa'])
        if alfa == -1:
            return (None, None, None, 0, tur)
    else:  # Blender'da sonradan eklenen malzeme
        alfa = 255 if mt.name.lower().startswith('boya') else 0
        tur = 3 if s and s.inputs['Emission Strength'].default_value > 0 and max(s.inputs['Emission Color'].default_value[:3]) > 0 else \
            1 if s and not alfa and s.inputs['Roughness'].default_value < .15 and s.inputs['Metallic'].default_value < .5 else 0
    if alfa == 255:
        return (*[int(v) for v in mt.get('ton', (128, 128, 128))], 255, tur)
    return (*[int(v) for v in _bayt(l)], alfa, tur)

# ---------------------------------------------------------------- .bytes -> Blender

CEVIR = np.array([[-1, 0, 0], [0, 0, -1], [0, 1, 0]], float)  # oyun -> Blender (satır: x,y,z)


def _ag(ad, m, t):
    """Üçgen listesinden Blender örgüsü; aynı yerdeki köşeler kaynatılır, normaller korunur."""
    t = t.reshape(-1, 3)[:, ::-1]
    p = m['p'] + 0.  # -0 ile 0 aynı köşe sayılsın
    _, ilk, es = np.unique(p, axis=0, return_index=True, return_inverse=True)
    v = es.ravel()[t]
    sag = (v[:, 0] != v[:, 1]) & (v[:, 1] != v[:, 2]) & (v[:, 0] != v[:, 2])
    t, v = t[sag], v[sag]
    V = p[ilk]
    # aynı üç köşeyi kullanan ikinci yüz (çift taraflı yüzey) kendi köşelerini alır
    _, i = np.unique(np.sort(v, 1), axis=0, return_index=True)
    ikiz = np.ones(len(v), bool)
    ikiz[i] = False
    if ikiz.any():
        n = ikiz.sum()
        V = np.r_[V, p[t[ikiz]].reshape(-1, 3)]
        v[ikiz] = np.arange(len(V) - 3 * n, len(V)).reshape(-1, 3)
    kul, v = np.unique(v, return_inverse=True)
    v = v.ravel()
    me = bpy.data.meshes.new(ad)
    n = len(t)
    me.vertices.add(len(kul))
    me.vertices.foreach_set('co', (V[kul] @ CEVIR.T).astype('f4').ravel())
    me.loops.add(n * 3)
    me.loops.foreach_set('vertex_index', v.astype('i4'))
    me.polygons.add(n)
    me.polygons.foreach_set('loop_start', np.arange(n, dtype='i4') * 3)
    k = np.c_[m['c'], m['n'][:, 3]].astype(int)[t]
    duz = (k == k[:, :1]).all((1, 2))
    kod = k[:, 0].copy()
    kod[~duz, :4] = -1
    ks, ix = np.unique(kod, axis=0, return_inverse=True) if n else (np.zeros((0, 5), int), np.zeros(0, int))
    for q in ks:
        me.materials.append(malzeme((None, None, None, 0, int(q[4])) if q[0] < 0 else tuple(int(z) for z in q)))
    me.polygons.foreach_set('material_index', ix.ravel().astype('i4'))
    me.update(calc_edges=True)
    if not duz.all():
        me.color_attributes.new('Renk', 'BYTE_COLOR', 'CORNER').data.foreach_set('color_srgb', (m['c'][t].reshape(-1, 4) / 255.).astype('f4').ravel())
    me.polygons.foreach_set('use_smooth', np.ones(n, bool))
    if n:
        N = m['n'][t].reshape(-1, 4)[:, :3] / 127. @ CEVIR.T
        N /= np.maximum(np.linalg.norm(N, axis=1, keepdims=True), 1e-9)
        me.normals_split_custom_set(N.tolist())
    return me


def _nesne(ad, me, kol, **oz):
    o = bpy.data.objects.new(ad, me)
    kol.objects.link(o)
    for k, v in oz.items():
        o[k] = v
    return o


def _kol(ad, ust):
    k = bpy.data.collections.new(ad)
    ust.children.link(k)
    return k


def _parca_adi(a):
    if a[:1] == 'w' and a not in ('wf', 'wr'):
        return 'Teker ' + a[1:]
    return PARCA.get(a, a)


def sahneye(dosya, ad, m, gizli=False):
    """Bir aracı sahneye kurar: ana koleksiyon altında Model, Yardımcı ve Uzak koleksiyonları."""
    ana = _kol('%s · %s' % ('Yakın' if dosya == 'oyuncu' else 'Trafik', ad), bpy.context.scene.collection)
    ana['sk_dosya'], ana['sk_ad'] = dosya, ad
    for n, v in zip(F_AD, m['f']):
        ana[n] = v
    ana['kasa'], ana['moto'], ana['boyali'] = *m['k'], m['boyali']
    if 'q' in m:
        ana['q'] = list(m['q'])
    if 'tx' in m:
        ana['tx'] = m['tx']
    ek = ' [%s]' % ad
    model, yard, uzak = (_kol(n + ek, ana) for n in ('Model', 'Yardımcı', 'Uzak'))

    def koy(kol, bolum, parca, sira, x, isim):
        for q in ('op', 'tr'):
            if q == 'tr' and not len(x['tr']):
                continue
            a = isim + (' ışık/gölge' if q == 'tr' and len(x['op']) else '') + ek
            o = _nesne(a, _ag(a, x, x[q]), yard if q == 'tr' else kol, bolum=bolum, parca=parca, sira=sira, saydam=int(q == 'tr'))
            if q == 'op':
                asil = o
        return asil

    for i, (a, x) in enumerate(m['g']):
        koy(model, 'g', a, i, x, _parca_adi(a))
    koy(yard, 'fren', '', 0, m['fren'], BOLUM['fren'])
    koy(uzak, 'uzak', '', 0, m['uzak'], BOLUM['uzak'])
    wr, wz = m['f'][3:5]
    if 'tx' in m:
        o = koy(model, 'tk', '', 0, m['tk'], 'Teker (asıl)')
        o.location = (-m['tx'], -wz, wr)
        for isim, x, y, d in (('ön sol', 1, -1, math.pi), ('arka sağ', -1, 1, 0), ('arka sol', 1, 1, math.pi)):
            c = _nesne('Teker %s (kopya)%s' % (isim, ek), o.data, model, kopya=1)
            c.location, c.rotation_euler = (x * m['tx'], y * wz, wr), (0, 0, d)
    elif 'tk' in m:
        koy(model, 'tk', '', 0, m['tk'], 'Ön teker').location = (0, -wz, wr)
        koy(model, 'tka', '', 0, m['tka'], 'Arka teker').location = (0, wz, wr)
        koy(model, 'sur', '', 0, m['sur'], 'Sürücü')
        koy(yard, 'ag', '', 0, m['ag'], BOLUM['ag'])
    lc = bpy.context.view_layer.layer_collection.children[ana.name]
    lc.exclude = gizli
    if not gizli:
        for k in (yard, uzak):
            lc.children[k.name].exclude = True
    return ana

# ---------------------------------------------------------------- Blender -> .bytes

BOS = dict(p=np.zeros((0, 3), 'f4'), n=np.zeros((0, 4), 'i1'), c=np.zeros((0, 4), 'u1'), op=np.zeros(0, 'i4'), tr=np.zeros(0, 'i4'))


def _koseler(o, dg, yerel=False):
    """Değiştiricileri uygulanmış nesnenin üçgen köşeleri: konum, normal+tür, renk (her üçgene üç satır)."""
    d = o.evaluated_get(dg)
    me = d.to_mesh()
    me.calc_loop_triangles()
    n = len(me.loop_triangles)
    if not n:
        d.to_mesh_clear()
        return None
    def al(kaynak, ad, boy, tur='i4'):
        a = np.empty(len(kaynak) * boy, tur)
        kaynak.foreach_get(ad, a)
        return a.reshape(-1, boy) if boy > 1 else a
    li = al(me.loop_triangles, 'loops', 3)
    vi = al(me.loop_triangles, 'vertices', 3)
    mi = al(me.loop_triangles, 'material_index', 1)
    p = al(me.vertices, 'co', 3, 'f4')[vi].reshape(-1, 3).astype(float)
    N = al(me.corner_normals, 'vector', 3, 'f4')[li].reshape(-1, 3).astype(float)
    M = np.eye(4) if yerel else np.array(o.matrix_world)
    if not np.allclose(M, np.eye(4), atol=1e-7):
        p = p @ M[:3, :3].T + M[:3, 3]
        N = N @ np.linalg.inv(M[:3, :3])
    N /= np.maximum(np.linalg.norm(N, axis=1, keepdims=True), 1e-9)
    ms = [malzeme_kodu(s.material) for s in o.material_slots] or [malzeme_kodu(None)]
    kod = np.array([[0 if v is None else v for v in k] for k in ms])[np.clip(mi, 0, len(ms) - 1)].repeat(3, 0)
    gec = np.array([k[0] is None for k in ms])[np.clip(mi, 0, len(ms) - 1)].repeat(3)
    if gec.any():
        r = me.color_attributes.get('Renk')
        if r is None or r.domain != 'CORNER':
            raise ValueError('%s: geçişli malzeme "Renk" köşe rengini istiyor' % o.name)
        kod[gec, :4] = np.round(al(r.data, 'color_srgb', 4, 'f4')[li].reshape(-1, 4)[gec] * 255)
    d.to_mesh_clear()
    ters = np.arange(n * 3).reshape(-1, 3)
    if np.linalg.det(M[:3, :3]) > 0:  # eksen çevrimi aynalar; nesne de aynalıysa ikisi birbirini götürür
        ters = ters[:, ::-1]
    ters = ters.ravel()
    return p[ters] @ CEVIR, np.c_[np.round(N[ters] @ CEVIR * 127), kod[ters, 4]].astype('i1'), kod[ters, :4].astype('u1')


def _orgu(op, tr):
    """Köşe listelerini ortak köşeli oyun örgüsüne indirger."""
    L = [x for x in op + tr if x]
    if not L:
        return dict(BOS)
    p, n, c = (np.concatenate(x) for x in zip(*L))
    p = p.astype('f4') + 0
    ham = np.c_[p.view('i4').reshape(-1, 3), n, c]
    _, i, j = np.unique(ham, axis=0, return_index=True, return_inverse=True)
    sira = np.argsort(i)  # köşeler ilk geçtikleri sırayla
    yeni = np.empty(len(i), 'i4')
    yeni[sira] = np.arange(len(i))
    j = yeni[j.ravel()]
    i = i[sira]
    a = sum(len(x[0]) for x in op if x)
    return dict(p=p[i], n=n[i], c=c[i], op=j[:a], tr=j[a:])


def koleksiyonlar():
    return [k for k in bpy.data.collections if 'sk_dosya' in k]


class _HepsiAcik:
    """Gizli koleksiyonlar değerlendirilmez; aktarım süresince hepsi açılır."""
    def __enter__(s):
        s.eski = []
        def gez(lc):
            s.eski.append((lc, lc.exclude))
            for x in lc.children:
                gez(x)
        for x in bpy.context.view_layer.layer_collection.children:
            gez(x)
        for lc, _ in s.eski:
            lc.exclude = False
        bpy.context.view_layer.update()
        return bpy.context.evaluated_depsgraph_get()

    def __exit__(s, *_):
        for lc, e in s.eski:  # üstü kapatmak altları da kapatır; sıra üstten alta
            lc.exclude = e


def _parcalar(ana):
    L = [o for o in ana.all_objects if o.type in ('MESH', 'CURVE') and not o.get('kopya')]
    for o in L:
        if 'bolum' not in o:  # elle eklenen nesne: aynı koleksiyondaki gövdeye katılır
            o['bolum'], o['parca'], o['sira'], o['saydam'] = 'g', '', 0, 0
    return L


def topla(ana, dg):
    """Ana koleksiyondan oyun aracı sözlüğü."""
    dosya = ana['sk_dosya']
    grup, sira, teker = {}, {}, {}
    for o in sorted(_parcalar(ana), key=lambda o: o.name):
        b, a = o['bolum'], o['parca']
        if b in ('tk', 'tka'):
            teker[b] = o
        x = _koseler(o, dg, yerel=b in ('tk', 'tka'))
        grup.setdefault((b, a), ([], []))[1 if o['saydam'] else 0].append(x)
        sira[(b, a)] = min(sira.get((b, a), 1 << 30), int(o['sira']))
    al = lambda b, a='': _orgu(*grup.get((b, a), ([], [])))
    f = [float(ana[n]) for n in F_AD]
    moto = int(ana['moto'])
    m = dict(boyali=int(ana['boyali']), k=(int(ana['kasa']), moto))
    adlar = sorted((a for b, a in grup if b == 'g' and a), key=lambda a: sira[('g', a)])
    m['g'] = [('', al('g'))] + [(a, al('g', a)) for a in adlar]
    m['fren'], m['uzak'] = al('fren'), al('uzak')
    if dosya == 'oyuncu':
        if 'tk' not in teker or (moto and 'tka' not in teker):
            raise ValueError('%s: teker nesnesi yok' % ana.name)
        yer = teker['tk'].matrix_world.translation
        def tut(yeni, eski):  # taşınmadıysa asıl sayı aynen kalsın
            return eski if abs(yeni - eski) < 1e-5 else float(yeni)
        f[3], f[4] = tut(yer.z, f[3]), tut(-yer.y, f[4])
        m['tk'] = al('tk')
        if moto:
            m['tka'], m['sur'], m['q'], m['ag'] = al('tka'), al('sur'), tuple(ana['q']), al('ag')
        else:
            m['tx'] = tut(-yer.x, float(ana['tx']))
    m['f'] = tuple(f)
    denetle(ana.name, m)
    return dosya, ana['sk_ad'], m


def denetle(ad, m):
    L = [(a or 'gövde', x) for a, x in m['g']] + [(b, m[b]) for b in ('fren', 'uzak', 'tk', 'tka', 'sur', 'ag') if b in m]
    for a, x in L:
        i = np.r_[x['op'], x['tr']]
        if len(i) and (i.max() >= len(x['p']) or not np.isfinite(x['p']).all()):
            raise ValueError('%s / %s: bozuk örgü' % (ad, a))
    for a, x in (L[0], ('uzak', m['uzak'])):
        if not len(x['op']):
            raise ValueError('%s / %s: boş' % (ad, a))


def hepsini_topla():
    with _HepsiAcik() as dg:
        return [topla(k, dg) for k in koleksiyonlar()]


def klasore_isle(klasor, araclar):
    """Araçları klasördeki oyuncu.bytes ve trafik.bytes içine yazar; adı olan değişir, olmayan eklenir."""
    for dosya in ('oyuncu', 'trafik'):
        y = {ad: m for d, ad, m in araclar if d == dosya}
        if y:
            yol = os.path.join(klasor, dosya + '.bytes')
            L = bytes_oku(yol, dosya)
            L.update(y)
            bytes_yaz(yol, dosya, L)

# ---------------------------------------------------------------- uzak ve trafik modellerini yakından üretme

def _seyrelt(o, hedef):
    """Kopya nesneyi hedef üçgen sayısına indirir; biçim ve malzeme sınırları elverdiğince korunur."""
    me = o.data
    me.calc_loop_triangles()
    n = len(me.loop_triangles)
    if n > hedef:
        d = o.modifiers.new('Seyrelt', 'DECIMATE')
        d.ratio = hedef / n
        d.use_collapse_triangulate = True
        dg = bpy.context.evaluated_depsgraph_get()
        yeni = bpy.data.meshes.new_from_object(o.evaluated_get(dg), depsgraph=dg)
        o.modifiers.clear()
        o.data = yeni
        bpy.data.meshes.remove(me)
        a = o.data.attributes.get('custom_normal')
        if a:
            o.data.attributes.remove(a)
        o.data.shade_smooth()
        o.data.set_sharp_from_angle(angle=math.radians(38))


def _birlestir(ad, parcalar, kol):
    """[(nesne, matris)] -> tek nesne (yeni örgü)."""
    import bmesh
    bm = bmesh.new()
    ms = []
    for o, M in parcalar:
        me = o.data.copy()
        me.transform(M)
        if M.determinant() < 0:
            me.flip_normals()
        es = []
        for s in o.material_slots:
            if s.material not in ms:
                ms.append(s.material)
            es.append(ms.index(s.material))
        es = np.array(es or [0], 'i4')
        ix = np.empty(len(me.polygons), 'i4')
        me.polygons.foreach_get('material_index', ix)
        me.polygons.foreach_set('material_index', es[np.clip(ix, 0, len(es) - 1)])
        bm.from_mesh(me)
        bpy.data.meshes.remove(me)
    me = bpy.data.meshes.new(ad)
    bm.to_mesh(me)
    bm.free()
    for x in ms:
        me.materials.append(x)
    o = bpy.data.objects.new(ad, me)
    kol.objects.link(o)
    return o


def _degistir(eski, yeni):
    """eski nesnenin örgüsünü yeni nesneninkiyle değiştirir; yeni nesne silinir."""
    me = eski.data
    ad = me.name
    eski.data = yeni.data
    eski.matrix_world = Matrix()
    bpy.data.objects.remove(yeni)
    if not me.users:
        bpy.data.meshes.remove(me)
    eski.data.name = ad


def _asil(ana, bolum):
    return [o for o in ana.all_objects if o.type == 'MESH' and o.get('bolum') == bolum and not o.get('saydam')]


def uzak_yenile(ana):
    """Uzak modeli, gövde parçaları ve tekerlerden aynı üçgen bütçesiyle yeniden üretir. Yalnız araba ve ağır araç:
    motosiklet yüzlerce kopuk parçadan oluştuğu için bu kadar az üçgende biçimi bozuluyor."""
    if int(ana['moto']):
        return False
    with _HepsiAcik():
        eski = _asil(ana, 'uzak')[0]
        L = _asil(ana, 'g') + _asil(ana, 'tk') + [o for o in ana.all_objects if o.get('kopya')]
        y = _birlestir('gecici', [(o, o.matrix_world.copy()) for o in L], eski.users_collection[0])
        _seyrelt(y, len(eski.data.polygons))
        _degistir(eski, y)
    return True


def trafik_yenile(yakin, trafik):
    """Trafikteki arabanın parçalarını yakın modelden, kendi üçgen bütçesiyle yeniden üretir. Tekerler ve arka plaka
    trafikteki hâliyle kalır; boyası sabit araçta (makam, taksi) sabit renk korunur."""
    if int(yakin['moto']):
        return False
    import bmesh
    with _HepsiAcik():
        K, E = ({}, {})
        for D, ana in ((K, yakin), (E, trafik)):
            for o in _asil(ana, 'g'):
                D.setdefault(o['parca'], []).append(o)
        for a, b in (('eg0', 'rb'), ('sp', 'boot')):  # trafikte ayrı parça değildir
            if a in K and a not in E:
                K.setdefault(b if b in E else '', []).extend(K.pop(a))
        sabit = next((s.material for o in E[''] for s in o.material_slots if s.material and s.material.get('alfa') == 100), None)
        for a, (eski, *fazla) in E.items():
            if a not in K:
                continue
            hedef = sum(len(o.data.polygons) for o in (eski, *fazla))
            y = _birlestir('gecici', [(o, o.matrix_world.copy()) for o in K[a]], eski.users_collection[0])
            _seyrelt(y, hedef)
            if not a:  # arka plaka
                p = _birlestir('plaka', [(eski, eski.matrix_world.copy())], eski.users_collection[0])
                es = {i for i, m in enumerate(p.data.materials) if m and tuple(m.get('sk', ())) in {(26, 27, 30, 0, 0), (238, 238, 236, 0, 0), (26, 72, 176, 0, 0)}}
                bm = bmesh.new()
                bm.from_mesh(p.data)
                bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index not in es or f.calc_center_median().y < 0], context='FACES')
                bm.to_mesh(p.data)
                bm.free()
                z = _birlestir('gecici', [(y, Matrix()), (p, Matrix())], eski.users_collection[0])
                for o in (y, p):
                    me = o.data
                    bpy.data.objects.remove(o)
                    bpy.data.meshes.remove(me)
                y = z
            if sabit:
                for i, m in enumerate(y.data.materials):
                    if m and m.get('alfa') == 255:
                        y.data.materials[i] = sabit
            _degistir(eski, y)
            for o in fazla:
                bpy.data.objects.remove(o)
    return True


def hepsini_yenile():
    """Dosyadaki trafik ve uzak modelleri yakındaki modelden yeniler; yenilenen koleksiyonların adını döndürür."""
    K = koleksiyonlar()
    yakin = next((k for k in K if k['sk_dosya'] == 'oyuncu'), None)
    L = []
    for k in K:
        if yakin and k != yakin:
            trafik_yenile(yakin, k)
        if uzak_yenile(k):
            L.append(k.name)
    return L

# ---------------------------------------------------------------- arayüz

class SK_OT_aktar(bpy.types.Operator):
    bl_idname = 'sk.aktar'
    bl_label = 'Oyuna aktar'
    bl_description = 'Bu dosyadaki araçları seçilen klasördeki oyuncu.bytes ve trafik.bytes içine yazar'
    directory: bpy.props.StringProperty(subtype='DIR_PATH')

    def invoke(self, context, event):
        context.window_manager.fileselect_add(self)
        return {'RUNNING_MODAL'}

    def execute(self, context):
        try:
            if context.object and context.object.mode != 'OBJECT':
                bpy.ops.object.mode_set(mode='OBJECT')
            L = hepsini_topla()
            klasore_isle(self.directory, L)
        except (ValueError, OSError) as h:
            self.report({'ERROR'}, str(h))
            return {'CANCELLED'}
        self.report({'INFO'}, 'Aktarıldı: ' + ', '.join('%s/%s' % x[:2] for x in L))
        return {'FINISHED'}


class SK_OT_uzak(bpy.types.Operator):
    bl_idname = 'sk.uzak'
    bl_label = 'Trafik ve uzak modelleri yenile'
    bl_description = 'Yakın modeldeki değişikliği trafikteki ve uzaktaki sade modellere taşır (motosiklet hariç)'
    bl_options = {'UNDO'}

    def execute(self, context):
        L = hepsini_yenile()
        self.report({'INFO'} if L else {'WARNING'}, 'Yenilendi: ' + ', '.join(L) if L else 'Motosiklette sade modeller elle düzenlenir')
        return {'FINISHED'}


class SK_PT_panel(bpy.types.Panel):
    bl_label = 'Sağdan Kaynak'
    bl_space_type = 'VIEW_3D'
    bl_region_type = 'UI'
    bl_category = 'Sağdan Kaynak'

    def draw(self, context):
        y = self.layout
        for k in koleksiyonlar():
            y.label(text=k.name, icon='AUTO')
        y.operator('sk.uzak', icon='MOD_DECIM')
        y.operator('sk.aktar', icon='EXPORT')


SINIF = (SK_OT_aktar, SK_OT_uzak, SK_PT_panel)


def register():
    for s in SINIF:
        bpy.utils.register_class(s)


def unregister():
    for s in reversed(SINIF):
        bpy.utils.unregister_class(s)


if __name__ == '__main__':
    register()
