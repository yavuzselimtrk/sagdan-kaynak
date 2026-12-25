"""Oyunun araç dosyalarını düzenlenebilir .blend dosyalarına çevirir.

    python donustur.py <oyuncu.bytes ve trafik.bytes klasörü> <çıktı klasörü> [dosya adı ...]

Yakın model, onun trafikteki eşleri ve uzak modeller aynı .blend içinde durur."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import sagdan_kaynak as sk

# dosya: oyuncu anahtarı, trafik anahtarları (listede olmayan araç kendi adıyla eşleşir)
ES = dict(emektar=['sedan'], sehir=['hatch'], taksi=['modern', 'taksi0', 'taksi1'], klasik=['klasik0'], makam=['makam0'], minikam=['pikap'],
          pikap=[], volt=['ev'], limo=['limo0'], ambulans=['ambulans0'], otobus=['otobus0', 'otobus1'], dolmus=['minibus0', 'minibus1'], kargo=['panel0', 'panel1'],
          kurye=['moto0'], usta=['moto1'], super=['moto2'], boxer=['moto3'], crosm=['moto4'], hiper=['moto5'], cbs=['moto6'], naked=['moto7'],
          kamyon=['kamyon%d' % i for i in range(7)], tir=['tir0', 'tir1'])

# Yavuz'un gönderdiği modellerden gelen arabalar; kalanlar oyunun kodla üretilmiş ilk arabaları
YENI = set('emektar sehir poyraz devir mini minikam taksi klasik ralli makam kamyonet perf kupe gt hyper'.split())


def gruplar(O, T):
    G = {k: [t for t in v if t in T] for k, v in ES.items()}
    alinan = {t for v in G.values() for t in v}
    for k in list(O) + list(T):
        if k not in G and k not in alinan:
            G[k] = [k] if k in T else []
    return {k: v for k, v in G.items() if v or k in O}


def main(girdi, cikti, secim):
    O, T = (sk.bytes_oku(os.path.join(girdi, d + '.bytes'), d) for d in ('oyuncu', 'trafik'))
    for ad, tr in gruplar(O, T).items():
        if secim and ad not in secim:
            continue
        bpy.ops.wm.read_factory_settings(use_empty=True)
        L = ([('oyuncu', ad, O[ad])] if ad in O else []) + [('trafik', t, T[t]) for t in tr]
        m = L[0][2]
        tur = 'motosikletler' if m['k'][1] else 'arabalar' if ad in YENI else 'eski-arabalar' if ad in O and ad != 'otobus' else 'agir-ve-polis'
        for i, (d, a, m) in enumerate(L):
            sk.sahneye(d, a, m, gizli=i > 0)
        k = os.path.join(cikti, tur)
        os.makedirs(k, exist_ok=True)
        yol = os.path.join(k, ad + '.blend')
        bpy.ops.wm.save_as_mainfile(filepath=yol, compress=True)
        print('%s/%s: %s, %.1f MB' % (tur, ad, ' '.join('%s.%s' % x[:2] for x in L), os.path.getsize(yol) / 1e6), flush=True)


if __name__ == '__main__':
    main(sys.argv[1], sys.argv[2], sys.argv[3:])
