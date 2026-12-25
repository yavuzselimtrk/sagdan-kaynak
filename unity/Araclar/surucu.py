"""surucu.js çıktısındaki sürücüleri oyuncu.bytes içindeki motosikletlere yerleştirir.
Kullanım: python3 surucu.py oyuncu.bytes suruculer.bin [araç=sürücü ...]   (ör. ninja=sport)
Kaskın kabuğu eski oyunda 8 türüyle (parlak boya) çizilir; Unity'de 8 saydam gölgedir, kask görünmez kalır. Burada düz yüzeye çevrilir."""
import struct, sys
import numpy as np
ES = dict(naked='naked', kurye='kurye', crosm='cross', chop='chopper', super='sport', kasir='tur')

class O:
    def __init__(s, b): s.b, s.o = b, 0
    def i(s): s.o += 4; return struct.unpack_from('<i', s.b, s.o - 4)[0]
    def yazi(s): n = s.i(); s.o += n; return s.b[s.o - n:s.o].decode()
    def orgu(s):
        a = s.o; n = s.i(); s.o += n * 20; q = s.i() + s.i(); s.o += q * (4 if n > 65535 else 2); return s.b[a:s.o]

def duzelt(m):
    n = struct.unpack_from('<i', m)[0]; t = np.dtype('<u4' if n > 65535 else '<u2'); k = 4 + n * 20
    nr = np.frombuffer(m, 'i1', n * 4, 4 + n * 12).reshape(-1, 4).copy(); a, b = struct.unpack_from('<ii', m, k)
    op = np.frombuffer(m, t, a, k + 8); tr = np.frombuffer(m, t, b, k + 8 + a * t.itemsize).reshape(-1, 3)
    kask = nr[tr[:, 0], 3] == 8; nr[nr[:, 3] == 8, 3] = 0; op = np.concatenate([op, tr[kask].ravel()]); tr = tr[~kask].ravel()
    return m[:4 + n * 12] + nr.tobytes() + m[4 + n * 16:k] + struct.pack('<ii', len(op), len(tr)) + op.tobytes() + tr.tobytes(), int(kask.sum()), (a + b) // 3

if __name__ == '__main__':
    yol, sur = sys.argv[1:3]; es = {**ES, **dict(x.split('=') for x in sys.argv[3:])}
    r = O(open(sur, 'rb').read()); S = {}
    for _ in range(r.i()):
        k = r.yazi(); S[k], c, t = duzelt(r.orgu()); print(f'{k}: {t} üçgen, {c} kask üçgeni düzeltildi')
    r = O(open(yol, 'rb').read()); c = [r.b[:4]]
    for _ in range(r.i()):
        a = r.o; k = r.yazi(); r.o += 32; r.i(); moto = r.i(); r.orgu()
        for _ in range(r.i()): r.yazi(); r.orgu()
        r.orgu(); r.orgu(); r.orgu()
        if not moto: r.o += 4; c.append(r.b[a:r.o]); continue
        r.orgu(); c.append(r.b[a:r.o]); r_ = r.orgu(); c.append(S[es[k]] if k in es else r_); print(k, '<-', es.get(k, 'aynı'))
        a = r.o; r.o += 20; r.orgu(); c.append(r.b[a:r.o])
    assert r.o == len(r.b), 'dosya biçimi beklenenden farklı'
    open(yol, 'wb').write(b''.join(c))
