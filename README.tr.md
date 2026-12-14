# GoodbyeDPI Tepsi: tepsi başlatıcı + gizlilik odaklı kurulum

[English](README.md) | **Türkçe**

<p align="center"><img src="docs/dns-flow.png" width="760"></p>

## Neden kullanmalısın?

- 🕵️ **Gezdiğin sitelerin listesini başka bir DNS'e verme.** Popüler `dnsredir` betikleri her DNS sorgusunu Yandex'e gönderir. Bu kurulum GoodbyeDPI'ı korur, DNS için şifreli Quad9 kullanır.
- 🪟 **Konsol penceresi yok.** GoodbyeDPI gizli çalışır, tepsi simgesinden yönetilir.
- 🚀 **Windows'la birlikte açılır, her seferinde UAC sorusu çıkmaz.**
- ✅ **Körü körüne güvenmen gerekmez.** ~150 satır okunabilir C#; değiştirilmiş dosya yok, resmi GoodbyeDPI sürümünü kullanırsın.

Windows'ta [GoodbyeDPI](https://github.com/ValdikSS/GoodbyeDPI) (ValdikSS) için bir eklenti. GoodbyeDPI'ın kendisini **değiştirmez**, şunları ekler:

1. **Tepsi başlatıcı** (`GoodbyeDPITepsi.cs`): `goodbyedpi.exe -9`'u pencere açmadan çalıştırır. Sağ altta yeşil/gri "D" simgesi durumu gösterir; sağ tık menüsünde Durdur / Başlat / Kapat var. Aynı anda tek kopya çalışır. Doğru `x86`/`x86_64` dosyasını kendisi bulur.
2. **DNS başkasına yönlendirilmez.** Hazır `.cmd` dosyalarının çoğu `dnsredir` sürümlerini kullanır; bunlar DNS sorgularını Yandex'e (77.88.8.8) gönderir. Bu kurulum düz `-9` kullanır (`TR_quad9_baslat.cmd`).
3. **Şifreli DNS Windows'tan:** ağ bağdaştırıcısında DNS **Quad9** (9.9.9.9, 149.112.112.112, 2620:fe::fe, 2620:fe::9) ve Windows'un kendi DNS-over-HTTPS'i açık (sadece şifreli, düz yedek yok). Böylece DNS hem şifreli hem yönlendirilmemiş olur.
4. **UAC sormadan otomatik başlama:** "oturum açılınca, en yüksek yetkiyle" çalışan bir zamanlanmış görev tepsi uygulamasını açar. Masaüstü kısayolu görevi çalıştırır (`schtasks /run /tn "GoodbyeDPI Tepsi"`), yönetici sorusu çıkmaz.

## Orijinalinden farkı

| | Hazır `.cmd` dosyaları | Bu kurulum |
|---|---|---|
| Pencere | konsol penceresi açık kalır | gizli, sadece tepsi simgesi |
| DNS | `dnsredir` sürümleri Yandex'e gönderir | yönlendirme yok, Windows üzerinden Quad9 DoH |
| Aç/kapa | `.cmd` çalıştır/kapat | tepsi menüsü, oturum açılınca otomatik |

## Kurulum

1. GoodbyeDPI'ın **resmi** sürümünü kaynağından indir, yayınlanan özet (hash) ile kontrol et.
2. Başlatıcıyı derle (README.md'deki `csc.exe` komutu).
3. `GoodbyeDPITepsi.exe`'yi GoodbyeDPI klasörü içinde `tepsi` adlı bir klasöre koy (`x86` ve `x86_64` yanında).
4. İsteğe bağlı: Ayarlar → Ağ → DNS'te Quad9 adreslerini gir, "Yalnızca şifreli (HTTPS üzerinden DNS)" seç.
5. İsteğe bağlı: exe'yi oturum açılınca en yüksek yetkiyle çalıştıran bir zamanlanmış görev oluştur.

Bu repo GoodbyeDPI ya da WinDivert dosyalarını dağıtmaz; onları her zaman resmi sürümden al.

## Lisans

Başlatıcı ve betikler MIT, bkz. [LICENSE](LICENSE). GoodbyeDPI Apache-2.0, WinDivert LGPL-3.0 / GPL-2.0; sahiplerine aittir.
