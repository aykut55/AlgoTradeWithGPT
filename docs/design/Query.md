# Query ve Query Scanner

31.12.2026 · [Otomatik testler](../../codes/tests/AlgoTrade.Tests/QueryTests.cs). [Yol haritası](QueryRoadmap.md)

[Profil sonuçları ve Viewer kontrolleri](QueryAcceptance.md) 34 sorgunun iki sürümünü kapsar. Query gün ve saat filtresini bar açılışına uygular. Stratejinin kendi sinyal filtresi kapanışı kullanır. Bu nedenle saat sınırında ham sinyal aynı olsa bile filtrelenmiş sonuçlar farklı olabilir.

## İlk deneme

F5 ile [15a] seçildiğinde mevcut ReadData profili okunur ve etkin seri üzerinde SimpleQuery çalışır. İlk ve son eşleşme ile son bar konsolda ayrı gösterilir. Son bar eşleşmese de geçmişteki son eşleşme korunur. Tek seri için [16] seçildiğinde üç sorgu aynı veri üzerinde çalışır. [17] etkin profili başlatır. Id 2 BIST ve VİOP taramasıdır. Küçük tarama için Id 0 seçilir. Tarama sırasında V veya sonrasında [17c] Viewer'ı açar.

| Menü | [8] betiği | Kaynak ve çıktı |
|---|---|---|
| [15] hazır veri, [15a] yeniden oku | [11](../../codes/inputs/scripts/runs/11_RunSingleQueryWithProgressAsync.csx) | [QueryConfig](../../codes/inputs/configs/appConfig/QueryConfig.json), outputs/queries/single |
| [16] hazır veri, [16a] yeniden oku | [12](../../codes/inputs/scripts/runs/12_RunMultipleQueryWithProgressAsync.csx) | [MultipleQueryConfig](../../codes/inputs/configs/appConfig/MultipleQueryConfig.json), outputs/queries/multiple |
| [16g] Query Report Viewer | — | /query-report |
| [17] Auto, [17a] New, [17b] Continue | [10](../../codes/inputs/scripts/runs/10_RunQueryScannerWithProgressAsync.csx) | [QueryScannerConfig](../../codes/inputs/configs/appConfig/QueryScannerConfig.json), outputs/queryScanner |
| [17c] veya V | — | /query-scanner |

[15] ve [16] bellekte veri yoksa [2] gibi önce okur. Menü sorgu modunu kullanır. Betiklerde varsayılan ReadData true, yeniden okumamak için ScriptConfig.Args.ReadData false seçilir. 11 ve 12 içinde ScriptConfig.Args.Mode değerini StrategyAndQuery yaparak mevcut strateji ile sorgu birlikte çalıştırılabilir. Betik işlem sayısını, komisyonu ve net sonucu da döndürür. [5] ve [6] normal işlem akışını korur. Sorgu dosyaları bu akışta yüklenmez.

## Çekirdek

[SingleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.Queries.cs) üzerinde SetQuery veya SetQueries çağrısıyla bağlama yapılır. TraderRunMode.StrategyOnly varsayılandır. QueryOnly işlem listesi, pozisyon hareketi ve performans üretmez. StrategyAndQuery önce işlem adımını bitirir, sonra salt okunur bar ve o bardaki strateji sinyali ile uygulanan komutu sorguya aktarır. TradeParams.ExecutionMode emir zamanını seçmeye devam eder. Reset ve Init geçici sonuçları sıfırlar. Son bar, ilk ve son eşleşme bellekte ayrı tutulur. [QueryManager](../../codes/src/AlgoTrade.Core/Trading/Queries/QueryManager.cs) dosya içeriği değişince fabrikayı yeniler. Her çağrı için yeni sorgu örneği oluşturulur.

Sorgu ayarları katalog Args → seçili sürüm Overrides → çağrı Args sırasıyla birleştirilir. [AppConfig](../../codes/inputs/configs/appConfig/AppConfig.json) içindeki QueryConfig.Id ve Version tekli sorguyu seçer. Çoklu ve tarama profillerinde her üyenin takma adı, sürümü ve Args alanı ayrıdır. Aynı sorgu farklı takma adlarla tekrar edilebilir.

| Sorgu | Varsayılan ham koşul | İlk hazır indeks | v2 değişikliği |
|---|---|---|---|
| SimpleQuery | EMA 20 ile EMA 50 kesişimi | 50 | Hızlı periyot 12 |
| SuperTrendQuery | Yönün negatiften pozitife veya tersine dönmesi | 10 | Periyot 21 |
| SimpleMostQuery | Fiyat ile MOST kesişimi | 21 | Periyot 14 |

