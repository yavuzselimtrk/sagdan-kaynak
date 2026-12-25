"""Ters bakan kaporta yüzlerini dışarı çevirir: python yuzcevir.py <dosya.blend ...>
Arkası dışarıdan görünen ama önü görünmeyen yüz oyunda delik ya da koyu benek olur. Dosyanın üstüne yazar."""
import sys
import bpy
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree

_i = np.arange(64) + .5
_z = 1 - 2 * _i / 64
YON = np.c_[np.sqrt(1 - _z * _z) * np.cos(_i * 2.39996), np.sqrt(1 - _z * _z) * np.sin(_i * 2.39996), _z]


def agac(L):
    V, F = [], []
    for o in L:
        n = len(V)
        V += [o.matrix_world @ v.co for v in o.data.vertices]
        F += [[i + n for i in p.vertices] for p in o.data.polygons]
    return BVHTree.FromPolygons(V, F)


def acik(t, c, n):
    """Yüzün bu yanından gökyüzünü görme oranı."""
    D = YON[YON @ np.array(n) > .1]
    return sum(t.ray_cast(c + n * 3e-4, Vector(d), 4)[2] is None for d in D) / max(1, len(D))


def cevir(o, t):
    me, w = o.data, o.matrix_world
    r = w.to_3x3()
    ters = []
    for p in me.polygons:
        c, n = w @ p.center, (r @ p.normal).normalized()
        arka = acik(t, c, -n)
        if arka > .06 and arka > acik(t, c, n) * 2 + .03:
            ters.append(p.index)
    if not ters:
        return 0
    kose = [k.vector.copy() for k in me.corner_normals]
    for f in ters:
        p = me.polygons[f]
        L = [-kose[i] for i in p.loop_indices]  # flip() köşe sırasını ilk köşe sabit kalacak biçimde ters çevirir
        p.flip()
        L = [L[0]] + L[:0:-1]
        for i, n in zip(p.loop_indices, L):
            kose[i] = n
    me.update()
    me.normals_split_custom_set([k[:] for k in kose])
    return len(ters)


if __name__ == '__main__':
    for yol in sys.argv[1:]:
        bpy.ops.wm.open_mainfile(filepath=yol, load_ui=False)
        ana = next(k for k in bpy.data.collections if k.get('sk_dosya') == 'oyuncu')
        L = [o for o in ana.all_objects if o.type == 'MESH' and o.get('bolum') in ('g', 'tk', 'tka')]
        t = agac(L)
        s = [(o.name, cevir(o, t), len(o.data.polygons)) for o in L if o['bolum'] == 'g' and not o.get('saydam')]
        print('CEVIR', yol.split('/')[-1], [x for x in s if x[1]])
        bpy.ops.wm.save_as_mainfile(filepath=yol, compress=True)
