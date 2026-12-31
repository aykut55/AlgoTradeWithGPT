# MultipleTrader tasarımı

[PortfolioTrader](PortfolioTrader.md) içinde yalnız MainTrader sermaye kullanır. Çocuklar karar üretmeye devam eder. Açılış öncesindeki kapanmış işlem sayısı, bileşke hesaplanırken aynı bardaki çıkışın ve tekrar giriş kuralının korunmasını sağlar.

[CSX 12 karma koşumunda](Query.md) işlem çocukları ve Main kararı tamamlandıktan sonra gözlemci sorgular çalışır. Gözlemciler oy veren Children ve Results listelerine katılmaz. Yalnız bu modda ek hesaplar ayrılır.

[Çoklu sorgu](Query.md) modunda çocuklar emir üretmez. İstenirse grup sonucu Any, All veya Majority ile aynı bar sonunda hesaplanır. İşlem bileşkesi bu akışta başlatılmaz.

[ReplaySignalStrategy](ReplaySignalStrategy.md) çocuk profili olarak seçilebilir. Her çocuk kendi dosyasını okur. Ana hesap bileşke kararını kullanır. SignalExport açık hesaplar ayrı Signals.csv üretir.

28.12.2026 · **İlk çalışan sürüm** · Profil yönetimi, çocuklar, ana hesap, seri ve paralel bar döngüsü, Majority ve Net CSX kuralları, menü ve 02 scripti uygulandı. Ana hesap grafiği ve ortak Signals paneli eklendi. Hesap raporları ayrı klasörlere yazılır. Grup arşivi ve teyitli koşum sonraki sürümlerde eklendi. Çocukların ve bileşkenin parametreleri sabittir. [Confirmed MultipleTrader Optimization](Optimization.md#confirmed-multipletrader-optimization) ile yalnızca teyit parametreleri taranır.

[Mevcut motor](Trader.md) · [SingleTrader incelemesi](SingleTraderAnaliz.md) · [refProje](refProje/Senaryolar.md#birden-fazla-kararın-birleşmesi) · [Koşum scriptleri](RunScripts.md)

## Teyitli MultipleTrader

29.12.2026 · [13] ve [06_RunConfirmedMultipleTrader.csx](../../codes/inputs/scripts/runs/06_RunConfirmedMultipleTrader.csx) aynı akışı çalıştırır. AppConfig.json içindeki MultipleTraderConfig çocuk stratejileri, bileşkeyi ve ana hesabı belirler. ConfirmedTraderConfig profilinin Buy ve Sell kuralları [10] ile ortaktır. Bu profili değiştirince iki koşumun da teyit ayarları değişir.

1. Çocuklar [6] ile aynı seri veya paralel düzende çalışır. Bileşke ve yeniden giriş kuralları ana hesaba gönderilecek hedefi belirler.
2. Sanal hesap MainTrader’dır. NextBarOpen kullanıldığında emir gerçekleşmeden teyit süresi başlamaz. Çocukların her biri için ayrı teyit hesabı açılmaz.
3. Gerçek hesap ana hesabın işlem parametrelerini kopyalar. Çıkış ve filtre yönetimi merkezidir. ConfirmationStrategy gerçekleşen sanal pozisyonu izler. Her bar sonunda iki hesap Bars.csv içinde karşılaştırılır.

[13] grafiğinin açılması için MultipleTraderLists CSV/TXT ve arşiv dosyalarının tamamlanması gerekmez. Bar Kararları tablosu bellekteki grup verisini kullanır. Dosyalar hazır olunca koşum klasörü tek seferde yayımlanır. Bu sırada grafikten Report Viewer açılırsa koşum kimliği denetlenir. Önceki koşumun dosyası açılmaz.

Koşum dizini `outputs/logs/confirmedMultipleTrader/Current` olur. Önceki sonuç Archive altına taşınır. Ana hesap rapor profilinde etkin olan MultipleTraderLists dosyaları çocuk kararlarını ve ana hesabı gösterir. SaveBinary açıksa Virtual.stb, Actual.stb ve Waiting.bin ile birlikte MultipleTrader.mtb kaydedilir. Bu dosyada çocukların ortak tablo için gereken sinyal, pozisyon, yön ve işlem fiyatları ile grup kararları saklanır. Çocuk başına ayrı STB üretilmez.

[13a] son koşumu, [13b] seçilen koşumu açar. Grafikte Entry Confirmation sanal ve gerçek sinyalleri seçer. MultipleTrader menüsündeki Bar Kararları çocukların oylarını gösterir. Report Viewer iki hesabı Teyitli MultipleTrader grubunda listeler. [13c] güncel ReportConfig ile `outputs/logs/replay/confirmedMultipleTrader/<RunId>/Current` altında Virtual ve Actual raporlarını ve etkin ortak grup dosyalarını üretir.

## Hızlı kullanım

1. [AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içindeki AppSettings.MultipleTraderConfig.Id ile 0 veya 1 seç. Etkin dosya [MultipleTraderConfig.json](../../codes/inputs/configs/appConfig/MultipleTraderConfig.json). Otomatik çalışma tercihi ve mevcut ScriptConfig.File değiştirilmedi.
2. Menüde [6] ile veriyi oku ve çalıştır. Veri zaten bellekteyse [3] ile grubu çalıştır. Alternatif olarak [8] menüsünde 02 scriptini seç. Script varsayılan olarak veriyi okur. ScriptConfig.Args.ReadData false ise mevcut veriyi kullanır.
3. Konsolda ana hesap ve her çocuk için bar, işlem, komisyon ve net sonuç görünür. Script dönüşü outputs/scripts/LastRun.json içine yazılır. [3] ve [6] tekli raporları silmez.
4. [MajorityConsensus.csx](../../codes/inputs/scripts/consensus/MajorityConsensus.csx) ve [NetConsensus.csx](../../codes/inputs/scripts/consensus/NetConsensus.csx) içinde Source alanı Position veya RawStrategySignal kabul eder. Varsayılan örnekler Position kullanır. Ham oylamada None çekimserdir. Hiç oy yoksa None üretilir. Majority kalan oyların yarısından fazlasını arar. Net sabit eşiği kullanır.
5. Ana hesapta kâr al ve zarar kes sonrasında varsayılan olarak bileşke değişimi beklenir. Seans kapanışında ek bekleme uygulanmaz. [Yeniden giriş](#72-stop-sonrası-tekrar-giriş) kuralları iki profilde de ReEntry alanından yönetilir.

## 1. Bir bakışta

**Bir MultipleTrader, N bağımsız SingleTrader ve tek bir ana hesap.** Çocuklar aynı sembol ve periyodun aynı barını işler. Her çocuğun stratejisi kendi alım satım kararlarını verir. Bütün çocuklar o barı tamamladığında MultipleTrader oyları birleştirir. Ana hesap kendi pozisyonuna, zaman kurallarına ve koruyucu çıkışlarına göre hareket eder.

Örneğin üç çocuktan ikisi Long, biri Short olsun. Çoğunluk AL der. Ana hesap zaten Long ise miktar artmaz. Ana hesabın stopu tetiklenirse çocuklar Long kalsa bile ana hesap kapanır. Çocukların pozisyonları bu yüzden değiştirilmez. Aynı anda çocuklar kârdayken ana hesap zararda olabilir.

| Kullanıcının belirlediği kapsam | İlk sürüm için önerim |
|---|---|
| N çocuğu grup oluştursun, Reset ve Init her çocuğa ulaşsın | Etkin kayıt başına bir nesne, sabit kimlik ve bağımsız durum |
| Her barda çocuklar birlikte ilerlesin | Aynı bar için eşzamanlı çalışma, tüm sonuçlar için bekleme ve ardından tek karar |
| Ortak sonuç AL / SAT / FLAT olsun | Gerçekleşmiş yönlerin çoğunluğu, eşitlikte Flat. Diğer kurallar seçilebilir |
| Ana hesap kendi kâr al, zarar kes, pozisyon kapatma ve zaman filtrelerini işletsin | Ana hesapta SingleTrader emir motorunu kullan, karar kaynağını ayır |
| Grafik ve kayıtlar | Tamamlanan koşum bellekten çizilir. Her hesabın raporları ayrı yazılır. Arşivden grafik açma planlanıyor. |

**Sınır** — İlk sürüm aynı seride strateji birleştirir. Her çocuk kendi sanal hesabına sahiptir. Ana hesabın sermayesi bölünmez. Çocukların P&L, işlem ve komisyonları ana hesaba eklenmez. Çok sembollü ortak portföy, farklı takvimleri eşleme ve teminat havuzu ayrı konulardır. Optimizasyon için bu aşamada kod, ayar veya menü önerilmiyor.

## 2. Nesne sahipliği

```mermaid
flowchart TD
    Menu["Menü 3 / 6"] --> Flow["Ortak MultipleTrader koşumu"]
    Script["Menü 8 veya otomatik · 02 CSX"] --> Flow
    Flow --> Manager["AlgoTrader ve TraderManager"]
    Manager --> MT["MultipleTrader"]
    MT --> A["Çocuk A · EMA hızlı"]
    MT --> B["Çocuk B · EMA yavaş"]
    MT --> C["Çocuk C · SuperTrend"]
    A --> Votes["Aynı barın oyları"]
    B --> Votes
    C --> Votes
    Votes --> Decision["Bileşke hedef yön"]
    Decision --> Main["Ana hesap · bağımsız filtreler ve emirler"]
    Main --> Result["Ana pozisyon, işlem geçmişi ve metrikler"]
```

**Önerilen nesneler**

| Nesne | Sorumluluk |
|---|---|
| `AlgoTrader` | Aktif veriyi ve göstergeleri sağlar. Bar aralığını, iptali ve ilerlemeyi yönetir. |
| `TraderManager` | Bu koşumun etkin listesine yalnızca grubu alır. Önceki menü işlemlerinden kalan trader’ları çalıştırmaz. |
| `MultipleTrader : Trader` | Çocukları kurar, her barı eşgüdümler, oyları değerlendirir ve son kararı tutar. Ana hesabın ayar ve sonuçlarını dışarı açar. |
| `Children` | N adet SingleTrader. Her birinin kendi stratejisi, TradeParams kopyası, Position, TradeHistory, Lists, sayaçları ve bekleyen emirleri vardır. |
| `MainTrader` | MultipleTrader’ın içindeki ana hesap. Bir SingleTrader daha kullanılarak mevcut fiyat, komisyon, stop, muhasebe ve rapor kodu paylaşılır. Oy hakkı yoktur. |
| `IConsensusStrategy` | Her çocuğun ham sinyalini, gerçekleşmiş pozisyonunu ve o bara kadarki performansını salt okunur biçimde alır. Seçilen kurala göre hedef yönü ve gerekçeyi hesaplar. Emir vermez. |

N=3 için yöneticide **1 etkin grup**, grup içinde **3 oy veren çocuk ve 1 ana hesap** bulunur. Çocuklar `manager.CreateSingleTrader()` ile kaydedilirse yönetici onları ayrıca çalıştırır. Bu nedenle grup kendi içinde oluşturur. Aynı gruba tekrar girildiğinde eski kayıtlar biriktirilmez. Tekli menüye dönüldüğünde grup etkin listeye girmez.

Grubun `Position`, `TradeHistory`, `Lists`, `Statistics`, `Performances` ve `Metrics` erişimleri ana hesaba yönlenir. İkinci bir muhasebe defteri tutulmaz. Grup son hedef ve gerekçeyi LastDecision ile sunar. Kalıcı çocuk anahtarı örneğin `ema-fast`, çalışma anındaki sayısal `Trader.Id` ise logda ayrıca gösterilir.

## 3. Konfigürasyon

### 3.1. Kullanıcı nerede neyi değiştirir?

| Dosya | Kullanım |
|---|---|
| [AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) | Tek giriş noktası. Veri, etkin grup profili, koşum scripti, grafik ve rapor seçimleri |
| `MultipleTraderConfig.json` | Grup profilleri, ana hesap ayarları, çocuk listesi, eşzamanlı çalışma ve oy kuralı |
| [StrategyConfig.json](../../codes/inputs/configs/appConfig/StrategyConfig.json) | Mevcut strateji CSX yolları, sürümleri, varsayılan parametreleri |
| [TradeParamsConfig.json](../../codes/inputs/configs/appConfig/TradeParamsConfig.json) | Ana hesap ve her çocuk için seçilebilen mevcut işlem profilleri |
| [MarketConfig.json](../../codes/inputs/configs/appConfig/MarketConfig.json) | Etkin sembolün piyasa, çarpan ve maliyet bilgileri |
| [ReportConfig.json](../../codes/inputs/configs/appConfig/ReportConfig.json) ve [ChartConfig.json](../../codes/inputs/configs/appConfig/ChartConfig.json) | Mevcut grafik tercihleri kullanılır. Her hesabın kendi rapor profili uygulanır. |

İlk blok 02 scriptini otomatik çalıştırmak için seçilebilecek ayarları gösterir. Otomatik koşum için ayrıca RunMode değeri Automatic ve ScriptConfig.RunOnAutomatic değeri true olmalıdır. Örnekteki süreler, eşikler ve stratejiler deneme amacıyla seçildi.

**AppConfig.json parçası** — Mevcut tek `AppSettings` kökünün içinde `StrategyConfig` sonrasına yeni grup seçimi eklenir. `ScriptConfig` zaten vardır. Aşağıdaki iki bölüm ilgili yerlerinde kullanılır. Diğer alanlar ve mevcut sıra korunur.

```json
{
  "AppSettings": {
    "ScriptConfig": {
      "File": "02_RunMultipleTraderWithProgressAsync.csx",
      "ArchiveFile": "",
      "RunOnAutomatic": false,
      "Args": { "ReadData": true }
    },
    "MultipleTraderConfig": {
      "File": "MultipleTraderConfig.json",
      "Id": 0,
      "Args": {}
    }
  }
}
```

**Karar** — MultipleTraderConfig.json içinde birden fazla bağımsız grup profili tanımlanır. AppSettings.MultipleTraderConfig.Id yalnızca bir grup seçer. Id sıfır veya daha büyük, dosyada benzersiz bir tam sayıdır. Name görünen addır. Dizideki sıra seçimi etkilemez. Bilinmeyen veya tekrarlanan grup kimliğinde koşum başlamaz. Seçilmeyen grubun çocukları oluşturulmaz ve scriptleri derlenmez.

| Id | Name | Etkin çocuklar | Bileşke | Ana hesabın stop / hedef oranı |
|---|---|---|---|---|
| 0 | Default | EMA 10/30, EMA 20/50, SuperTrend | MajorityConsensus | %2 / %5 |
| 1 | EMA Group | EMA 5/15, 10/30, 20/50, 30/75, 50/100 | NetConsensus, en az 2 net oy | %3 / %6 |

Aşağıdaki örnekte Args boşken yalnızca Id değerini 0’dan 1’e değiştirmek yeterlidir. Ana hesabın işlem ve rapor ayarları, çocuklar, eşzamanlılık ve bileşke scripti birlikte değişir. Grup değişikliğinde önceki grubun durumu ve bekleyen emirleri taşınmaz. Aynı çocuk kimliği farklı gruplarda kullanılabilir. Arşivde grup Id ve çocuk Id birlikte değerlendirilir.

**MultipleTraderConfig.json** — İlk grup aynı EMA stratejisini iki farklı ayarla ve bir SuperTrend stratejisiyle çalıştırır. Bir çocuk eklemek için tek bir kayıt eklenir. `Enabled` kapatılırsa o çocuk oluşturulmaz ve oy hesabına girmez. `SingleTraderCount` sadece bağımsız SingleTrader akışında kullanılır.

```json
{
  "MultipleTrader": [
    {
      "Id": 0,
      "Name": "Default",
      "Execution": { "ParallelEnabled": false, "MaxDegreeOfParallelism": 3 },
      "ReEntry": {
        "AfterStopLoss": "WaitConsensusChange",
        "AfterTakeProfit": "WaitConsensusChange",
        "AfterSessionEnd": "Immediate"
      },
      "Consensus": {
        "File": "../../scripts/consensus/MajorityConsensus.csx",
        "Args": { "Source": "Position" }
      },
      "Main": {
        "TradeParamsConfig": {
          "Id": 0,
          "Args": {
            "ExecutionMode": "NextBarOpen",
            "ExitManagementMode": "Central",
            "FilterManagementMode": "Central",
            "EnableLong": true,
            "EnableShort": true,
            "Signals": { "BuyEnabled": true, "SellEnabled": true, "FlatEnabled": true },
            "TradeFilter": {
              "FilterDays": true,
              "Days": ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"],
              "FilterTime": true,
              "Start": "09:30:00",
              "End": "18:00:00",
              "CloseAtSessionEnd": true,
              "SessionEnd": "18:00:00"
            },
            "StopLoss": { "Enabled": true, "Mode": "Percent", "Basis": "Gross", "Value": 2 },
            "TakeProfit": { "Enabled": true, "Mode": "Percent", "Basis": "Gross", "Value": 5 }
          }
        },
        "ReportConfig": { "Id": 0, "Args": {} }
      },
      "Children": [
        {
          "Id": "ema-fast",
          "Name": "Hızlı EMA",
          "Enabled": true,
          "StrategyConfig": { "Id": "SimpleStrategy", "Version": "v1", "Args": { "FastEmaPeriod": 10, "SlowEmaPeriod": 30 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        },
        {
          "Id": "ema-slow",
          "Name": "Yavaş EMA",
          "Enabled": true,
          "StrategyConfig": { "Id": "SimpleStrategy", "Version": "v1", "Args": { "FastEmaPeriod": 20, "SlowEmaPeriod": 50 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        },
        {
          "Id": "supertrend",
          "Name": "SuperTrend",
          "Enabled": true,
          "StrategyConfig": { "Id": "SuperTrendStrategy", "Version": "v1", "Args": { "Period": 10, "Multiplier": 3.0 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        }
      ]
    },
    {
      "Id": 1,
      "Name": "EMA Group",
      "Execution": { "ParallelEnabled": true, "MaxDegreeOfParallelism": 4 },
      "Consensus": {
        "File": "../../scripts/consensus/NetConsensus.csx",
        "Args": { "Source": "Position", "MinNetCount": 2 }
      },
      "Main": {
        "TradeParamsConfig": {
          "Id": 0,
          "Args": {
            "ExecutionMode": "NextBarOpen",
            "ExitManagementMode": "Central",
            "FilterManagementMode": "Central",
            "EnableLong": true,
            "EnableShort": true,
            "Signals": { "BuyEnabled": true, "SellEnabled": true, "FlatEnabled": true },
            "StopLoss": { "Enabled": true, "Mode": "Percent", "Basis": "Gross", "Value": 3 },
            "TakeProfit": { "Enabled": true, "Mode": "Percent", "Basis": "Gross", "Value": 6 }
          }
        },
        "ReportConfig": { "Id": 0, "Args": {} }
      },
      "Children": [
        {
          "Id": "ema-5-15",
          "Name": "EMA 5/15",
          "Enabled": true,
          "StrategyConfig": { "Id": "SimpleStrategy", "Version": "v1", "Args": { "FastEmaPeriod": 5, "SlowEmaPeriod": 15 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        },
        {
          "Id": "ema-10-30",
          "Name": "EMA 10/30",
          "Enabled": true,
          "StrategyConfig": { "Id": "SimpleStrategy", "Version": "v1", "Args": { "FastEmaPeriod": 10, "SlowEmaPeriod": 30 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        },
        {
          "Id": "ema-20-50",
          "Name": "EMA 20/50",
          "Enabled": true,
          "StrategyConfig": { "Id": "SimpleStrategy", "Version": "v1", "Args": { "FastEmaPeriod": 20, "SlowEmaPeriod": 50 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        },
        {
          "Id": "ema-30-75",
          "Name": "EMA 30/75",
          "Enabled": true,
          "StrategyConfig": { "Id": "SimpleStrategy", "Version": "v1", "Args": { "FastEmaPeriod": 30, "SlowEmaPeriod": 75 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        },
        {
          "Id": "ema-50-100",
          "Name": "EMA 50/100",
          "Enabled": true,
          "StrategyConfig": { "Id": "SimpleStrategy", "Version": "v1", "Args": { "FastEmaPeriod": 50, "SlowEmaPeriod": 100 } },
          "TradeParamsConfig": { "Id": 1, "Args": { "ExecutionMode": "CurrentBarClose" } },
          "ReportConfig": { "Id": 0, "Args": {} }
        }
      ]
    }
  ]
}
```

### 3.2. Ayarların çözülmesi ve izolasyon

**Karar** — Her çocuk Id, Name, Enabled, StrategyConfig, TradeParamsConfig ve ReportConfig alanlarıyla tanımlanır. Id grup içindeki kalıcı kimliktir. Name ekranda gösterilir ve değiştirilmesi eşleşmeyi bozmaz. StrategyConfig için Id, Version ve Args seçilir. TradeParamsConfig ve ReportConfig için ayrı ayrı Id ve Args seçilir. Mevcut profil dosyaları kullanılır. Aynı rapor profili seçilse bile çocuğun Args değişiklikleri diğer hesaplara geçmez. Rapor tercihleri yalnızca çıktı aşamasını etkiler.

1. Aktif sembol ve periyot mevcut ReadData seçimiyle bulunur. Bütün çocuklar aynı bar listesini, aynı aralığı ve aynı zaman damgalarını kullanır. İlk sürümde çocuk bazında başka bir karar serisi seçilmez.
2. Grup, seçilen dosyadan Id ile bulunur. `MultipleTraderConfig.Args` son katmandır. Nesneler alan alan birleştirilir. Çocuk değişiklikleri dizi sırasıyla eşleştirilmez. Örneğin `Args.ChildrenById.ema-fast.StrategyConfig.Args.FastEmaPeriod` yalnız o çocuğu değiştirir. Tanımsız anahtar ve kısmi dizi değişimi reddedilir.
3. Strateji, işlem ve rapor dosyalarının yolları AppSettings’teki mevcut bağlantılardan gelir. Tekli koşumun seçili Id, Version ve Args alanları gruba otomatik taşınmaz. Her çocuk kendi seçimlerini açıkça yapar. Böylece tekli EMA parametreleri SuperTrend’e geçmez.
4. Strateji önceliği mevcut yükleyicideki gibi sırasıyla Default.Args, strateji Args, Overrides, sürüm Overrides ve çocuğun StrategyConfig.Args değerleridir. Göreli CSX yolu strateji profil dosyasına göre çözülür.
5. İşlem ayarları kök Default, BaseId zinciri, sembol istisnaları ve ilgili hesabın TradeParamsConfig.Args sırasıyla çözülür. Ardından mevcut piyasa çözümlemesi uygulanır. Çocuklarda stratejinin TradeFilter ve mod eşlemesi de mevcut tekli akıştaki gibi yürütülür. Ana hesaba çocukların strateji ayarları taşınmaz. Her hesap için sonuç doğrulanır ve bağımsız kopya bağlanır.
6. Örnekte çocukların işlem profili 1, mevcut OnlyBuySell profilidir. Ana profil 0’ın sembol istisnaları olabildiği için izinler örnekte açık yazıldı. Çocuklara bağımsız stop veya zaman filtresi de verilebilir. Bu değişiklikler çocuğun oyunu etkileyebilir. Karşılaştırmada her çocuk **aynı etkin ayarlarla** tek başına çalıştırılmalıdır.
7. Yapılandırma bir kez çözülür ve koşum boyunca değişmez. Başlangıçta profil sürümü, etkin parametreler ve kaynağın özeti tutulur. Aynı çocuk Id değeri iki kez kullanılamaz. Boş etkin liste, geçersiz CSX, eksik bileşke scripti, geçersiz eşik ve uyumsuz ana hesap yönetim modu ilk bar öncesi ilgili alan yoluyla bildirilir. Tekli kullanımda grup seçimi zorunlu olmaz.

## 4. Menü ve CSX nasıl çalışacak?

[02_RunMultipleTraderWithProgressAsync.csx](../../codes/inputs/scripts/runs/02_RunMultipleTraderWithProgressAsync.csx) ve menü aynı [konsol metoduna](../../codes/AlgoTrade.Console/Program.cs) yönlenir. [IWorkflowSession](../../codes/src/AlgoTrade.Core/Scripting/WorkflowScript.cs) hem özet döndüren RunMultipleTrader hem de geriye uyumlu MultipleTrader çağrısını sunar.

| Başlatma | Veri | Ortak işlem |
|---|---|---|
| [3] MultipleTrader | Menüdeki aktif veri. Yoksa önce veri okunması istenir | Seçili profili çalıştır |
| [6] Read Data + MultipleTrader | ReadData ile yeniden oku | Aynı profili çalıştır |
| [8] Run Script → 02 | ScriptConfig.Args.ReadData true ise oku, false ise yüklü veriyi kullan | Aynı koşum servisine git |
| Automatic | ScriptConfig.RunOnAutomatic etkin ve File 02 ise scripti bir kez çalıştır | Menü bekleme. Çakışan otomatik işler reddedilir |

**Üç ayrı sorumluluk**

- **02 koşum scripti** veri okur veya paylaşır, oturumu çağırır, ilerlemeyi ve sonucu iletir. Bar döngüsünü ve oy kurallarını tekrar yazmaz. `RunMode` ile grafik etkinliği birbirinden bağımsız kalır.
- **Çocuk strateji scriptleri** mevcut CSX dosyalarıdır. [StrategyManager.Load](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs) ile yüklenir. Aynı kaynağın derlenmiş kodu paylaşılabilir. Her Id için ayrı strateji örneği ve ayrı Args gerekir. Mevcut yönetici son kaynağı hatırlar. A–B–A dizisinde tekrar derlemeyi azaltmak için aynı kaynaklar yapılandırma sırasında birlikte hazırlanabilir. Oy dizisi her zaman profil sırasına döner.
- **Bileşke stratejisi** ilk sürümden itibaren ayrı bir CSX dosyasında tanımlanacak. Koşum scripti değişmeden grup profilinden başka bir bileşke stratejisine geçilebilecek.

### Bileşke CSX sözleşmesi

**Tasarım kararı** — Her grup bir bileşke scripti seçer. İlk örnek `MajorityConsensus.csx` olacak. `Consensus.File` yolu grup profil dosyasına göre çözülür. `Consensus.Args` yalnız bu scriptin parametreleridir. Örneğin net fark kuralına geçmek için ilgili grup içindeki Consensus bölümü aşağıdaki gibi değiştirilir.

```json
{
  "Consensus": {
    "File": "../../scripts/consensus/NetConsensus.csx",
    "Args": { "Source": "Position", "MinNetCount": 2 }
  }
}
```

- Dosya oy kuralını belirler. İkinci bir Mode seçimi gerekmez. Çoğunluk, net fark, oybirliği ve tek taraflı oy kuralları ayrı scriptler olarak eklenebilir. Özel bir script iki sinyal grubunu ve getiri geçmişini aynı anda değerlendirebilir.
- Mevcut StrategyManager çocukların IStrategy örneklerini üretir. Bileşke yükleyicisi ayrı bir `IConsensusStrategy` örneği üretir. Kaynak yapılandırmada derlenir, parametreler ilk bardan önce doğrulanır. Her grup kendi örneğini kullanır. Kaynak değişiklikleri sonraki koşumda geçerli olur. Aynı koşum içinde dosya tekrar okunmaz.
- MultipleTrader her adımda çocukları bekledikten sonra `EvaluateConsensusSignal(context)` çağrısını bir kez yapar. Bağlam, çocukların salt okunur sonuçlarını ve güncel bar indeksini taşır. Bileşke scriptine değiştirilebilir trader nesneleri verilmez.
- Sonuç Buy, Sell, Flat veya None ve bir karar gerekçesidir. None yeni emir üretmez. Flat açık pozisyonu kapatma hedefidir. StopLoss, TakeProfit, Skip veya tanımsız bir dönüş geçersizdir. Script hatasında grup ve bar bilgisiyle koşum durur. Hata sessizce Flat sayılmaz.
- Ana hesabın kuralları bileşkeden önceliklidir. Yeniden giriş kuralı yalnızca ana hesaba iletilen hedefi sınırlar. Bileşke scripti pozisyon açmaz, TP/SL çalıştırmaz ve komisyon hesaplamaz. Reset ve Init sırasında önceki koşumun karar durumu temizlenir. Terminate sırasında scriptin yaşam döngüsü de kapatılır.

**Örnek karar** — Üç çocuk Long, Long ve Short taşıyorsa MajorityConsensus AL üretir. Yukarıdaki NetConsensus ise fark 1 kaldığı için FLAT üretir. Çocuklar ve ana hesap ayarları iki koşumda da aynı kalabilir.

### Koşum scripti

02 scripti seçili oturumu kullanır. İptalde kısmi çalışma başarılı sayılmaz. Sonuçta ProfileId, Name, Workers, Main, Children ve LastTarget bulunur. Her çocuk Id, Name ve Result taşır. Hesap özetlerinde TraderSummary kullanılır.

## 5. Yaşam döngüsü ve eşzamanlı adım

### Mevcut sınıflara bağlantı

- [AlgoTrader.ConfigureMultipleTrader](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) grubu oluşturur. [TraderManager.ConfigureGroup](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs) bu koşum için yalnızca grubu etkinleştirir. Önceki kayıtlar korunur.
- [MultipleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs) ana hesabı ve çocukları hazırlar. Terminate sonrasında ReleaseRunData veri ve strateji bağlantılarını bırakır.
- [AppConfigLoader.ReadMultipleTrader](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.MultipleTrader.cs) grubu çalıştırma anında çözer. [Profil çözümleyicisi](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.Profiles.cs) her hesap için aynı piyasa ve strateji kurallarını uygular. Dosya içerikleri grup yapılandırması boyunca yola göre paylaşılır.

### Configure → Reset → Init → Run → Terminate

| Çağrı | MultipleTrader davranışı |
|---|---|
| Configure | Profili çöz. Etkin çocukları ve ana hesabı kur. Her birine aynı veri, ayrı ayarlar ve kendi strateji bağlantısını ver. Yönetici gruba tekli varsayılan stratejiyi bağlamasın. |
| Reset | Önce grup bar sayacı, karar geçmişi, işçi durumunu temizle. Her çocuğun Reset metodunu profil sırasıyla, sonra ana hesabın Reset metodunu çağır. Kimlik ve bağlı girdileri koru. |
| Init | Reset çağrılmamış olsa da grup durumunu temizle. Çocukları sırayla, sonra ana hesabı Init ile hazırla. Her hesabın başlatılma girişimini takip et. Paylaşımlı göstergeleri bu aşamada hazırla. |
| Run | MultipleTrader.RunOneStep(i) her etkin çocuğun SingleTrader.RunOneStep(i) metodunu aynı indeksle tam bir kez çağırır. Bütün çocuklar tamamlandıktan sonra bileşke ve ana hesap işlenir. |
| Terminate | Çalışan tüm adımları bekle. Başlatılması denenmiş her hesap için bir kez Terminate çağır. Tamamlananların analizini al. Çıktı için gereken veriyi koru, ardından bağlantıları bırak. |

### Bir bar tam olarak nasıl işlenir?

```text
MultipleTrader.RunOneStep(i)
    Children[0].RunOneStep(i)
    Children[1].RunOneStep(i)
    ...
    Children[N-1].RunOneStep(i)
    Bütün çocukların i barını tamamladığını doğrula
    context = BuildConsensusContext(i)
    decision = EvaluateConsensusSignal(context)
    MainTrader.RunOneStep(i, decision)
    Bileşke, uygulanan emir, ana pozisyon ve gerekçe kaydedilir
    İlerleme bir kez güncellenir
    Sonraki bara geçilir
```

**Çağrı sözleşmesi** — Dış bar döngüsü AlgoTrader’da kalır. TraderManager yalnızca grubu çağırır. Grup çocukları doğrudan çağırır. Çocuklar kendi içlerinde bir sonraki bara geçmez. Ana hesap Children dizisine dahil edilmez. Bu sıralama hem seri hem paralel yürütmede geçerlidir. Çocukların birbirlerine göre bitiş sırası bileşkeyi değiştirmez.

[SingleTrader.Run](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) ve MultipleTrader.Run aynı bar için RunOneStep yolunu kullanır. Dış döngüden gelen ilk ve son bar bilgileri çocuklara iletilir. Doğrudan RunOneStep(i) çağrılarında ilk adım işlenen bar sayısına, son adım veri sonuna göre belirlenir.

**Eşzamanlılık kuralı** — Hiçbir çocuk ana hesap i barını bitirmeden i+1’e geçmez. Herhangi bir çocuk bitmeden o barın oyu hesaplanmaz. Aynı çocuğa aynı anda iki bar verilmez. İşletim sistemi her görevi tam aynı anda başlatmayı garanti etmez. Garanti aynı karar barı, sonuçların birlikte beklenmesi ve işlem sırasından bağımsız oy sayımıdır.

- Paralel açıkken sınırlı sayıda işçi aynı barın çocuklarını paylaşır. İşçi sayısı en fazla etkin çocuk sayısı ve yapılandırılan üst sınırın küçüğüdür. Her çocuk yalnız kendi sonuç yuvasına yazar. Ana hesap bekleme tamamlandıktan sonra tek iş parçacığında ilerler.
- Her bar için N yeni görev oluşturmak büyük veri setlerinde pahalı olabilir. Mevcut ilk sürüm her barda sınırlı Parallel.For kullanır. Uzun koşumlarda maliyeti ölçülmedi. Tek çocukta doğrudan çağrı yeterlidir. Seri mod aynı kuralları profil sırasıyla çalıştırır. Sonuç eşitliği ve süre gerçek veriyle ölçülür.
- Barlar ve hesaplanmış gösterge dizileri salt okunur paylaşılır. Değiştirilebilir strateji alanları, sinyal izinleri, işlem geçmişi ve pozisyonlar paylaşılmaz. Paylaşılan diziyi yazan veya değişken statik durum tutan CSX paralel kullanım için uygun değildir. Böyle bir strateji için ParallelEnabled kapatılmalıdır. Otomatik denetim yapılmaz.
- Hata alan işçi bekleyenleri mutlaka serbest bırakır. Bir çocuğun hatasında eksik oyla ana emir üretilmez. Tüm işçiler durdurulup beklenir. Koşum Failed, kullanıcı iptalinde Cancelled olur. Kısmen ilerlemiş çocuklar kaldıkları yerden devam etmez. Yeniden başlatmada Reset ve Init uygulanır. İlk hata, çocuk Id ve bar numarasıyla korunur. Kapanış hataları ayrıca listelenir.
- İlk ve son bar bilgisi sayısal indeksin sıfır olmasına göre değil, seçilen koşum aralığına göre aktarılır. Başlangıç ve bitiş indeksleri bütün hesaplar için aynıdır.

## 6. Bileşke sinyal

### 6.1. EvaluateConsensusSignal hangi bilgileri alır?

**Kararlaştırılan kapsam** — Bütün çocuklar i barını tamamladığında MultipleTrader bir kez `EvaluateConsensusSignal` çağırır. Her çağrıda iki grup birlikte hazırdır. Aynı Id ve profil sırası her iki grupta da aynı çocuğu gösterir. Ayar, hangi verinin toplanacağını değil, kararın nasıl verileceğini belirler.

1. **Anlık ham sinyaller** — Her çocuğun `RawStrategySignal` değeri Buy, Sell, Flat veya None olur. Sinyal önceki bardan taşınmaz. TP, SL ve zaman filtresinin ürettiği kapanış ham Flat sayılmaz.
2. **Gerçekleşmiş pozisyonlar** — Her çocuğun bar sonundaki `Position.Type` değeri Long, Short veya Flat olur. Çocuğun filtreleri, gerçekleşen emirleri ve otomatik çıkışları bu duruma yansır.

Her çocuk için açık pozisyonun anlık brüt ve net kâr/zararı, kapanmış işlemlerin sonucu ve birikimli brüt/net getiri eğrileri de aynı çağrıda okunabilir. [TraderLists](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.cs) üzerinden GrossUnrealizedProfitAmountList, NetUnrealizedProfitAmountList, GrossRealizedProfitAmountList, NetRealizedProfitAmountList, GrossReturnAmountList ve NetReturnAmountList kullanılır. Yüzde eğrileri GrossReturnAmountPercentList ve NetReturnAmountPercentList üzerinden okunur. Erişim FirstBarIndex ile i arasına sınırlandırılır. Her adımda bütün eğriler kopyalanmaz. Bar bazında MaxDD, Profit Factor ve ayrı bir çocuk işlem olayları listesi bu karar için istenmiyor.

**Mevcut kod** — SingleTrader.RawStrategySignal e9189d1 ile eklendi. Ortak ResolveSignals veya açık CaptureRawStrategySignal çağrısıyla bildirilir. Bu alan yalnızca güncel bar için tutulur. Log veya rapor sütunu eklenmedi. Otomatik testler geçti, kullanıcı henüz elle doğrulamadı. Bileşke scriptleri [ConsensusContext.Children](../../codes/src/AlgoTrade.Core/Trading/Traders/Consensus.cs) üzerinden aynı anda her iki grubu görür. ChildResult geçerli adımın salt okunur görünümüdür. Geçmişteki bir değeri saklamak için referans yerine sayısal değeri kopyalamak gerekir.

Aşağıdaki örnekte bir çocuk AL öneriyor, ancak bütçesi yetmediği için pozisyon açamıyor.

| Alan | Örnek | Neden saklanır? |
|---|---|---|
| RawStrategySignal | Buy | Filtre ve otomatik çıkışlardan önceki karar nedir? |
| StrategySignal | Buy | CSX ne döndürdü? |
| LastSignal | Buy | Karar aşamasındaki komut neydi? |
| AppliedCommand | Skip | Gerçekleşme anında hangi komut işlendi? |
| EntryBlock | InsufficientBudget | Giriş neden yapılmadı? |
| Position.Type | Flat | Bar sonunda hangi yönde pozisyon taşınıyor? |

**Önerilen ilk kural** — Örnekteki `Source = Position` yalnızca çoğunluk hesabını seçer. Ham sinyaller ve getiri eğrileri de metoda ulaşır. İleride iki grubu birlikte kullanan bir kural aynı girdilerle çalışabilir. Ham sinyal sayılırsa None ile açık kapatma isteği olan Flat ayrı değerlendirilmelidir. Hiç yeni sinyal olmadığında pozisyonu korumak için yeni emir üretilmemesi önerilir.

Pozisyon oylamasında Long = +1, Short = −1, Flat = 0. `None` sinyali açık bir Long pozisyonu sıfırlamaz. Reddedilmiş alış emri oy yaratmaz. Bir çocuğun kâr alması kendi oyunu Flat yapar. Tek başına ana hesaba kâr al emri göndermez. Strateji ısınırken henüz işlem yapmamış etkin çocuk Flat sayılır. Hata veren ya da o barı bitirmeyen çocuk Flat sayılamaz.

### 6.2. Oy kuralları

Majority ve Net uygulandı. All ve Any ileride eklenebilecek seçeneklerdir.

A, S ve F bar sonundaki Long, Short ve Flat çocuk sayılarıdır. N = A + S + F. Her etkin çocuk bir oy verir. İlk sürüm için ağırlıklandırma gerekmiyor. [refProje kuralları](refProje/Senaryolar.md#birden-fazla-kararın-birleşmesi) ile aynı adlar kullanılır.

| CSX kuralı | AL | SAT | FLAT |
|---|---|---|---|
| Majority (önerilen) | 2 × A > N | 2 × S > N | Diğer bütün dağılımlar |
| Net | A − S ≥ K | S − A ≥ K | Fark eşiğe ulaşmadı |
| All | A = N | S = N | Oybirliği yok |
| Any | A > 0 ve S = 0 | S > 0 ve A = 0 | İki zıt yön birlikte veya hepsi Flat |

K, yalnız Net için kullanılan `MinNetCount` değeridir ve 1 ile N arasında olmalıdır. Dört çocukta iki AL, bir SAT, bir FLAT salt çoğunluk sağlamaz. Net eşik 1 ise aynı dağılım AL üretir.

| Çocuk yönleri | Majority | Net K=1 | Net K=2 | All | Any |
|---|---|---|---|---|---|
| A A A | AL | AL | AL | AL | AL |
| A A S | AL | AL | FLAT | FLAT | FLAT |
| A F F | FLAT | AL | FLAT | FLAT | AL |
| A S F | FLAT | FLAT | FLAT | FLAT | FLAT |
| S S F | SAT | SAT | SAT | FLAT | SAT |
| F F F | FLAT | FLAT | FLAT | FLAT | FLAT |

### 6.3. Bileşke bir hedef yöndür

| Ana hesabın işlem anındaki pozisyonu | AL hedefi | SAT hedefi | FLAT hedefi |
|---|---|---|---|
| Flat | Long aç | Short aç | Bekle |
| Long | Koru | Long kapat, izin varsa Short aç | Long kapat |
| Short | Short kapat, izin varsa Long aç | Koru | Short kapat |

Aynı yön korunurken yeni emir ve komisyon oluşmaz. Ters giriş engellenirse açık pozisyonun kapanışı korunur. Bileşke **Flat** açık pozisyonu kapatır. Uygulamada **None** yeni emir gerekmiyor demektir. Bu iki değerin log ve grafikte ayrılması gerekir.

## 7. Hangi barda hangi emir gerçekleşir?

**Karar** — MultipleTrader içinde çocukların varsayılan işlem zamanı CurrentBarClose, ana hesabınki NextBarOpen olacak. Her hesap kendi TradeParamsConfig.Args.ExecutionMode değeriyle bu seçimi bağımsız değiştirebilir. Grup ayarları çözülürken hesap için açık değer verilmemişse ilgili rolün varsayılanı kullanılır. Tek başına çalıştırılan SingleTrader profilleri değişmez.

Gerçekleşmiş pozisyonlar oylanırken çocuklar kapanışta oluşan yönleriyle oy verir. Ana hesap bu kararı en erken sonraki barın açılışında uygular. Örneğin 100. bar kapanışındaki AL çoğunluğu, giriş izni varsa 101. bar açılışında işleme dönüşür. Ham sinyal kullanan bir bileşke kuralı çocuk emrinin gerçekleşmesini beklemek zorunda değildir. Çocuğun performansını tekli koşumla karşılaştırırken iki tarafta aynı ExecutionMode kullanılmalıdır.

| Olay | Çocuk CurrentBarClose, ana NextBarOpen | Çocuk ve ana NextBarOpen |
|---|---|---|
| 10. bar kapanışı | Çocuk Long oldu. Çoğunluk AL ise ana emir bekliyor. | Çocuğun AL emri bekliyor. Çocuk hâlâ Flat. |
| 11. bar açılışı | Ana hesap izin varsa Long açıyor. | Çocuk izin varsa Long açıyor. |
| 11. bar kapanışı | Yeni oylar değerlendirilir. | Çocuk hâlâ Long ve çoğunluk AL ise ana emir bekliyor. |
| 12. bar açılışı | Önceki kapanıştan gelen yeni emir varsa uygulanır. | Ana hesap izin varsa Long açıyor. |

Bu tablo ilk kez AL çoğunluğu oluştuğunu, engel ve stop olmadığını varsayar. İki model de seçilebilir. Her çocuğun gerçekleşme modu ayrı kaydedilir. Çocuğun sonradan öğrendiğimiz kapanış yönü aynı barın açılış fiyatında kullanılamaz. Son bar kapanışında oluşan NextBarOpen emri, sonraki bar yoksa gerçekleşmez. Sırf seri bittiği için pozisyon zorla kapatılmaz.

### 7.1. Ana hesabın merkezi işlem yönetimi

**Karar** — MultipleTrader’ın ana hesabında mevcut SingleTrader motoru kullanılacak. Ana hesap için hem ExitManagementMode hem FilterManagementMode Central olacak. Bu karar çocukların kendi profillerini değiştirmez. Ana hesaba ait kâr al, zarar kes, iz süren stop, kademeli çıkış, gün, saat ve seans kuralları Main.TradeParamsConfig üzerinden çözülür. Emir fiyatı, miktarı, komisyonu ve pozisyon geçişleri aynı motor tarafından hesaplanır.

Bileşke CSX yalnızca hedef yönü ve gerekçeyi bildirir. Bir çocuğun stop olması kendi pozisyonunu ve dolayısıyla oyunu etkileyebilir. Ana hesapta ayrıca stop emri oluşturmaz. Ana hesabın stop olması da çocukları kapatmaz.

**Kabul örneği** — Açık Long için aynı koşullarda üç ayrı durum sınanır. None geldiğinde ve başka çıkış yokken pozisyon korunur. Flat geldiğinde pozisyon seçili gerçekleşme zamanında kapatılır. Buy devam ederken ana stop tetiklenirse stop öncelik alır ve aynı barda yeniden giriş yapılmaz. Her durumda ücret yalnız gerçekleşen işlem bacakları için hesaplanır.

Ana hesap [SingleTrader.RunOneStep](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) içinde bileşke hedefini alır. Hedef güncel pozisyonla bekleyen açılış emri işlendikten sonra karşılaştırılır. Çocuk stratejileri ana hesap için tekrar çağrılmaz.

1. Bar ve seans bilgilerini hazırla. Önceki kapanışın bekleyen emrini mevcut açılışta, geçerli giriş izinleri ve maliyetlerle değerlendir. Bu aşama i barının yeni oylarını okuyamaz.
2. Mevcut pozisyonda ana hesaba ait stop, kâr al, iz süren stop ve etkinse kademeli çıkışı değerlendir. HighLow tetiklenmesinde mevcut seviye ve açılış boşluğu kuralları kullanılır. Aynı bar içinde iki seviyeye de temas edilmiş ve açılışta öncelik belirlenememişse merkezi koruyucu çıkış öndedir.
3. Koruyucu çıkış veya seans kapanışı varsa yeni yön açma. Seans bitiminde pozisyon taşımama kuralı etkinse sonraki açılışa emir bırakma. O barın bileşkesi teşhis için yine kaydedilir.
4. Diğer durumlarda güncel ana pozisyonu hedef yönle karşılaştır. Gerekli emir için gün, saat, yön izinleri, bütçe ve miktar kurallarını uygula. NextBarOpen girişinin geçerli olup olmadığı gerçekleşme anında yeniden kontrol edilir. Saat aralığı dışında yeni girişin engellenmesi ile seans sonunda zorunlu kapanış ayrı kurallardır.
5. Emir gerçekleşirse sadece ana hesabın fiyatını, kaymasını, komisyonunu, pozisyonunu ve geçmişini güncelle. Bar listelerini bir kez tamamla.

**Uygulanan ayrım** — Central yönetiminde bileşkeden gelen Flat kapatma hedefi korunur. Normal tekli stratejinin Flat ve otomatik çıkış kuralları değişmedi.

### 7.2. Stop sonrası tekrar giriş

Kural MultipleTrader içindedir. Ana hesabın işlem geçmişine eklenen gerçekleşmiş kapanışın yönü ve nedeni kullanılır. Bekleyen çıkış emri, filtre reddi veya sıradan FLAT kapanışı kilit kurmaz. LastDecision ham bileşkeyi saklar. Kilitliyken aynı yön için ana hesaba None iletilir. Çocuklar ve SingleTrader emir yönetimi bağımsız çalışmaya devam eder.

| ReEntry modu | LONG kapandıktan sonra |
|---|---|
| Immediate | Ek bekleme yoktur. Mevcut emir zamanı, aynı bar koruması ve filtreler geçerlidir. |
| WaitConsensusChange | AL engellenir. FLAT veya SAT kilidi kaldırır. |
| WaitOppositeSignal | FLAT kilidi kaldırmaz. SAT gelene kadar AL engellenir. |

SHORT için yönler tersine çevrilir. None değişim sayılmaz. Çıkışın gerçekleştiği bardaki bileşke değişimi de dikkate alınır. Aynı barda ikinci emir üretilmez. Sonraki barlarda ters hedef doğrudan merkezi emir yönetimine iletilir. Reset ve Init kilidi temizler. Yeni gün tek başına bir TP/SL kilidini kaldırmaz.

AfterStopLoss ve AfterTakeProfit varsayılanı WaitConsensusChange, AfterSessionEnd varsayılanı Immediate değeridir. AppSettings.MultipleTraderConfig.Args.ReEntry altında alan bazında değiştirilebilir.

02 scripti ile 567.983 barlık Default koşumunda 1825. bardaki kâr al sonrasında 1828 ve 1846. barlarda yeniden LONG açılmadı. Sonraki işlem 1884. barda SHORT oldu. Eski Immediate koşumuna göre MainTrader işlem sayısı 14.441’den 14.176’ya indi. Üç çocuğun işlem geçmişi CSV dosyaları birebir eşleşti.

### 7.3. Örnek karar izi

Aşağıdaki satırlar açıklama amaçlıdır. Gerçek test veya getiri sonucu değildir. Ana hesap NextBarOpen, otomatik stop HighLow ve yeniden giriş WaitConsensusChange kabul edildi.

| Bar | Çocuklar | Bileşke | Ana hesapta gerçekleşen | Bar sonu | Sonraki emir / gerekçe |
|---|---|---|---|---|---|
| 100 | A A S | AL | Yok | Flat | AL bekliyor |
| 101 | A A S | AL | Açılışta Long | Long | Aynı yön korunuyor |
| 102 | A A F | AL | Bar içinde zarar kes | Flat | AL kilitli |
| 103 | A A F | AL | Yok | Flat | Yeniden giriş engeli |
| 104 | A S F | FLAT | Yok | Flat | Kilit kaldırıldı |
| 105 | S S F | SAT | Yok | Flat | SAT bekliyor |
| 106 | S S F | SAT | Açılışta Short | Short | Aynı yön korunuyor |
| 107 | A S F | FLAT | Yok | Short | Kapatma bekliyor |
| 108 | F F F | FLAT | Açılışta Short kapandı | Flat | Bekle |

## 8. Kayıtlar, diske yazım ve grafik

### Aşama 1 — Bellekte sonuç ve kısa çalışma logu

Mevcut LogManager hedefleri korunur. Konsolda başlangıçta grup, sembol, periyot, etkin çocuklar, strateji sürümleri, emir zamanı ve oy kuralı görünür. İlerleme grup başına bir kez yazılır. Her bar için N konsol satırı basılmaz. Bitişte önce ana hesap, sonra çocuklar için aynı sırada işlem sayısı, net getiri, toplam komisyon ve MaxDD gösterilir.

Çocukların mevcut listeleri saklanır. MultipleTrader.Decisions her işlenen bar için oy sayılarını, bileşkeyi, yeniden giriş kontrolünden sonraki hedefi, bar sonu kilidini ve ana hesabın gerçekleşmiş çıkışını taşır. Reset ve Init geçmişi temizler. Aynı bardaki tüm işlem bacaklarını sırayla incelemek için ilgili hesabın işlem geçmişi kullanılır.

### Ortak bar raporu ve grafik menüsü

[MultipleTraderReport](../../codes/src/AlgoTrade.Core/Trading/Reports/MultipleTraderReport.cs) tamamlanan gruptan her işlenmiş bar için bir satır üretir. [ReportConfig.json](../../codes/inputs/configs/appConfig/ReportConfig.json) içinde uygulamanın seçtiği profilin Enabled değeri ve MultipleTrader.ListsCsv ile MultipleTrader.ListsTxt alanları diske yazımı belirler. Her biçimin Enabled ve FileName ayarları bağımsızdır. CSV alanları noktalı virgülle ayrılır. TXT, SingleTraderLists.txt gibi başlık, üretim zamanı, bar sayısı, tarih aralığı ve yatay çizgiler içerir. Alanlar sağa hizalanır ve aralarına ` | ` konur. Sütun genişlikleri en uzun değeri kapsar. TXT yönleri A/S/F, sinyalleri 1.0/−1.0/0.0 olarak gösterir. Report Viewer eski sekmeli TXT dosyalarını da okuyabilir. Sayısal değerlerde ondalık nokta kullanılır.

| Alanlar | İçerik |
|---|---|
| BarNo, Date, Time, OHLC, Volume, Size, Change, Change% | Sıfır tabanlı veri indeksi, bar zamanı ve fiyat bilgisi |
| MainTrader ve etkin çocuk Id değerleri için Yon, Seviye, Sinyal, Pozisyon | Yön değişimi ve işlem fiyatı, SignalsList ve PositionsList. Sinyal ile gerçekleşmiş pozisyon NextBarOpen nedeniyle farklı olabilir. |
| VoteSource, BuyVotes, SellVotes, FlatVotes | Consensus.Args.Source üzerinden pozisyon veya ham sinyal sayımı. Ham None çekimserdir. Özel CSX farklı bir karar kuralı kullansa da bunlar seçilen kaynağın sayılarıdır. |
| Consensus, Target, AppliedCommand | Ham bileşke, yeniden giriş kontrolünden sonra ana hesaba iletilen hedef ve o barda uygulanan komut |
| Exit, EntryBlock | TP, SL, ters sinyal veya kapanış nedeni ve ana hesap giriş filtresi |
| ReEntryLock, ReEntryBlocked | Bar sonunda kilitli yön ve o barda kilit nedeniyle engellenen hedef göstergesi |

[MultipleTraderChartTemplate](../../codes/src/AlgoTrade.LightweightCharts/ChartTemplates.cs) SingleTraderChartTemplate sınıfından türetilir. Mevcut tekli HTML, CSS ve JS dosyaları değişmeden kullanılır. Grup grafiğinde **FitToScreen (Ultra)** düğmesinin hemen solunda **MultipleTrader ▾** bulunur. Menü **Bar Kararları** ve **Sinyaller ve OHLC** seçeneklerini açar. Tablo diskteki dosyaya bağlı değildir. Aynı satır üreticisini kullanan /multipleTrader/bars isteği en çok 101 satır döndürür. Son tıklanan bar, seçim yoksa görünür aralığın ortası açılır. Bar numarasıyla arama yapılır. Satırdaki bar numarası grafiği o bara götürür. Tüm sütunlar seçeneği işlem ayrıntılarını gösterir.

### Uygulanan hesap raporları

[3], [6] ve 02 scripti aynı rapor yolunu kullanır. Her koşum için yeni bir klasör oluşturulur. Aşağıdaki örnek Default profiline aittir.

```text
outputs/logs/multipleTrader/Current/
  Run.json
  MultipleTraderLists.csv
  MultipleTraderLists.txt
  Main/
  Children/ema-fast/
  Children/ema-slow/
  Children/supertrend/
```

Her hesabın ReportConfig.Id ve Args değerleri kendi etkin SingleTrader dosyalarını belirler. Enabled kapalıysa o hesabın klasörü oluşturulmaz. Bar listeleri büyük olabileceğinden tüm biçimler açıkken yazma süresi ve disk kullanımı artabilir. app.log ile debug.log ortak uygulama kayıtlarıdır. Açılış temizliği outputs/logs/multipleTrader klasörünü korur.

[RunOutput](../../codes/src/AlgoTrade.Core/Trading/RunOutput.cs) tüm hesapları ve ortak tabloyu aynı geçici dizinde hazırlar. Yazım tamamlanınca önceki Current klasörü kopyalanmadan Archive/<koşum> altına taşınır. Yeni sonuçlar Current olur. Run.json içindeki RunId STB dizin adıyla eşleşir. Örneğin 20261228-210402-228-0-c85cd8b586ce4d68b783a1a24e6532c6 adı tarih, saat, milisaniye, profil ve benzersiz koşum kimliğini içerir.

Program, veri bağlantısı bırakılmadan önce PrepareLogExport ile yazıcıları hazırlar. Terminate sonrasında grafik açıldığında raporlar arka planda sırayla yazılır. Grafik kapalıysa veya açılamazsa da yazım çalışır. Sonraki koşuma geçmeden yazım beklenir. Çocuk Id değeri tek bir klasör adı olmalıdır.

### Report Viewer içinde Bar Kararları

View Report ile Main veya Children altındaki bir grup STB dosyası açıldığında sol başlık MULTIPLETRADER olur. İşlem Geçmişi altındaki Bar Kararları menüsü seçilen hesabın ait olduğu koşumun ortak CSV dosyasını, CSV yoksa TXT dosyasını okur. Satırlar bar numarasına göre aranır ve 100 satırlık sayfalarda gösterilir. Dosya henüz yazılmadıysa veya temizlendiyse durum bildirilir. Önce RunId değeri seçilen STB ile eşleşen Current, ardından Archive/<koşum> ve eski doğrudan <koşum> yolu aranır. Tekli arşive geçildiğinde grup menüsü gizlenir.

### Grup arşivi ve yeniden açma

[MultipleTraderArchive.cs](../../codes/src/AlgoTrade.Core/Trading/Reports/MultipleTraderArchive.cs) grup kaydını yönetir. [3], [6] ve 02 scripti aynı yazma yolunu kullanır. Grafik kapalıyken de kayıt yapılır. Main rapor profilinde Enabled ve SingleTrader.SaveBinary.Enabled açık olmalıdır. Varsayılan dizin yapısı aşağıdadır.

    inputs/binaries/multipleTrader/<koşum>/
      MultipleTrader.mtb
      Main/SingleTrader.stb
      Children/ema-fast/SingleTrader.stb
      Children/ema-slow/SingleTrader.stb
      Children/supertrend/SingleTrader.stb

Grup dizini Main profilinin STB giriş dizini altında açılır. Hesaplar kendi SaveBinary ve FileName ayarlarını kullanır. Her koşumun zaten ayrı dizini bulunduğundan aynı STB için ikinci bir tarihli dosya oluşturulmaz. Canlı grafikteki View Report ile arka plan yazımı aynı hesap kaydını paylaşır. Hesapların STB yazımı tamamlanınca geçici MTB dosyası son adını alır. Ana hesap kaydı kapalıysa grup arşivi oluşturulmaz.

MTB içindeki group.json hesap sırası, kimlikler, adlar, STB adları, oy kaynağı ve bar aralığını içerir. bars.bin ana kararları ve çocukların sinyal, pozisyon, işlem yönü ve fiyat bilgilerini sıkıştırılmış olarak tutar. Ana STB fiyatları ve ana hesap serilerini sağlar. Grafik açılırken her çocuk için tam fiyat geçmişi yeniden yüklenmez. Bir çocuk STB dosyası yoksa sinyalleri ve OHLC işaretleri görünür, o hesap için View Report kullanılamaz. Eski tekil STB dosyaları [9e] ile açılabilir.

#### Konsol menüsü

| İşlem | SingleTrader | MultipleTrader |
|---|---|---|
| Son koşum grafiği | [9d] | [9k] |
| Arşivden grafik seçimi | [9e] | [9j] |
| Seçilen arşivden rapor üretimi | [9f] | [9l] |

[9g] Report Viewer iki hesap türü için ortaktır. [9h] Optimization Viewer ve [9i] Plot ZigZag Archive bağımsızdır.

[9k] en yeni MTB dosyasını seçim sormadan açar. [9l] grafik kapalıyken de kullanılabilir. [9j] ve [9l] için Enter son koşumu, sıra numarası ilgili koşumu seçer. 0 geri döner. [9l] güncel ReportConfig profili ile ortak karar tablosunu, ana hesap ve STB dosyası bulunan çocukların raporlarını outputs/logs/replay/multipleTrader/<koşum>/<yazım zamanı> altına üretir. Kapalı rapor biçimleri atlanır. STB dosyası eksik bir çocuk varsa konsolda belirtilir. Current ve Archive değişmez. Tekli rapor üretimindeki gibi replay klasörü uygulama açılışında temizlenir.

#### Elle kontrol

1. AppConfig.json içinde RunMode Interactive, ChartConfig.Enabled 1 iken [6] ile çalıştır. Yazımın tamamlanmasını bekle. Bir bar numarasını ve Bar Kararları değerlerini kaydet.
2. Grafikten menüye dön. Uygulamayı yeniden açarak da deneyebilirsin. Veri okumadan [9j] Plot MultipleTrader Archive seç. Enter en yeni kaydı, sıra numarası eski kaydı açar. 0 geri döner.
3. MultipleTrader → Bar Kararları tablosunda aynı barı kontrol et. Signals penceresindeki OHLC sütunundan bir çocuk seç. Mum renkleri ve işlem işaretleri seçilen hesabı izlemelidir.
4. View Report ile çocuğun stratejisini ve işlem geçmişini kontrol et. MainTrader seçimine dönerek ana raporu aç. Grup grafiği yeniden hesaplama yapmaz. Grafik içi Bar Kararları için CSV veya TXT gerekmez. Report Viewer tablosu ise aynı koşuma ait CSV veya TXT dosyasını kullanır.

### Grafik — uygulanan kapsam

Grafikler etkinse [3], [6] ve 02 scripti başarılı koşumun ardından etkin sembol ve periyodu açar. ChartManager, MainTrader.Lists ile her çocuğun kimliği, adı, SignalsList ve PositionsList kopyalarını tutar. ChartFrame çocuk sütunlarını mevcut analiz sütunlarının sonuna ekler. Yeni bir SingleTrader analizi seçildiğinde çocuk serileri temizlenir.

- OHLC sütununda varsayılan seçim MainTrader’dır. Bir çocuk seçildiğinde mum renkleri ve giriş seviyeleri o hesabın PositionsList verisini izler. Görünen bar aralığı korunur. Seçim yeni koşum başlatmaz. Kâr/zarar ve getiri panelleri ana hesaba bağlı kalır.
- Ortak **Signals** paneli MainTrader ve çocukların SignalsList değerlerini gösterir (+1 AL, 0 FLAT, −1 SAT). Ham oylar gösterilmez. Emir sonraki bar açılışında gerçekleşiyorsa sinyal ile pozisyon farklı barlarda değişebilir.
- **Signals ▾** başlığı ortada seçim penceresi açar. Her çizgi ayrı seçilebilir. **Tümü** ve **Yalnız MainTrader** seçimleri hemen uygulanır. Tüm sinyal çizgileri düz ve renkli gösterilir. Çizgi görünürlüğü OHLC seçimini değiştirmez. Grafik düzeni SingleTrader'dan ayrı saklanır.
- **Report Viewer** sağ araç çubuğundan OHLC için seçilmiş hesabı açar. Başlangıç seçimi MainTrader’dır. Sinyal görünürlüğü ve rapor seçimi bağımsızdır. Seçilen hesabın SaveBinary ayarı kapalıysa düğme gizlenir.
- Grup grafiğinde yeniden koşum ve Reports menüsünden dosya üretimi kapalıdır.

### Grafik — sonraki aşamalar

1. İlk açılışta ana hesabın mumları, işlemleri ve net/brüt eğrileri görünür. Üst seçimden Ana Hesap veya çocuk adı seçilir. Seçim bar aralığını ve imleci korur.
2. Bileşke panelinde A/S/F adetleri, net oy ve hedef yön gösterilir. Çocuk yönleri satır satır açılıp kapatılabilir. AL hedefi ile gerçekleşen alış farklı işaretlerle çizilir.
3. Ortak imleçte aynı barın çocuk yönleri, bileşkesi, ana pozisyonu, bekleyen emir, stop ve filtre gerekçesi birlikte okunur. Karar barı ile gerçekleşme barı ayrı gösterilir.

## 9. Doğrulama — 28.12.2026

Ayrı derleme çıktısında 98 test geçti. Ortak CSV ve TXT dosyalarının 567.983 barı karşılaştırıldı. Her satırda pozisyon oyları ve yeniden giriş engeli doğrulandı. Yeniden giriş modları, hesap bazlı Report Viewer isteği ve STB içindeki hesap kimlikleri doğrulandı. MultipleTrader testlerinde iki örnek profil 02 scripti ile 512 gerçek bar üzerinde çalıştırıldı. Default grubunda seri ve paralel işlemlerin bar bazında pozisyonları, uygulanan komutları, net getirileri ve komisyonları eşleşti. Kapatılan girişlere rağmen ham oyların okunması, gelecekteki eğri değerine erişimin reddedilmesi, hata sonrası tekrar koşum, geçersiz grup ve çocuk seçimi, [6] ve [3] menülerinde tekli raporların korunması kontrol edildi. Merkezi stop önceliği ayrıca birim testiyle doğrulandı. Ayrı koşumların ve hesapların dosyaları, hesap bazında rapor kapatma ve özel dosya adı test edildi.

### Default profiliyle performans ölçümü

28.12.2026 tarihinde aynı Release derlemesinde VIP-X030-T, 05, 567.983 bar, tek periyot ve grafik kapalı olarak altı ayrı süreç çalıştırıldı. Konsoldaki RunMs, Run çağrısını son bardaki liste hesaplarıyla birlikte ölçer. Veri okuma, strateji derleme, Init, Terminate ve rapor yazımı ölçüm dışındadır.

| Çalışma biçimi | Ölçümler (ms) | Ortanca (ms) |
|---|---|---|
| Seri | 4628, 6345, 6202 | 6202 |
| Paralel, 3 işçi | 7089, 7904, 8828 | 7904 |

Bu profilde paralel sürenin ortancası %27,4 daha uzundu. Her barda üç çocuk için Parallel.For kurulması ve çocukların beklenmesi olası bir maliyet kaynağıdır. Payı ayrıca ölçülmedi. Altı koşumda dört hesabın işlem sayısı, net tutarı ve komisyonu konsoldaki hassasiyette eşleşti. Tam seride ayrıca hesap başına StatisticsCsv, TradeHistoryCsv ve MetricsCsv yazılarak işlem sayıları kontrol edildi. Bellek ve tam rapor setinin yazım süresi ölçülmedi.

### Default profilinde karar örneği

Hızlı EMA 10/30 ve Yavaş EMA 20/50 yukarı kesişimde AL, aşağı kesişimde SAT üretir. SuperTrend (10, 3) yön değişimini izler. OnlyBuySell profiliyle çocuklar kapanışta işlem yapar. Ana hesap her bar sonunda gerçekleşmiş pozisyonları sayar. İki Long AL, iki Short SAT için yeterlidir. Çoğunluk yoksa hedef FLAT olur. Aynı yön korunurken yeniden emir verilmez.

İlk işlemde SuperTrend 34. barda, hızlı EMA 37. barda Short oldu. Yavaş EMA henüz Flat iken ana hesap 38. barın açılışında Short pozisyona geçti. Ana hesabın merkezi zaman ve koruyucu çıkış kuralları çocuklardan bağımsızdır.

### Uygulama sırası ve kabul ölçütleri

| Sıra | Yapılacak iş | Bittiğini nasıl anlarız? |
|---|---|---|
| 1 | Profil çözümleme ve çocuk oluşturma | Aynı CSX iki ayrı parametre setiyle bağımsız çalışır. Devre dışı çocuk sayılmaz. Grup 0 → 1 → 0 geçişinde sırasıyla 3, 5 ve 3 çocuk çalışır. Eksik profil ve tekrarlanan Id ilk bardan önce reddedilir. |
| 2 | Yaşam döngüsü ve seri adım | B bar sonunda N × B çocuk ve B ana hesap çağrısı görülür. Menüden art arda iki koşumda sayı büyümez. Reset olmadan Init de temiz başlar. |
| 3 | Oy ve ana emir yolu | Aynı barda ham Buy ile gerçekleşmiş Flat, ham None ile taşınan Long ve yalnızca güncel bara kadar eğri erişimi kontrol edilir. Aynı çocuklarla Majority ve Net scriptleri ayrı ayrı çalıştırılır. Tablodaki oy örnekleri, aynı yön, ters yön, Flat, reddedilen giriş, açılış gecikmesi, stop, tekrar giriş ve seans kapanışı doğrulanır. |
| 4 | Eşzamanlı çocuklar | Aynı gerçek veri ve profilde seri ile paralel koşumun her bar oyu, emirleri, fiyatları, komisyonları ve sonuçları eşleşir. Çocuk hatası veya iptali kilitlenme bırakmaz. |
| 5 | Menü ve 02 CSX | Aynı veri ve profil için [3], [6], [8] ve otomatik koşum sonuçları eşleşir. Tekli koşumlar ve mevcut testler korunur. |
| 6 | Ayrı raporlar | N + 1 hesap raporu ve tek karar izi oluşur. Tek başına çalışan her çocuğun işlem geçmişi aynı ayarlı grup çocuğuyla eşleşir. |
| 7 | Grafik | Ana ve çocuk sonuçları aynı bar ekseninde incelenebilir. Arşiv tekrar açıldığında aktif hesap ve bar eşleşmesi doğrulanır. |

Gerçek veri kontrolleri ayrı kopyadaki AppConfig ile yapılır. Örnek karar tabloları performans kanıtı değildir. Performans karşılaştırmasında aynı aralık için çocuk sayısı, işçi sayısı, süre, bellek ve çıktı maliyeti ayrı raporlanır.

## 10. Uygulamadan önce gözden geçirilecek tercihler

| Karar | Önerilen başlangıç | Etkisi |
|---|---|---|
| İlk oylama kuralı | Gerçekleşmiş pozisyonların sayılması | Ham sinyaller ve getiri eğrileri de her çağrıda hazırdır. |
| Karar kuralı | Majority, eşitlikte Flat | Sinyalsiz ve Flat çocuklar da N içindedir. |
| Çocuk / ana işlem zamanı | Kararlaştırılan varsayılanlar CurrentBarClose / NextBarOpen | Çocukları da NextBarOpen yapmak ek bir bar gecikme yaratabilir. |
| Koruyucu çıkıştan sonra | Karar ertelendi | Somut işlem örnekleriyle değerlendirilecek. |
| Çalışma | Aynı bar için sınırlı paralellik, seri karşılaştırma seçeneği | Hız kazancı ölçüme bağlıdır. |

Bu tercihler tekli koşumların varsayılanlarını değiştirmez. Grup arşivi [9j] ile açılır.