[EntryConditions](../../codes/src/AlgoTrade.Core/Trading/Strategies/EntryConditions.cs) üç stratejinin ham giriş koşullarını sorgularla paylaşır. Simple ve MOST için 0 ana kesişim, 1 alternatif kesişim, 2 eğim dönüşü, 3 konum, 4 bant, 5 yeniden sınama, 6 beklemeli teyit, 7 konum ve eğimdir. SuperTrend yalnız 0 kullanır. BuyModeIndex ve SellModeIndex bağımsızdır. -1 ilgili yönü kapatır. BuyEnabled, SellEnabled ve FirstSignalBarIndex sorgu profilindedir. Filtreler varsayılan olarak kapalıdır. Filter altında TradeFilter gün ve saat kuralları bar zamanında, seans kapanışı bar aralığında değerlendirilir. Stratejiye ait pozisyon, TP/SL, emir zamanı ve maliyet kuralları ham eşleşmeyi belirlemez.

MultipleTrader aynı bar üzerinde bütün çocukları çalıştırır. Independent ayrı özetler, Consensus tek grup, Both iki türü birlikte verir. Grup tüm üyeler hazırsa hesaplanır. Any en az bir, All tümü, Majority yarıdan fazla üye ister. Karşıt yönler Mixed olarak raporlanır. İşlem bileşkesine oy verilmez.

## Çıktılar ve tarama

Etkileşimli [15], [15a], [16], [16a] koşumlarında sonuç ekranı açık kalır. V ile [16g], Enter veya Esc ile menü açılır. [17], [17a], [17b] için V tarama ekranını açar. Otomatik ve yönlendirilmiş girişte tuş beklenmez.

[16g] tekli ve çoklu sorguların Current ve Archive kayıtlarını Run.json ve Summary.json üzerinden listeler. Seçilen kaydın Matches.jsonl dosyası tarayıcıya aktarılır. Eşleşmeler tarayıcı belleğinde tutulur, sorgu, yön ve tarih aralığına göre süzülür, sayfa başına 100 kayıt gösterilir. Son bar ve son eşleşme özetleri tüm koşuma aittir. Rapor açmak yeni hesaplama başlatmaz.

Normal sorgu koşumları Current içinde Run.json, Summary.json ve aynı eşleşmeleri içeren Matches.jsonl, Matches.txt ve Matches.csv üretir. JSONL her satırda bir eşleşme saklar ve Viewer kaynağıdır. QueryMatchTable bu dosyayı sırayla okuyarak CSV ve sabit genişlikli TXT üretir. CSV noktalı virgülle ayrılır, ondalık nokta kullanır ve gösterge değerlerini tam hassasiyetle saklar. TXT, SingleTrader ile aynı ReportLine sınıfını kullanır. Sorgu adları, sembol, periyot, üretim zamanı, bar sayısı ve tarih aralığını başlıkta gösterir. Sütun adlarının üzerinde eşittir, altında tire çizgisi bulunur. Sağa hizalı sütunlar dikey çizgiyle ayrılır. Gösterge değerleri dört ondalıkla yazılır. Sütun genişlikleri geçici dosya üzerinden ölçülür. Üç çıktı da tamamlandığında koşum yayımlanır. Başarılı yeni koşumda önceki Current arşivlenir. Her eşleşmenin First ve Second sayısal alanları Summary.json içindeki Schema ile açıklanır. İndeksler sıfırdan başlar. Sorgu eşleşmesi gerçekleşmiş işlem sayılmaz.

Tarama profili 0 tek VİOP sembolü ve 01 periyodu, profil 1 THYAO, GARAN ve VIP-X030-T için 05 ve 60, profil 2 tüm BistHisse ve Viop serileridir. Profil 2 BistHisse için 01 periyodunu dışlar. Piyasa keşfi, filtre seçimi, sınırlı paralellik, çalışan bilgisi ve sıralı yazım Strategy Scanner ile ortaktır. Her seri bir kez okunur. AllBars, LastBar ve LastNBars yalnızca raporlama penceresini değiştirir. Oranın paydası hazır bar sayısıdır.

