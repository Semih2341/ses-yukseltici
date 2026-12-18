# Ses Yükseltici

Windows için basit bir ses yükseltme ve oyun modu programı. Bilgisayarın tüm sesini birkaç dB güçlendirir ve oyuna göre hazır EQ ayarları uygular.

## Modlar

| Mod | Ne yapar |
| --- | --- |
| 🎯 Valo | Ayak sesi ve yetenek sesleri öne çıkar, patlama bası kısılır |
| 💣 Warzone | Uzak ayak sesi ve araçlar belirgin, silah sesi kulak patlatmaz |
| 🚗 GTA 5 | Dolgun bas, motor sesi ve araç radyosu ön planda |
| 📻 Radyo / Müzik | Sıcak, dolgun ve canlı ses |
| 🎬 Sinema | Diyaloglar net, efektler dengeli |
| 🔊 Sadece Yükselt | Ses karakterine dokunmaz, sadece güçlendirir |

## Kurulum

1. **Equalizer APO'yu kur** (asıl sesi işleyen ücretsiz motor): https://sourceforge.net/projects/equalizerapo/
   Kurulumda çıkan pencerede kulaklığını veya hoparlörünü işaretle, sonra bilgisayarı yeniden başlat.
2. [Releases](../../releases) sayfasından `SesYukseltici.exe` dosyasını indir ve çalıştır. Başka bir şey kurman gerekmez.
3. Modu seç, kaydırıcıyla yükseltme miktarını ayarla. Değişiklik anında uygulanır.

Program açılışta "ayar klasörüne yazılamadı" derse sağ tık → **Yönetici olarak çalıştır**.

## Bilmen gerekenler

- Program Equalizer APO'nun `config.txt` dosyasını kendi profiline yönlendirir. Eski ayarların ilk seferde `config.txt.yedek` olarak saklanır.
- Sağ üstteki Açık/Kapalı düğmesiyle ses orijinal haline döner.
- Pencereyi kapatınca (X) program sistem tepsisine küçülür ve arka planda çalışır. Tekrar açmak için tepsideki simgeye tıkla. Tamamen kapatmak için simgeye sağ tıkla → **Çıkış**.
- Çok yüksek yükseltmede ses cızırtı yapabilir; program bunun için uyarı gösterir.

## Kaynak koddan derleme

.NET 8 SDK gerekir:

```
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```
