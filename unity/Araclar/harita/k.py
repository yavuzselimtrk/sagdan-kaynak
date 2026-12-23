import pickle,numpy as np
from scipy.ndimage import gaussian_filter1d as G
d=pickle.load(open('rota.pkl','rb'));p=d['pts'];s=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))];k=np.r_[True,np.diff(s)>.01];p=p[k];s=s[k]
n=int(round(s[-1]/5));q=np.linspace(0,s[-1],n,endpoint=False);x=np.interp(q,s,p[:,0]);y=np.interp(q,s,p[:,1])
x=G(x,4,mode='wrap');y=G(y,4,mode='wrap')
h=np.unwrap(np.arctan2(np.roll(y,-1)-np.roll(y,1),np.roll(x,-1)-np.roll(x,1)));c=G(np.gradient(h,5),3,mode='wrap')
i=0
print('toplam',s[-1],'kapanma',np.hypot(*(p[0]-p[-1])))
while i<n:
    if abs(c[i])>1/110:
        j=i
        while j<n and abs(c[j])>1/110:j+=1
        print(f"{q[i]/1000:.2f}-{q[j%n]/1000:.2f} Rmin {1/abs(c[i:j]).max():.0f} donus {np.degrees(c[i:j].sum()*5):.0f}");i=j
    i+=1
