cd /tmp/w && python3 veri.py | grep -E "bina|Error" | cut -c1-150 && python3 veri2.py | grep boyut
mkdir -p ham yeni && cp rota.bytes cevre.bytes ham/ && python3 /home/user/sagdan-kaynak/unity/Araclar/harita/baglanti.py ham yeni
cp ham/rota.bytes yeni/cevre.bytes yeni/baglanti.bytes /home/user/sagdan-kaynak/unity/Assets/Resources/Veri/
