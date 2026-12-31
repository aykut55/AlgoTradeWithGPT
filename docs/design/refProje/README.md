# refProje • AlgoTrade kaynak haritası

**Kaynak** — `D:\Aykut\Projects\AlgoTrade` · 22 Aralık 2026 · Git `d5ef151` ve çalışma dizinindeki dosyalar. Bu belge [AlgoTradeWithGPT mimarisinden](../README.md) ayrı tutulur.

[31.12.2026 özellik karşılaştırması](Karsilastirma.md) · [Numaralı ve numarasız betikler](ScriptKarsilastirma.md). Bu karşılaştırmada refProje çalışma dizinindeki yerel değişiklikler de incelendi. Kaynak haritasının diğer bölümleri kendi tarihlerindeki envanteri gösterir.

## Nereden başlamalı?

[Tüm scriptlerin karşılaştırma tablosu](ScriptKarsilastirma.md) · [01–19 için ayrıntılı menü ve kaynak eşlemesi](NumaraliScriptler.md)

Bir CSV'nin sonuca dönüşmesini takip etmek için önce [Program.cs](../../../../AlgoTrade/AlgoTrade.Console/Program.cs#L740) içindeki `readStockData` fonksiyonunu aç. Okuma bittikten sonra menüden aynı veriyi başka bir stratejide kullanabilirsin. `AlgoTrader` çalışmayı kurar. `SingleTrader` her barı işler. Strateji işlem yönünü önerir. İşlem motoru filtreleri ve pozisyon kurallarını uygular. İstatistikler ve grafikler bu çalışmanın sonuçlarını kullanır.

