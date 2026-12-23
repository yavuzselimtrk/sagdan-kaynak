cd /tmp/w/gor; timeout 110 node cek.js "$@" 2>&1 | grep -v "^ *[0-9]*: *$" | head -30
python3 - "$@" <<'P'
import sys,re
from PIL import Image
L=[re.sub(r'[^\w.-]','_',a) for a in sys.argv[1:]];n=len(L);r=(n+1)//2;o=Image.new('RGB',(2240,630*r))
for i,x in enumerate(L):o.paste(Image.open(f'/tmp/w/gor/{x}.png').convert('RGB'),(i%2*1120,i//2*630))
o.save('/tmp/w/gor/t.png')
P
