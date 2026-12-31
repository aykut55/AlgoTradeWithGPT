# Walk-Forward Optimization

## Kullanım

Her koşum güncel ReadData seçimini okur ve varsayılan seride kayan eğitim pencereleri kullanır. Koşum sonunda V ile Viewer açılır. [19a] tüm türlerde son tamamlanan koşumu açar. Açılır listeden eski koşumlar seçilebilir.

| Menü | Koşum | Parametre ve çalışan ayarları |
|---|---|---|
| [19] | SingleTrader | OptimizationConfig |
| [19b] | Confirmed SingleTrader | ConfirmedOptimizationConfig |
| [19c] | Confirmed MultipleTrader | ConfirmedMultipleOptimizationConfig |

Teyitli koşumlarda sanal strateji veya bileşke sabit kalır. Her eğitim ve sınama dilimi için sanal sinyaller o dilimde yeniden üretilir. Çalışanlar aynı sanal sinyalleri okur ve ayrı gerçek hesaplarda teyit parametrelerini değerlendirir. Sınamaya eğitimde seçilen tek aday girer. [19c] bileşkenin çocuk strateji parametrelerini taramaz.

AppConfig.json içindeki AppSettings.WalkForward ayarları aşağıdadır.

| Alan | Varsayılan | Anlamı |
|---|---:|---|
| TrainingBars | 20000 | Her eğitim dönemindeki bar sayısı |
| TestBars | 5000 | Sınama bar sayısı ve kaydırma adımı |
| Windows | 3 | Ayrı sınama sayısı |
| Metric | NetReturnPercent | Eğitimde en iyi adayın seçim ölçütü |
| MinimumTrades | 1 | Eğitim için gereken en az kapalı işlem |
| StartMode | Auto | Yarım koşum seçimi. Auto, New veya Continue |

NetReturnPercent, NetProfit ve SharpeRatio en yüksek değere, MaxDrawdownPercent en düşük değere göre seçilir. Tanımsız Sharpe değeriyle seçim yapılmaz. Eşitlikte küçük aday numarası kazanır. MinimumTrades yalnız eğitimde uygulanır. İşlem açılmayan sınamalar da sonuçta kalır.

[19] için etkin StrategyConfig ve OptimizationConfig aynı stratejiye ait olmalıdır. Sabit ve taranan strateji ve işlem parametreleri ile OptimizationFrom ve OptimizationTo mevcut OptimizationPlan üzerinden okunur. Normal optimizasyonun kayıtları ve devam konumu korunur. Ek sembol veya periyot verisi isteyen stratejiler için ayrı zaman eşleme desteği yoktur.

## Paralel çalışma ve devam

İlgili optimizasyon profilindeki ParallelEnabled kapalıysa bir çalışan kullanılır. Açıksa ThreadCount üst sınırdır. Her çalışanın ayrı SingleTrader ve gösterge yöneticisi vardır. Tamamlanan grup aday numarası sırasıyla değerlendirilir. Pencereler kronolojik ilerler. Viewer ve CSV en son çalıştırmadaki çalışan sayısını gösterir.

AppSettings.WalkForward.StartMode yalnız bu akışı yönetir.

| Seçim | Yarım kayıt yok | Uyumlu yarım kayıt var | Girdiler değişmiş |
|---|---|---|---|
| Auto | Yeni başlar | Devam eder | Uyarır, kaydı korur |
| Continue | Uyarır | Devam eder | Uyarır, kaydı korur |
| New | Yeni başlar | Yarım kaydın yerine yeni koşumu yazar | Yeni ayarlarla başlar |

outputs/walkForward altında her türün kendi .pending dosyası vardır. Bir türde aynı anda tek yazıcı çalışabilir. Tamamlanmış pencereler, geçerli pencerenin lideri, uygun aday sayısı ve sonraki aday kaydedilir. Esc ile kesilince son tamamlanan grup saklanır. Beklenmeyen süreç kapanışında son kayıt noktasından sonraki grup veya gruplar tekrar hesaplanabilir. Sınama ortasında durursa yalnız o sınama yeniden başlatılır. Başarıyla arşivlenince devam dosyası kaldırılır.

Devamda yüklenmiş serinin tamamı, strateji kaynağı, aday aralığı, parametreler, ölçüt ve pencere ayarları doğrulanır. İşçi sayısı değişebilir. Aynı adayları kullanmak için arada veri dosyası güncellenmişse önce eski veriyi geri yükleyin veya yeni koşum başlatın.

## Zaman sınırları

Varsayılanlar, filtrelenmiş serinin son 35.000 barını kullanır. Başlangıç sıfır kabul edildiğinde sınırlar iki uç dahil şöyledir.

| Pencere | Eğitim | Sınama |
|---|---|---|
| 1 | 0–19999 | 20000–24999 |
| 2 | 5000–24999 | 25000–29999 |
| 3 | 10000–29999 | 30000–34999 |

Önceki sınama verisi, daha sonraki pencerede geçmiş veri haline gelir. Sınamalar çakışmaz. Her eğitim adayı ve seçilen adayın sınaması kendi dilimiyle başlar. Gösterge ısınması dilimin içindedir. Önceki sermaye, gösterge ve pozisyon devralınmaz. Açık pozisyonların son bardaki değerlemesi mevcut SingleTrader kurallarına bağlıdır. Pencere getirilerinin aritmetik ortalaması gösterilir. Bu değer kesintisiz bir hesabın bileşik getirisi değildir.

## Kayıtlar ve doğrulama

[Motor](../../codes/src/AlgoTrade.Core/Trading/Optimization/WalkForward.cs) tüm pencereler tamamlanınca outputs/walkForward altında zaman damgalı JSON ve CSV yazar. CSV her pencere için Training ve Test satırlarını içerir. Yetersiz veri, geçersiz aralık veya uygun aday bulunmaması koşumu durdurur. Esc ile kesilen hesap yeni sonuç olarak yayımlanmaz. [Viewer](../../codes/src/AlgoTrade.ReportViewer/WalkForwardViewer.cs) tamamlanmış JSON dosyalarını listeler.

[Regresyon testi](../../codes/tests/AlgoTrade.Tests/WalkForwardTests.cs) sınama fiyatlarının ilk eğitim seçimini etkilemediğini, sınama sonucunun bağımsız SingleTrader ile eşleştiğini, iptal sonrası tekrar çalışmayı ve JSON/CSV okumasını denetler. Üç türde seri koşum ile üç çalışandan iki çalışana geçilerek sürdürülen koşumun pencere sonuçları karşılaştırılır. Değişen fiyat ve ölçütle devamın reddi de sınanır.