Current altında Run.json, State.json, Activity.json, Rows.jsonl ve Results.csv/txt saklanır. Tamamlanan seri grubu devam noktasıdır. Auto uyumlu yarım taramayı sürdürür. Continue veri, filtre, sorgu kaynağı, derleme veya parametreler değiştiyse reddedilir. New yeni bir koşum açar. Tarama sırasında yalnızca özet, ilk ve son eşleşme ile son bar tutulur. Viewer geçmiş koşum seçimi, canlı ilerleme, son beş satır, piyasa başına ilk on, filtreler, sıralama, sayfalama ve CSV dışa aktarma sağlar.

## Genişletilmiş katalog ve karma hesaplar

İlk üç bağımsız sorgunun dışında 31 CSX dosyası StrategyEntryQuery kullanır. QueryManager her yeni sorguya ilgili stratejinin ayrı bir örneğini bağlar. Dosya içeriği tarama kimliğine katılır. Parametreler QueryConfig.json üzerinden gelir. Strateji kendi özel SingleTrader bağlamında hazırlanır. Bu bağlamda emir, pozisyon, komisyon, TP/SL veya performans hesabı yürütülmez. Stratejinin ham koşul bildirdiği bar hazır sayılır. İlk iki gösterge sütunu kullanılır, eksik seri yerine kapanış gösterilir. Pozisyona bağlı özel stratejilerde bağlam pozisyonsuz kalır. İlk giriş dışındaki pozisyon yönetimiyle eşitlik varsayılmaz.

CSX 12 içinde ScriptConfig.Args.Mode varsayılan olarak QueryOnly değerindedir. StrategyAndQuery ile normal MultipleTrader grubu çalıştırılır. Hesaplar işlem kararlarını tamamladıktan sonra gözlemci sorgular aynı barda sırayla değerlendirilir. Oy sayısına katılmazlar. Accounts nesnesi sorgu takma adını etkin bir işlem çocuğunun Id değerine, Main veya QueryOnly değerine bağlar. Örneğin {"Mode":"StrategyAndQuery","Accounts":{"trend":"QueryOnly","most":"Main"}}. Eşleme verilmezse Main seçilir. QueryOnly gözlemcisi strateji komutu almaz. Sorgu özeti ve gerçekleşen işlemler farklı kavramlardır.

## Grafik ve tarama tekrarı

[15b] ve [16b] son, [15c] ve [16c] arşiv koşumunu açar. [15d] ve [16d] her arşiv kaydı için ayrı, zaman damgalı Reports dizininde TXT ve CSV üretir. Eski kayıtlar korunur. Yeni koşumlarda Chart.bin satırı zaman (Int64 ticks), açılış, yüksek, düşük, kapanış ve özet sırasındaki her hesap için iki Double değerden oluşur. Hazır olmayan gösterge NaN olarak saklanır. Bar başına 40 + 16 × sorgu sayısı bayt gerekir. Grafik verisi olmayan kayıtlar yalnız tablo olarak açılır. Eşleşmeden seçilen bara geçilebilir.

[17c] içinde sembol düğmesi o serideki sorguları yeniden çalıştırır. Güncel planın parmak izi ve seçilen özet doğrulanır. Sonuç outputs/queries/replay altında ayrı saklanır. Tekrar bağlantısı en son doğrulanan kaydı açar. Isı haritası yönü ve geçen bar sayısını, karşılaştırma aynı piyasa, sembol, periyot ve sorgu adındaki sayı ve son sinyal farklarını gösterir. Farklı parametreli profiller de karşılaştırılabilir. Bu karşılaştırma profillerin özdeş olduğunu kanıtlamaz.

## Sınırlar

Varsayılan taramada yalnızca özet saklanır. AppConfig.json içindeki AppSettings.QueryScannerConfig.Args altına `"MatchesOnly": true` eklenirse seçilen sonuç penceresindeki eşleşmeler de saklanır. Her başarılı sembol ve periyot için Matches altında ilk satır numarasını taşıyan tek JSONL dosyası yazılır. Örneğin ilk seri için Matches/00000001.jsonl oluşur. Alias alanı hesapları ayırır. Hiç eşleşme yoksa dosya boştur. Yarım kalan koşumun geçerli satır sınırı State.json içindeki Done değeridir. Ayrıntı ayarının değiştirilmesi yeni koşum gerektirir.

Sekiz tekli ve çoklu sorgu, sembol ve periyot birleşimi aynı 512 barlık örneğin farklı seri etiketleriyle çoğaltılmasıyla sınandı. Test, satır sayısını ve JSONL eşleşmelerini denetler. Piyasa fiyatlarını veya periyot dönüşümünü doğrulamaz.

Katalog 34/34 düzeyinde. Bağımsız teyitli sorgular ve sorgu optimizasyonu kapsam dışındadır.
