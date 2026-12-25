"""Blender dosyalarındaki araçları oyun dosyalarına işler.

    python aktar.py <temel klasör> <çıktı klasörü> <.blend dosyası ya da klasörü> ...

Temel klasördeki oyuncu.bytes ve trafik.bytes değişmez; .blend dosyalarında olmayan araçlar çıktıya aynen geçer."""
import glob, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import sagdan_kaynak as sk


def main(temel, cikti, yollar):
    if os.path.abspath(temel) == os.path.abspath(cikti):
        sys.exit('Çıktı klasörü temel klasörden farklı olmalı')
    B = []
    for y in yollar:
        B += sorted(glob.glob(os.path.join(y, '**', '*.blend'), recursive=True)) if os.path.isdir(y) else [y]
    D = {d: sk.bytes_oku(os.path.join(temel, d + '.bytes'), d) for d in ('oyuncu', 'trafik')}
    gorulen = {}
    for b in B:
        bpy.ops.wm.open_mainfile(filepath=os.path.abspath(b), load_ui=False, use_scripts=False)
        for d, ad, m in sk.hepsini_topla():
            if (d, ad) in gorulen:
                sys.exit('%s/%s iki dosyada var: %s, %s' % (d, ad, gorulen[d, ad], b))
            gorulen[d, ad] = b
            D[d][ad] = m
    os.makedirs(cikti, exist_ok=True)
    for d, L in D.items():
        sk.bytes_yaz(os.path.join(cikti, d + '.bytes'), d, L)
    print('%d dosyadan %d araç işlendi: %s' % (len(B), len(gorulen), cikti))


if __name__ == '__main__':
    main(sys.argv[1], sys.argv[2], sys.argv[3:])
