"""Bir .blend dosyasındaki yakın modelin görüntüsünü çizer: python onizle.py <dosya.blend> <çıktı.png> [açı] [koleksiyon başı] [Model|Uzak]"""
import math, sys
import bpy
from mathutils import Vector


def main(dosya, cikti, aci=35., bas='', bolum='Model'):
    bpy.ops.wm.open_mainfile(filepath=dosya, load_ui=False, use_scripts=False)
    sc = bpy.context.scene
    ust = bpy.context.view_layer.layer_collection.children
    sec = next((k for k in ust if k.name.startswith(bas)), ust[0])
    for k in ust:
        k.exclude = k != sec
    for k in sec.children:
        k.exclude = not k.name.startswith(bolum)
    bpy.context.view_layer.update()
    N = [o.matrix_world @ Vector(c) for o in bpy.context.view_layer.objects if o.type == 'MESH' for c in o.bound_box]
    a, b = (Vector([f(v[i] for v in N) for i in range(3)]) for f in (min, max))
    orta, boy = (a + b) / 2, (b - a).length
    zemin = bpy.data.meshes.new('zemin')
    zemin.from_pydata([(-60, -60, 0), (60, -60, 0), (60, 60, 0), (-60, 60, 0)], [], [(0, 1, 2, 3)])
    m = bpy.data.materials.new('zemin')
    m.use_nodes = True
    m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (.22, .23, .25, 1)
    zemin.materials.append(m)
    sc.collection.objects.link(bpy.data.objects.new('zemin', zemin))
    w = bpy.data.worlds.new('gök')
    w.use_nodes = True
    w.node_tree.nodes['Background'].inputs[0].default_value = (.62, .72, .85, 1)
    w.node_tree.nodes['Background'].inputs[1].default_value = .7
    sc.world = w
    for yer, guc, en in (((3, -4, 6), 500, 4), ((-5, -1, 4), 260, 3), ((1, 6, 4), 260, 5)):
        i = bpy.data.lights.new('ışık', 'AREA')
        i.energy, i.size = guc * (boy / 4.5) ** 2, en
        o = bpy.data.objects.new('ışık', i)
        o.location = orta + Vector(yer) * (boy / 4.5)
        o.rotation_euler = (orta - o.location).to_track_quat('-Z', 'Y').to_euler()
        sc.collection.objects.link(o)
    k = bpy.data.objects.new('kamera', bpy.data.cameras.new('kamera'))
    k.data.lens = 60
    r = math.radians(float(aci))
    k.location = orta + Vector((math.sin(r), -math.cos(r), .28)) * boy * 1.62
    k.rotation_euler = (orta - k.location).to_track_quat('-Z', 'Y').to_euler()
    sc.collection.objects.link(k)
    sc.camera = k
    sc.render.engine = 'CYCLES'
    sc.cycles.samples = 16
    sc.cycles.use_denoising = True
    sc.cycles.max_bounces = 4
    sc.view_settings.view_transform = 'AgX'
    sc.render.resolution_x, sc.render.resolution_y = 640, 400
    sc.render.filepath = cikti
    bpy.ops.render.render(write_still=True)


if __name__ == '__main__':
    main(*sys.argv[1:])
