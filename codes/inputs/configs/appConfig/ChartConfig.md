# ChartConfig.json ayarları

[AppConfig.json](AppConfig.json) içinde `AppSettings.ChartConfig.Id` ile grafik profilini seç. `Enabled` değeri `1` ise grafik açılır, `0` ise kapalı kalır. [ChartConfig.json](ChartConfig.json) içinde `Charts` listesindeki `LightweightCharts` profilini düzenle.

## StrategyExecution.Mode

**Grafik açıldığında ek hesaplama istemiyorsan** `DefaultOnly` seç. **Tıkladığın periyodu çalıştırmak için** `OnDemand` seç. İlk periyodu [AppConfig.json](AppConfig.json) içindeki `SingleSymbolMultiPeriod.DefaultPeriod` belirler.

| JSON değeri | Grafikteki seçenek | Davranış |
|---|---|---|
| `DefaultOnly` | Default Only | Yalnızca varsayılan periyodun strateji sonucunu gösterir. |
| `OnDemand` | On Demand | Periyoda tıklayınca hazır sonucu arar. Bulamazsa stratejiyi çalıştırır. |
| `Manual` | Manual | Periyodu seçtikten sonra **Bu periyodu çalıştır** düğmesine bas. |
| `SelectedPeriods` | Selected Periods | İstediğin periyotları işaretle ve **Seçilenleri çalıştır** düğmesine bas. |
| `AllPeriods` | All Periods | Tanımlı periyotların tamamını sırayla işler. |

Değerleri ilk sütundaki yazımla gir. Canlı çoklu periyot grafiğinde strateji çalıştırılan sembol için **Strategy Mode** menüsü **Panels** düğmesinin solundadır.

- `CacheResults` açıkken grafik aynı oturumda hesaplanan sonucu bellekte tutar. Toplu modlarda önbellek açıktır.
- `ShowPeriodStatus` periyotların durum bilgisini gösterir.
- Örneğin `60` seçildiğinde OnDemand önce belleğe, ardından arşiv okuma açıksa uyumlu STB dosyasına bakar. Veri, strateji metni veya işlem ayarları değişmişse yeni hesaplama gerekir. Parametreleri değiştirip yeniden hesaplama istediğinde strateji tekrar çalışır.

### Grafikten başlatılan yeni koşumların çıktıları

**Reports ▾** menüsü grafik oturumu boyunca geçerlidir. JSON dosyaları değişmez. Grafik koşumlarında STB kaydını `StrategyExecution.SaveBinary` yönetir. Ana rapor profilinde de `SaveBinary.Enabled` açık olmalıdır. Hazır profili veya `Custom` ile tek tek dosyaları seç. **Uygula** seçili sembolün ekrandaki periyodu için raporları hemen üretir. Strateji yeniden çalıştırılmaz. Seçimler sonraki hesaplamalar için de korunur. Kapalı seçiliyse veya henüz sonuç yoksa yeni rapor yazılmaz. **Vazgeç** veya menüyü kapatma eski seçimi korur. Başlamış ve sıraya alınmış işler kendi ayarlarıyla devam eder.

| Seçim | ReportProfileId | Çıktılar |
|---|---|---|
| Kapalı | `WriteReports=false` | Rapor yazılmaz. |
| Minimal | 2 | StatisticsMinimal ve Metrics, CSV ve TXT |
| Standard | 1 | Statistics, Performans, TradeHistory ve Metrics, CSV ve TXT |
| Full | 0 | Etkin tüm raporlar, bar listeleri ve paketler dahil |
| Custom | Oturum içi | Yalnızca işaretlenen dosyalar |

Başlangıçta `SaveBinary=true`, `WriteReports=true` ve `ReportProfileId=1` kullanılır. Standard, milyonlarca bar içerebilen Lists dosyalarını atlar. Daha sonra tam rapor almak için [9f] ile ilgili grafik STB dosyasını seç.

| SaveBinary | WriteReports | Yeni hesaplamada ne üretilir? |
|---|---|---|
| `false` | `false` | Yalnızca grafik sonucu |
| `true` | `false` | STB arşivi. [9f] ile sonradan rapor alınabilir. |
| `false` | `true` | Etkin raporlar |
| `true` | `true` | STB arşivi ve etkin raporlar |

Bu alanlar `StrategyExecution` altındadır. [ReportConfig](ReportConfig.md) profilindeki kayıt ve dosya izinleri de geçerlidir. Önbellekten veya arşivden gösterilen sonuçların raporlarını tekrar yazmak için Uygula düğmesini kullan. Grafik ayarları konsol koşumlarının raporlarını kapatmaz.

Grafik dosyalarında `Chart`, parametreleri elle değiştirip çalıştırınca `ChartCustom` eki kullanılır. Böylece ana koşumun sabit STB dosyası korunur. Raporlar `outputs/logs/chart/<sembol>/<periyot>/` altında ayrı klasörlere yazılır.

### Tüm periyotları diske kaydetmek

Menü [2] veya [5] için [AppConfig.json](AppConfig.json) içinde seçili çoklu periyot bölümündeki `UseDefaultPeriod` değerini `false` yap ve [ReportConfig](ReportConfig.md) içinde rapor profilini, `SaveBinary` ve `LoadBinary` seçeneklerini aç. Önce varsayılan periyot hazırlanır. Kalan periyotlar sırayla kaydedilirken raporlar arka planda yazılır. Grafik içinden All Periods seçilirse yeni hesaplamalara yukarıdaki grafik kayıt ayarları uygulanır.

## ViewRange.Mode

| JSON değeri | Görünüm |
|---|---|
| `Default` | Grafiğin olağan açılış görünümü |
| `FitToScreen (Normal)` | Bar başına `NormalBarWidth` piksel |
| `FitToScreen (Wide)` | Bar başına `WideBarWidth` piksel |
| `FitToScreen (Ultra)` | Bar başına `UltraBarWidth` piksel |
| `Full Data` | Tüm veri |
| `Last N Data` | Son `LastN` bar |
| `First N Data` | İlk `FirstN` bar |
| `Range` | Sıfırdan başlayan `RangeStart` indeksinden itibaren `RangeCount` bar |

Bar genişlikleri ve ilk/son bar sayıları pozitif olmalıdır. `RangeCount` değeri `0` ise başlangıçtan son bara kadar gösterilir.

## PanStep.Mode

`VisibleScreenWidth` bir ekran kaydırır. Sabit adımlar `10 Bar`, `50 Bar`, `100 Bar`, `500 Bar` ve `1000 Bar` değerleridir. Özel adım için `Mode` alanına `UserDefined`, aynı adlı sayısal alana pozitif bar sayısı yaz.

## PanelLayout

`Default` ortak ayarları belirler. `Overrides` içinde paneli `Panel` adıyla seçip yalnızca değişecek alanları yaz.

- `HeightWeight` kullanılabilir yüksekliğin panellere hangi oranda dağıtılacağını belirler.
- `MinHeight` piksel cinsinden en düşük yüksekliktir.
- `VerticalScrollEnabled` paneller sığmadığında dikey kaydırmayı açar.
- `Visible` başlangıç görünürlüğünü belirler. `OHLC` gizlenemez. Strateji göstergelerinin panel adı `StrategyIndicators` değeridir.

`OpenBrowser` tarayıcının otomatik açılmasını, `ShowWatermark` filigranın görünmesini yönetir. Her ikisi için de `1` açık, `0` kapalıdır.
