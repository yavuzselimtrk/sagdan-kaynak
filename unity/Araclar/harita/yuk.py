# yükseklik karoları z13
import requests,numpy as np,io,math
from PIL import Image
from concurrent.futures import ThreadPoolExecutor
z=13;n=2**z
def t(lo,la):return (lo+180)/360*n,(1-math.asinh(math.tan(math.radians(la)))/math.pi)/2*n
x0,y1=map(int,t(28.70,40.94));x1,y0=map(int,t(29.40,41.28))
def g(k):
    r=requests.get(f'https://elevation-tiles-prod.s3.amazonaws.com/terrarium/{z}/{k[0]}/{k[1]}.png',timeout=60);r.raise_for_status();a=np.asarray(Image.open(io.BytesIO(r.content)).convert('RGB')).astype(np.float32);return k,a[...,0]*256+a[...,1]+a[...,2]/256-32768
K=[(x,y) for x in range(x0,x1+1) for y in range(y0,y1+1)];A=np.zeros(((y1-y0+1)*256,(x1-x0+1)*256),np.float32)
with ThreadPoolExecutor(16) as e:
    for (x,y),a in e.map(g,K):A[(y-y0)*256:(y-y0+1)*256,(x-x0)*256:(x-x0+1)*256]=a
np.savez('yuk.npz',a=A,x0=x0,y0=y0,z=z);print(A.shape,A.min(),A.max())
