# Çalışma ve commit notları

Başlangıç sürümü 6d501df. Commit kullanıcı tarafından atılacak. Bu dosyada yalnız doğrulanmış sonuçlar tamamlandı olarak işaretlenir.

## Uygulama sırası

1. [x] Kapsam kararları ve ayrı kopyada başlangıç testleri. Query, Strategy Scanner, SingleTrader ve Replay kontrolleri.
2. [x] Tekli ve çoklu sorgu grafikleri, arşiv okuma, raporları yeniden üretme ve Viewer bağlantısı.
3. [x] Query Scanner sonuçlarından tekrar koşum, karşılaştırma, filtreler ve ısı haritası.
4. [x] Strateji karşılıklarını ham giriş koşullarıyla doğrulayarak katalog genişletme. Karma hesapları inceleme.
5. [x] Strategy Scanner bağımsız ve bileşke karşılaştırmaları, devam ve paralellik.
6. [x] Replay için STB kaynağı ve OHLC işaretleri. Karar aşaması güvenilir biçimde ayırt edilmeyen kayıtları kullanmama.
7. [x] CSharpBridge grafik serisi ve işaretleri.
8. [x] Grafikte strateji parametreleri ve koşum karşılaştırması.
9. [x] SingleTrader yaşam döngüsünün incelenmesi, regresyon kontrolleri ve teslim notları.

## Kapsam

Mevcut kullanıcı profilleri ve çıktı arşivleri korunacak. Bağımsız teyitli sorgular, sorgu optimizasyonu, ertelenen entegrasyonlar ve CHANGELOG.md kapsam dışı. Yeni önerilerden bildirimler ve zamanlanmış taramalar için otomatik görev kurulmayacak.

## Tamamlanan çalışmalar

### 01 · Kapsam ve başlangıç ölçümü

- Bağımsız teyitli sorgularla sorgu optimizasyonları yol haritasından çıkarıldı.
- 6d501df kopyasında 41 testin 40 tanesi geçti. Query Scanner devam testi etkin kullanıcı profilinden üç sorgu devralarak beklenen iki kayıt yerine dört kayıt üretti. Teste kendi tekli profili atandı. Uygulamadaki Id 2 seçimi korundu.

### 02 · Sorgu grafikleri ve arşivler

- [15b–d] ve [16b–d] ile son kayıt, arşiv seçimi ve arşivden TXT/CSV üretimi eklendi. Özgün dosyalar korunur.
- Yeni sorgu koşumlarında OHLC ve gösterge değerleri Chart.bin içinde saklanır. [16g] üzerinden 300 barlık pencereler, sorgu seçimi ve eşleşme satırından ilgili bara geçiş eklendi. Eski kayıtlar tablodan okunabilir.
- Ayrı kopyada 42/42 test geçti. Son bar ve gösterge değerleri, aralık sınırları ve arşiv raporu üretimi kontrol edildi. Sonraki tarayıcı kontrolünde örnek veride grafik yükleme ve satır seçimi doğrulandı.

### 03 · Query Scanner Viewer

- Tarama sonucundan aynı serinin yeniden çalıştırılması ve rapora geçiş eklendi. Özet ve profil doğrulanmadan yeni sonuç yayımlanmaz. Tekrar çıktısı ayrı tutulur.
- Son N bar, oran, tarih filtreleri, son sinyalden itibaren fiyat değişimi, periyot ısı haritası ve iki koşumun karşılaştırması eklendi.
- 42 test geçti. Eski koşumun tekrar çalıştırılması, değişen profilin reddi ve normal çoklu raporun korunması doğrulandı. İki JavaScript dosyasının sözdizimi kontrol edildi.

### 04 · Sorgu kataloğu ve karma hesaplar

- 31 sorgu betiği ve profilleri eklenerek katalog 34'e çıkarıldı. Ham koşullar, strateji betiğinin bağımsız bir örneğinde emir çalıştırılmadan değerlendirildi.
- 31 yeni eşleme 512 barlık veriyle bar bar karşılaştırıldı. v2 parametreleri yüklendi. Katalog dahil 73 test geçti. Özel pozisyon ve seans davranışları tüm dönemler için doğrulanmadı.
- CSX 12 için isteğe bağlı StrategyAndQuery ve Accounts eklendi. Sorgular çocuk veya ana hesap kararını gözlemleyebilir. Karma koşumda oylar ve uygulanan komutlar önceki koşumla karşılaştırıldı. İlgili 11 test geçti.

### 05 · Strategy Scanner doğrulaması

- SingleTrader eşitliği, seri/paralel satırlar, kesinti, devam, arşiv ve hesap tekrarını kapsayan 8 Scanner testi geçti.
- İlk karşılaştırmada normal grup çocukları CurrentBarClose, Scanner çocukları NextBarOpen kullandığı için sonuçlar farklıydı. Üretim varsayılanları korunarak aynı emir zamanıyla iki ayrı karşılaştırma yapıldı. Her ikisinde işlem sayısı, net sonuç, düşüş ve komisyon eşleşti.

### 06 · ReplaySignalStrategy

