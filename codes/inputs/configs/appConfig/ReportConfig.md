# ReportConfig.json ayarları

[AppConfig.json](AppConfig.json) içindeki `ReportConfig.Id` ile [ReportConfig.json](ReportConfig.json) dosyasındaki `Reports` listesinden profili seç. Profilin `Enabled` alanı kayıt üretimini yönetir. `SingleTrader` altında her raporun `Enabled` ve `FileName` alanları vardır.

## Hangi raporu açmalıyım?

| Rapor | İçerik |
|---|---|
| `Statistics` | Koşumun ayrıntılı istatistikleri |
| `Performans` | İşlem bazında performans |
| `TradeHistory` | Giriş, çıkış, en yüksek ve en düşük fiyat, işlem süresi |
| `Metrics` | Getiri ve risk ölçümleri |
| `Lists` | Bar bazında listeler |
| `BundleNpz` | NPZ veri paketi |

Raporlar `outputs/logs/singleTrader/<sembol>/<periyot>` altında oluşturulur. **Yeni koşumda loglar temizlenir.** Saklamak istediğin raporları önceden başka bir dizine kopyala.

## STB kayıtları

- `SaveBinary.Enabled` koşumu kaydeder. `Directory` için varsayılan konum `outputs/binaries/singleTrader`, `FileName` için `SingleTrader.stb` kullanılır.
- Uygulama açılışında ve [9g] dışındaki etkin ana menü işlemlerinden önce `outputs/binaries/singleTrader` içeriği temizlenir. Diğer arşivler korunur.
- `SaveBinary.KeepHistory` sabit dosyanın yanında tarihli kopyaları da tutar.
- `LoadBinary.Directory` giriş kopyalarının dizinidir. Varsayılanı `inputs/binaries` olur. `LoadBinary.Enabled` arşiv okumayı açar.
- `LoadBinary.FilePath` boşsa [9e] ve [9f] dosya seçtirir. [9d] son sabit kaydı açar.

[9e] seçilen arşivi grafikte açar. [9f] sürüm 2 arşivinden güncel rapor seçimleriyle `outputs/logs/replay` altında rapor üretir. İki işlem de arşivdeki strateji kodunu çalıştırmaz.

Log temizliği binary dosyalarını silmez. Arşivde kullanılan JSON dosyaları ve stratejinin kaynak metni bulunduğu için paylaşmadan önce içeriği kontrol et.

Grafikten başlatılan hesaplamalar için ayrıca [ChartConfig](ChartConfig.md) içindeki `StrategyExecution.SaveBinary` ve `StrategyExecution.WriteReports` izinlerine bak.

## Grafik profilleri

`Reports` içindeki etkin profilin `ChartProfiles` listesi Reports menüsünün hazır seçeneklerini belirler. `Include` dizisine `SingleTrader` altındaki dosya anahtarlarını yaz. `["*"]` bütün etkin dosyaları seçer. Dosya adları ve izinleri yine `SingleTrader` bölümünden alınır.

`AppConfig.ReportConfig.Id` ana profili, `ChartConfig.json` içindeki `StrategyExecution.ReportProfileId` ise grafik alt profilini seçer. Konsolda [2], [5] ve [9f] ana profilin tüm açık dosyalarını üretir. SingleSymbolSinglePeriod dahil bu koşumlarda grafik menüsü seçimleri kullanılmaz.
