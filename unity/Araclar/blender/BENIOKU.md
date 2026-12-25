# Blender model hattı

Araç modellerinin düzenlendiği yer artık `.blend` dosyalarıdır; oyunun okuduğu `oyuncu.bytes` ve `trafik.bytes` bunlardan üretilir.
Modeller ve `.bytes` dosyaları lisansları yüzünden bu depoya konmaz; proje dosyalarında `sagdan-kaynak/blender/` altında durur.

Gerekenler: Blender 4.5 ya da yenisi. Komut satırı için Python 3.11 ve `pip install bpy==4.5.*`.

## Bir .blend dosyasının içi

- `Yakın · ad`: oyuncunun kullandığı ayrıntılı model. `Trafik · ad`: trafikteki sade eşi (kapalı gelir, Anahat'tan açılır).
- Her birinde `Model` (parçalar), `Yardımcı` (fren ışığı, yer gölgesi) ve `Uzak` koleksiyonu vardır.
- Parçanın oyundaki görevi nesne adından değil özel özelliklerinden (`bolum`, `parca`) okunur; nesne adı serbestçe değişebilir.
- Araba tekerinin asıl nesnesi `Teker (asıl)`; ötekiler aynı örgünün kopyasıdır. Asıl tekerin yeri dingil ölçülerini belirler.
- Yakın modelin ölçü ve plaka değerleri koleksiyonun özel özelliklerindedir (`L w r wr wz H plakaY pz`).
- Araç -Y yönüne bakar, zemin Z=0, birim metre.

## Malzeme

Oyun doku kullanmaz: her malzemenin temel rengi (Base Color) ve `tur` değeri aktarılır (0 mat, 1 cam/parlak, 3 ışık).
Rengi oyuncunun seçtiği yüzey `Boya` malzemesidir; Blender'daki kırmızı yalnız görüntü içindir.
Yeni malzemede ad `Boya` ile başlıyorsa boya, ışıma varsa ışık, pürüzlülük 0,15'ten azsa cam sayılır.

## Eklenti

`sagdan_kaynak.py`, Tercihler > Eklentiler > Diskten kur ile kurulur. Yan çubuktaki (N) "Sağdan Kaynak" sekmesinde:

- **Trafik ve uzak modelleri yenile**: yakın modeldeki değişikliği sade modellere taşır. Motosiklette çalışmaz; orada sade modeller elle düzenlenir (renk değişikliği malzeme ortak olduğu için kendiliğinden geçer).
- **Oyuna aktar**: seçilen klasördeki `oyuncu.bytes` ve `trafik.bytes` içine yazar.

## Komut satırı

    python donustur.py <.bytes klasörü> <çıktı> [ad ...]            # oyundan Blender'a
    python aktar.py <temel .bytes klasörü> <çıktı> <.blend/klasör>  # Blender'dan oyuna
    python onizle.py <dosya.blend> <çıktı.png> [açı]                # görüntü
    python yuzcevir.py <dosya.blend ...>                          # ters bakan (oyunda delik görünen) yüzleri çevirir, dosyanın üstüne yazar

`donustur.py` var olan .blend dosyalarının üstüne yazar; düzenlenmiş dosyaların klasörüne çalıştırılmaz.
Cam ya da gövde biçimi değişirse `arkacam.txt` (arka cam yazısı) ayrıca yenilenmelidir. Motosiklet sürücüsünün elleri gidona göre yerleştirilmiştir; gidon taşınırsa sürücü de düzenlenir.