- STB içindeki StrategySignal ve LastSignal kararlarıyla yeniden oynatma eklendi. AppliedCommand ve arşivde saklanmayan RawStrategySignal reddedilir. CSV seçimi değiştirilmedi.
- 13 test geçti. Gerçekleşme barları, kararlar ve farklı OHLC verisinin reddi kontrol edildi. Örnek OHLC verisinde pozisyon renkleri tarayıcıda kontrol edildi. ChartFrame testinde karar barı ile gerçekleşme barı ayrıldı.

### 07 · CSharpBridge grafik komutları

- GetClosesAsync, SetOverlayAsync ve ClearOverlayAsync eklendi. MovingAverage.csx ve ClearOverlay.csx örnekleri hazırlandı. ChartScripts varsayılanı değiştirilmedi.
- Köprü ve Replay filtresinde 11 test geçti. Örnek CSX'in 20 dönemlik ortalama değeri, işaret konumu ve temizleme komutu sahte komut kanalıyla doğrulandı.

### 08 · Önceki ve güncel koşum

- 34 stratejinin mevcut GetParameters mekanizması korundu. Aynı grafikte başarılı yeniden koşumdan sonra özet metrikler ve değişen parametreler için karşılaştırma tablosu eklendi. Önceki bar dizileri kopyalanmaz.

- Tarayıcıda örnek verilerle önceki ve yeni ölçümler, parametre değişimi ve ortalama işareti denetlendi. Query Report tablo ve OHLC, Scanner ısı haritası ve aynı girdinin karşılaştırması kontrol edildi. Bu denemelerde yerel tarayıcıya örnek yanıtlar sağlandı.

### 09 · Yaşam döngüsü ve uyumluluk

- SingleTrader.Reset ve Init içinde yeniden kullanılan hesapların durum temizliği incelendi. Önceki sorgu sonuçlarının temizlendiği, veri ve strateji girdilerinin korunduğu test edildi.
- Menü [8] üzerinden 10, 11 ve 12 çalıştırıldı. 12 için QueryOnly ve StrategyAndQuery ayrı denendi.
- Query Scanner için isteğe bağlı MatchesOnly kaydı eklendi. Varsayılan özet çıktısı korundu. Eşleşmeler seri bazında geçici dosyaya yazılır ve sıralı yayımlama sırasında esas dosya adına taşınır.
- Optimizasyon belgesine devam karar tablosu, menü ve betik karşılaştırmalarına güncel numaralar eklendi. TODO ve Query yol haritası güncellendi.

## Son kontrol

- Ayrı çalışma kopyasında .NET 10 Release ile 190 test geçti. Hata veya atlama olmadı. Değiştirilen üç JavaScript dosyası node --check ile denetlendi.
- Tek ve çoklu sorgu × sembol × periyot birleşimlerinin sekizi de aynı 512 barlık örnekten oluşturulan test serilerinde doğrulandı. JSONL satır sayıları hesap özetleriyle karşılaştırıldı.
- Kullanıcının AppConfig.json dosyası, strateji betikleri ve mevcut piyasa seçimleri değiştirilmedi. Tam BIST ve VİOP taraması, bütün v2 profillerinin uzun dönemli eşitliği ve canlı sunucu ile uçtan uca görsel koşum yapılmadı.
- Yeni tekli ve çoklu sorgu raporlarında Chart.bin için bar başına 40 + 16 × hesap sayısı bayt ayrılır. 2.040.966 barda tek hesap yaklaşık 114 MB, üç hesap yaklaşık 180 MB ek disk kullanır. STB tekrarında arşiv bütünüyle belleğe yüklenir.

## Önerilen commit açıklaması

**Sorgu kataloğu genişletildi, tarama sonuçlarına grafik ve karşılaştırma eklendi, STB ve CSX grafik desteği geliştirildi**

- 31 yeni sorgu profiliyle 34 strateji için sorgu karşılığı sağlandı. Mevcut strateji betiklerinin ham girişleri bağımsız hesaplarda değerlendirildi. Çoklu işlem hesapları için isteğe bağlı gözlemci sorgular eklendi. Bileşke oyları ve emir zamanlaması korundu.
- Tekli ve çoklu sorgularda son kayıt ve arşiv menüleri, arşivden yeniden rapor üretimi ve eşleşme barına giden OHLC görünümü eklendi. Grafiği bulunmayan eski kayıtların tablo üzerinden açılması korundu.
- Query Scanner sonuçlarına filtreler, periyot ısı haritası, iki tarama arasında karşılaştırma ve doğrulanmış seri tekrarı eklendi. Tekrar raporları ayrı dizine alındı. Seri bazında ayrıntılı JSONL yazımı isteğe bağlı hale getirildi.
- ReplaySignalStrategy için STB karar kaynağı eklendi. Sembol, periyot, zaman ve OHLC eşleşmesi denetlendi. Gerçekleşen emirlerin giriş kararı olarak kullanılmasına engel olundu.
- CSharpBridge üzerinden kapanışların okunması, grafiğe seri ve işaret eklenmesi ve temizlenmesi sağlandı. İki örnek betik eklendi. Yeniden çalıştırılan stratejinin parametre ve sonuç farkları grafikte gösterildi.
- Strateji taraması, karma hesaplar, SingleTrader yaşam döngüsü, arşivler, devam ve menü betikleri için regresyon testleri genişletildi. Tasarım belgeleri, karşılaştırma tabloları ve TODO güncellendi. Release paketinde 190 test geçti.
