# PortfolioTrader

## Çalıştırma

[18] veri okur, portföyü çalıştırır ve raporları yazar. Tamamlanınca V ile sonucu açın. [18a] son koşumu, [18b] önceki koşumu açar. Tek kayıt varsa iki seçenek de aynı kaydı açar. Koşum arşivi listesinden tüm kayıtlar seçilebilir. [8] altında [13_RunPortfolioTrader.csx](../../codes/inputs/scripts/runs/13_RunPortfolioTrader.csx) aynı hizmeti çağırır.

[AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içindeki AppSettings.PortfolioTraderConfig alanı dosya, Id ve Args seçer. [PortfolioTraderConfig.json](../../codes/inputs/configs/appConfig/PortfolioTraderConfig.json) içindeki ilk örnek 1.000.000 TRY ve üç eşzamanlı pozisyonla çalışır. Düşüş limiti varsayılan olarak kapalıdır. Bu profil yazılımı denemek için hazırlandı.

| Hesap | Dosya | Strateji | Giriş bütçesi üst sınırı |
|---|---|---|---:|
| thy | IMKBH/05/THYAO.csv | SimpleStrategy v1, EMA 20/50 | %35 |
| garan | IMKBH/15/GARAN.csv | SuperTrendStrategy v1 | %30 |
| viop | VIP/60/VIP-X030-T.csv | MultipleTrader profili 0 | %35 |

Dosyalar DataDirectories.CsvFilesDir altında aranır. ReadData.DefaultFilter her seri için uygulanır. Ortak bir zaman aralığı istendiğinde aynı tarih filtresini kullanın. All seçiminde farklı başlangıç tarihleri korunur. Son barından sonra hesabın açık pozisyonu son bilinen fiyatla değerlenir. Zorunlu kapanış veya otomatik yeniden dengeleme yapılmaz.

## Ayarlar

- Accounts bir veya daha fazla hesap içerir. Key benzersizdir. Aynı sembol ve periyotta farklı stratejiler ayrı hesaplar olarak çalışabilir. Karşıt pozisyonlar birbirini mahsup etmez.
- Tekli hesapta Strategy, Version ve Args kullanılır. TradeParamsId verilmezse ana işlem profili ve Args geçerlidir. Id verilirse o profil kendi varsayılanlarıyla yüklenir. MultipleTraderId kullanıldığında çocuklar, bileşke ve ana işlem ayarları çoklu profilden gelir. Yalnızca ana hesap portföye dahil edilir.
- AllocationPercent her girişte güncel özkaynak üzerinden hesaplanan üst sınırdır. Paylar ayrılmış nakit değildir. Toplamları %100'ü aşarsa eşzamanlı taleplerde dosyadaki sıra önem kazanır.
- SizeMode için Allocation varsayılandır. Serbest özkaynak ve hesap üst sınırının küçüğü kullanılır. Giriş komisyonu dahil bütçeye sığan tam adet alınır. Fixed seçilirse işlem profilindeki sabit miktar bütçeye sığmadığında emir reddedilir.
- MaxOpenPositions değeri 0 ise sayı sınırı yoktur. MaxDrawdownPercent değeri 0 ise düşüş koruması kapalıdır. Eşiğe ulaşıldığında koşum sonuna kadar yeni girişler durur. Açık işlemlerin çıkış kuralları çalışmaya devam eder. Ters dönüşte yeni giriş reddedilse bile eski pozisyon kapanır.
- İlk sürüm TRY hisse ve kontratları destekler. VİOP ve açığa satışta giriş fiyatı × adet × çarpan tutarının tamamı kullanılmış sayılır. Gerçek teminat, kur dönüşümü ve borçlanma modellenmez. NextBarOpen ile gelecekteki yüksek ve düşük değere ihtiyaç duyan HighLow kayması reddedilir.

## İşlem ve rapor akışı

[PortfolioTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/PortfolioTrader.cs) birden fazla seriyi yöneten ayrı bir sınıftır. Her hesaba kendi AlgoTrader ve TraderManager örneği bağlanır. Tek seri bekleyen TraderManager üzerine ortak bir bar dizisi yüklenmez. Strateji betiklerinin değiştirilmesi gerekmez.

Init girdileri okur ve hesapları hazırlar. RunOneStep en yakın zaman damgasındaki tüm olayları işler. Aynı zamanda önce kapanışlar sonra açılışlar uygulanır. Her aşamada önce o an bilinen fiyatlar güncellenir, ardından hesaplar profil sırasıyla işlenir. Aynı aşamada daha sonraki hesabın henüz gerçekleşmemiş çıkışı önceki hesabın emrine kaynak olamaz. Her zaman damgasında tek özkaynak kaydı yazılır. Günlük G barı açılıştan 24 saat sonra, dakika barı kendi periyodu sonunda tamamlanır. Özel tatil ve erken kapanış takvimi yoktur. Aynı seride üst üste binen barlar reddedilir. Bar içi çıkışların portföye etkisi kapanış adımında görülür.

Run tüm döngüyü yönetir. Terminate hesapları sonlandırır, istatistikleri ve performans özetini üretir. Reset ve yeniden Init çalışma durumunu temizler. Gerçekleşen net sonuç kapalı işlemlerin net toplamından açık girişlerin ödenmiş komisyonları düşülerek hesaplanır. Açık K/Z yönlü fiyat farkı × miktardır. Özkaynak başlangıç sermayesi, gerçekleşen net sonuç ve açık K/Z toplamıdır. Serbest tutar özkaynaktan kullanılan giriş değerinin çıkarılmasıyla bulunur. Düşüş yüzdesi başlangıç dahil görülen en yüksek özkaynağa göredir.

[PortfolioArchive](../../codes/src/AlgoTrade.Core/Trading/Reports/PortfolioArchive.cs) tamamlanan koşumları `codes/outputs/portfolioTrader/Archive/<zaman>` altında yayımlar. İptal edilen koşum arşive eklenmez.

| Dosya | İçerik |
|---|---|
| Summary.json | Profil, hesap katkıları, risk özeti ve örneklenmiş grafik |
| Equity.csv | Tüm zaman adımlarında sermaye, kâr/zarar, düşüş ve açık pozisyon sayısı |
| Trades.csv | Zaman sıralı kapanan işlemler, miktar, çarpan, fiyatlar, komisyon ve net sonuç |
| Report.txt | Hizalı hesap özeti |

[Viewer](../../codes/src/AlgoTrade.ReportViewer/Web/portfolio.js) beş grafik seçeneği, açık pozisyonlar, hesap sonuçları, işlem filtreleri ve dosya indirme sunar. Grafik örneklemesi kısa süreli uçları atlayabilir. Özet metrikler tam seriyle hesaplanır.

## Doğrulama

[PortfolioTests](../../codes/tests/AlgoTrade.Tests/PortfolioTests.cs) sabit miktarlı hesapları bağımsız koşumlarla karşılaştırır. Ortak bütçe, öncelik, pozisyon sınırı, düşüş, iptal, yeniden başlatma, geçersiz ayarlar, farklı periyotlarda gelecekteki kapanışın yalıtılması, menü, CSX ve Viewer uçları sınanır.

31.12.2026 tarihinde ayrı kopyada örnek profille 404.143 bar işlendi. 303.489 zaman adımında özkaynak, kullanılan ve serbest tutar eşitlikleri ile maksimum düşüş CSV üzerinden kontrol edildi. 8.714 işlem kapandı. İki açık pozisyonla biten örnekte son özkaynak 173.881,70 TRY, maksimum düşüş %95,35 oldu. Bu sayılar yerel veri ve ayarlara bağlıdır. Chromium üzerinde tüm grafikler, VİOP filtresi, sayfalama ve arşiv geçişi denendi.
