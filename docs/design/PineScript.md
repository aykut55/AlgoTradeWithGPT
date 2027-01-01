# Pine Script göstergeleri

## Kullanım

1. OHLC grafiğinde sağdaki **Pine Editörü** simgesini veya **Göstergeler → OnSite → Göstergeler → Pine Script · Editör** satırını açın.
2. Yerleşik SuperTrend örneğini kullanın, kod yapıştırın veya üç nokta menüsünden **.pine dosyası aç** seçin. Dosya açıldığında kod otomatik çalışmaz. Yalnızca güvendiğiniz kodu çalıştırın.
3. **Kodun seçimi** seçeneği indicator içindeki overlay değerini kullanır. **OHLC üzerinde** veya **Alt panel** ile hedefi değiştirebilirsiniz. En son 10.000 bar varsayılandır. 1–50.000 aralığından seçin. Daha az bar varsa tümü kullanılır.
4. **Grafiğe Ekle** veya Ctrl+Enter ile çalıştırın. Hesaplama sırasında aynı düğme işi durdurur. Durum satırı hesaplanan bar sayısını, çizimleri ve hataları gösterir.
5. Kod veya hedef değişirse tekrar uygulayın. Başarılı sonuç önceki Pine göstergesinin yerine geçer. Derleme hatasında önceki çizim korunur. **Kaldır** ile çizimi silin. Ctrl+S yerel taslağı kaydeder. Dosya indirme menüsü çevrimdışı kaynak saklamaya da uygundur.

Alt panel örneği

```pine
//@version=6
indicator("RSI 14", overlay=false)
plot(ta.rsi(close, 14), "RSI", color=color.orange)
```

Fiyat üzerinde örnek

```pine
//@version=5
indicator("EMA 20", overlay=true)
plot(ta.ema(close, 20), "EMA", color=color.teal)
```

## Veri ve çalışma modeli

- Tarayıcı mevcut grafiğin son N ham barını zaman, açılış, en yüksek, en düşük, kapanış ve hacim sırasıyla yeni bir Float64Array içine kopyalar. Zaman dakika değerinden milisaniyeye çevrilir. Fiyatlar grafik veri biçimindeki 100 katsayısından arındırılır. Hacim aynı kalır. Yerel dönem kodları PineTS zaman dilimlerine çevrilir.
- Yalnızca seçilen kesit hesaplanır. İlk değerler ve EMA gibi özyinelemeli seriler kesit başlangıcından etkilenir. Daha uzun geçmiş gerektiğinde bar sayısını artırın. Zaman bilgisi grafikle aynıdır. Seans, tatil, gerçek kapanış anı ve takvim bazlı dönem sonu TradingView ile eşitlik garantisi taşımaz.
- Grafikte veri değişince çalışma durur ve önceki çizim temizlenir. Renko görünümünde çalıştırma kapalıdır. Aynı grafikte tek etkin Pine çalışması bulunur. Sonuçlar grafik oturumuna aittir.
- Web Worker tarayıcı arayüzünden ayrı çalışır. İşçi kaynağı /pine-worker.js üzerinden yerel sunucudan gelir. PineTS ile uygulamanın işçi kodu gömülüdür. İnternet, harici veri sağlayıcı ve ayrıca npm kurulumu gerekmez. Ana sayfanın kodu kullanıcı betiğini doğrudan değerlendirmez.
- İşçi yanıtındaki CSP dış bağlantıları ve ek işçi yüklemeyi kapatır. PineTS derlemesi için yalnız işçi tarafında dinamik kod değerlendirmesine izin verilir. İşçi 20 saniyede sonlandırılır. Bu mekanizma güvenilmeyen kod için tam güvenlik yalıtımı veya bellek kotası sağlamaz.

## Destek sınırları

PineTS'in desteklediği Pine v5/v6 indicator betikleri hedeflenir. plot çizgileri, çizgi kesintileri, histogram ve sütunlar, fiyat üzerinde sınırlı fill ve yön işaretleri desteklenir. En çok 12 seri, 6 dolgu ve 2.000 işaret çizilir. İşaretler ok biçimine dönüştürülür. Renkler seri düzeyindedir. Tüm TradingView stilleri, dinamik renkler ve çizim nesneleri birebir aktarılmaz.

Strateji emirleri, import, request ile ek sembol veya periyot, alarm gönderimi, yayınlama ve C# backtest entegrasyonu kapsam dışındadır. Pine sinyalleri SingleTrader veya MultipleTrader emirlerini değiştirmez.

## Sağlayıcı kararı ve kaynak

[LuxAlgo PineTS](https://github.com/LuxAlgo/PineTS) tarayıcıda yerel seriyle çalışabilir. [Vela entegrasyonu](https://vela.dev/pine-script/) Vela grafiğine PineTS bağlar. Mevcut Lightweight Charts panel, araç ve grafik akışını korumak için PineTS doğrudan kullanıldı.

- [npm pinets 0.13.2](https://www.npmjs.com/package/pinets/v/0.13.2) · [Kaynak revizyonu](https://github.com/LuxAlgo/PineTS/tree/78047e32014843a2e9a217d0a403af7a7dffba54) · Copyright 2026-present LuxAlgo.
- Tarayıcı paketi dist/pinets.min.browser.js içinden alındı. Depodaki vendor/pinets.min.js dosyasının satır sonları CRLF olarak ayarlandı. Paket arşivi SHA-512 özeti doğrulandı.
- Paket lisansı **AGPL-3.0-only**. [Lisans metni](../../codes/src/AlgoTrade.LightweightCharts/Web/vendor/pinets-LICENSE.txt) ve grafik üzerindeki PineTS bağlantısı üzerinden okunabilir. Dağıtım öncesinde [sağlayıcının ticari lisans seçeneği](https://github.com/LuxAlgo/PineTS/blob/main/LICENSE-COMMERCIAL.md) ve kaynak paylaşımı koşulları değerlendirilmelidir. Bu çalışmada proje lisansı değiştirilmedi.

## Doğrulama

`node codes/tests/Pine.test.cjs` ile fiyat ölçeği, hacim, SMA başlangıcı, örnek SuperTrend, görünmeyen seri, işaret ve dolgu sonuçları ile desteklenmeyen istekler denetlenir.

Ayrı Release kopyasında başsız Chromium ile yerel sunucudan 512 adet VIP-X030-T 01 barı yüklendi. OnSite bağlantısından açılan v6 SuperTrend 2 çizgi, 2 dolgu ve 15 işaret üretti. v5 RSI alt paneli, desteklenmeyen strateji kodunun reddi, kaldırma, son 100 bar için OHLC seçimi ve .pine dosyası yükleme sınandı.