| Sorun | Önce oku | Kod dizini |
|---|---|---|
| Hangi sınıf nerede, hangi sınıftan türemiş? | [Alfabetik C# tipleri](Siniflar.md) | [Projeler, paketler, dosyalar](Dosyalar.md) |
| Ayar hangi aşamada eziliyor? Hangi profil seçiliyor? | [Yapılandırma ve öncelik](Ayarlar.md) | [C# yapılandırma üyeleri](Konfigurasyon.md) · [Girdi ve betik listesi](Girdiler.md) |
| CSV, bellek, callback, zamanlama ve log nasıl çalışıyor? | [Okuma ve veri sahipliği](Calisma.md) | [Altyapı](Altyapi.md) · [Uygulama girişleri](Uygulamalar.md) |
| Bir bar için kim ne yapıyor? Emir hangi noktada değişebilir? | [Tek işlem motoru](Calisma.md) | [Motor](Motor.md) · [Durum ve istatistik](Durum.md) |
| Strateji, sorgu, gösterge nasıl seçiliyor? | [Senaryolar](Senaryolar.md) | [Stratejiler ve sorgular](Stratejiler.md) · [Göstergeler](Gostergeler.md) |
| Çoklu işlem, teyit, optimizasyon ve tarama nerede ayrılıyor? | [Senaryolar](Senaryolar.md) | [Tarayıcılar](Taramalar.md) |
| Python, C# ve tarayıcı arasında ne taşınıyor? | [Python ve grafikler](Python.md) | [Görselleştirme](Gorsellestirme.md) · [Python sınıfları](PythonSiniflari.md) · [Python üyeleri](PythonUyeleri.md) |
| Bizde hangisi var, neleri doğrudan taşıyamayız? | [İki projenin farkları](Karsilastirma.md) | [Mevcut tasarım](../README.md) |

## Çözüm ve çalıştırılabilir uygulamalar

```mermaid
flowchart TD
    Console[AlgoTrade.Console] --> Core[AlgoTrade.Core]
    Console --> Web[AlgoTrade.LightweightCharts]
    Web --> Core
    Forms[AlgoTrade.WinForms] --> Core
    Replay[AlgoTrade.ReplayRunner] --> Core
    Core --> Embedded[PythonPlotter]
    Core --> Bundle[NPZ ve view.json]
    Bundle --> DPG[DearPyGui]
    Bundle --> IMG[DearImGuiBundle]
    IMG -->|pythonnet| Core
    IMG -->|alt süreç| Replay
    Web -->|HTTP ve WebSocket| Browser[Tarayıcı]
```

İlk beş kutu [çözümdeki](../../../../AlgoTrade/AlgoTrade.sln) .NET 8 projelerini gösterir. Diğer oklar çalışma sırasındaki çağrıları veya veri akışını gösterir. Python uygulamaları ayrıca çalışabilir.

| Konum | Görev ve sınır |
|---|---|
| `AlgoTrade.Console` | Ana kullanıcı akışı, ayar, veri, senaryo, sonuçların yazılması, grafik ve kapanış. Program büyük ölçüde üst düzey kod ve yerel fonksiyonlardan oluşur. |
| `AlgoTrade.WinForms` | `MainForm.StartTrader` ve `StopTrader`, durum mesajlarını arayüze taşır. `AlgoTrader.Start/Stop` çalışıyor bayrağını ve mesajı değiştirir. Bar döngüsünün giriş noktası `RunSingleTraderWithProgressAsync` metodudur. |
| `AlgoTrade.ReplayRunner` | Haricî sinyal dizisini dosyadan alıp aynı işlem motoruyla tekrar yürütür. Çıktıyı bir JSON dosyasıyla bildirir. |
| `src/AlgoTrade.Core` | Veri okuma, yapılandırma, işlem motoru, göstergeler, sorgular, taramalar, raporlar, Python bağlantıları, log ve zamanlama. |
| `src/AlgoTrade.LightweightCharts` | Grafik verisini hazırlar ve yerel web sunucusunu yönetir. HTML ve JavaScript kaynakları projeye gömülüdür. |
| `src/ConfigEditor`, `src/PythonPlotter` ve iki `src/Dear…DataPlotter` dizini | Ayar düzenleme, gömülü çizim, bağımsız grafik uygulamaları. |
| `inputs/configs`, `inputs/scripts`, `inputs/python`, `inputs/replay_runner` | Profil ve ayarlar, CSX ve Python betikleri, Python'a aktarılan girdiler, tekrar yürütme girdileri. |
| `outputs` | Log, işlem, optimizasyon, tarama ve grafik çıktıları için çalışma alanı. Tam yollar çalıştırılan senaryoya ve ayarlara bağlıdır. |
| `tools`, `docs`, `site`, `zDenemeler` | Yardımcı araçlar, belge kaynakları, üretilmiş site ve deneyler. `docs/reference` altındaki eski C# örneği etkin çözümün dışında tutuldu. |
| Kök dizin | `installPython.bat`, `setupPythonEnvs.bat` ve `requirements.txt` Python kurulumu için, `runConfigEditor.bat` editör için, `mkdocs.yml` ve `startDocsServer.bat` belge sitesi için başlangıç noktalarıdır. |

## Konsolun çalışma sırası

1. [Program.cs](../../../../AlgoTrade/AlgoTrade.Console/Program.cs) UTF-8 ve sayı kültürünü, paylaşılan logger ve zamanlayıcıyı, okuyucu değişkenlerini ve grafik nesnesini hazırlar. `main` çağrısı dosyanın sonundadır.
2. [main, satır 5183](../../../../AlgoTrade/AlgoTrade.Console/Program.cs#L5183) dizinleri hazırlar, logları temizler, Console, Debug ve File hedeflerini bağlar. Eksikse örnek yapılandırma oluşturulur. `Load` ve `ApplyAppSettings` ile veri yolu belirlenir.
3. `AutoRunMode` etkinse veri okunur, seçilen tekli, çoklu, optimizasyon veya teyitli koşum başlatılır. Ardından R tekrar, Enter menü ve Esc çıkış içindir. `None` etkileşimli menüye yönlendirir.
4. [Menü, satır 5269](../../../../AlgoTrade/AlgoTrade.Console/Program.cs#L5269) varsayılan olarak 5'i kullanır. Okumalı ve eldeki veriyi kullanan seçenekler ayrıdır. `StartupSequence` son seçimlerin yüklenmesini ve kaydını sağlar.
5. Normal kapanışta arka plana verilen çıktı işleri beklenir. `AlgoTrader`, Python motoru, okuyucu ve log kaynakları kapatılır. Başta `await using` ile açılan grafik nesnesi de kapsam sonunda bırakılır.

| Seçim | İşlem |
|---|---|
| 1 | Veriyi oku |
| 2 / 3 / 4 | Eldeki veriyle SingleTrader / MultipleTrader / SingleTraderOptimizer |
| 5 / 6 / 7 | Önce oku, sonra sırasıyla 2 / 3 / 4 |
| 8 | C# betik çalıştırma |
| 9 / 9b / 9c | DearPyGui / DearImGuiBundle / LightweightCharts denemeleri |
| 10–15 | Strateji taramaları. Sıra [tarama tablosunda](Senaryolar.md) |
| 16–21 | Aynı eksenlerde sorgu taramaları |
| 22 / 23 | ConfirmingSingleTrader, mevcut veriyle / yeniden okuyarak |
| 24 / 25 | ConfirmingMultipleTrader, mevcut veriyle / yeniden okuyarak |
| 26 / 27, 28 / 29 | Swing işaretleme ve grafik inceleme seçenekleri |
| 30 / 31 | C# köprüsü ve optimizasyon sonuçlarını grafik üzerinde inceleme |
| F / 0 | Son başlangıç dizisini tekrar çalıştır / çık |

## Dizin nasıl okunur ve ne zaman yenilenir?

- C# tarafında 180 kaynak dosyası Roslyn ile sözdizimi düzeyinde tarandı. 342 bildirim, ad alanı ve kapsayan tip dikkate alındığında 336 ayrı tipe karşılık geldi. Bunların 310'u sınıf, 12'si enum, 6'sı record, 4'ü arayüz, 3'ü struct ve 1'i delegate. `MovingAverageCalculator` yedi partial dosyada tanımlı.
- 1.391 metot bildirimi, 200 kurucu, 2.417 özellik, 929 alan ve 17 olay bulundu. Yerel fonksiyonlar ayrı gösterilir. Derleme koşulları için DEBUG, TRACE, NET8_0, NET8_0_OR_GREATER ve WINDOWS kabul edildi. Üretilmiş bin/obj içerikleri hariçtir.
- Git izlemeli 101 Python dosyası AST ile çözümlendi. 96 üst düzey sınıf bildirimi ve 2.054 modül fonksiyonu veya doğrudan sınıf metodu bulundu. Farklı modüllerde aynı isimli sınıflar ayrı tutulur. 46 CSX betiği ayrıca listelendi.
- Bu bir kaynak incelemesidir. Dış bağımlılıklar kurulmadı, işlem veya grafik çalıştırılmadı. Yerel `StrategyConfig.txt` değişikliği taramaya dahildir. Sayımlar çalıştırılabilen senaryo sayısını göstermez.
- Kaynak bağlantıları iki depo aynı üst dizindeyken yerel kullanım içindir. Satır numaraları bu sürüme aittir. Sonraki sorularda buradan ilgili akışa ve dizine geç. Kaynak değişmişse `git -C D:\Aykut\Projects\AlgoTrade status --short` ve `git -C D:\Aykut\Projects\AlgoTrade diff d5ef151 -- <dosya>` ile kontrol et. Özellikle ayar, filtre sınırı ve kopyalama davranışını güncel metottan doğrula.
