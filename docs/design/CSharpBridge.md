# CSharpBridge — iki yönlü CSX ve WebChart bağlantısı

30.12.2026 · İlk sürüm ayrı kopyada doğrulandı. [Kabul planı](#kabul-planı)

[Yedi aşamalı koşum ve tanılama](ScriptTools.md) hem kayıtlı runWorkflow istekleriyle hem de [8] → [1] üzerinden çalışır. Grafik ve dosya üretimi pipeline için başlangıçta kapalıdır.

## Mimari kararı

| Çağrı | Yöntem | Gerekçe |
|---|---|---|
| C# → CSX → C# | Mevcut oturumda CSharpBridge.ExecuteAsync veya bağımsız BridgeHost.ExecuteAsync | Aynı işlemde CLR nesneleri kullanılabilir. Mevcut iş akışını tekrar derleyecek ikinci bir altyapı gerekmez. |
| Python, C++ veya Lua → CSX | Her iş için yeni dizin, request.json, argümansız AlgoTrade.Bridge.exe, result.json | Her dil kendi süreç başlatma yöntemini kullanır. Girdi ve sonuç dosyaları koşumdan sonra incelenebilir. Maliyeti her çağrıda süreç oluşturulmasıdır. |
| C# veya CSX → Python, Lua, C++ | Kayıtlı alt süreç, standart girdi ve çıktı üzerinden JSON | Veri komut satırında taşınmaz. Programın tanılama mesajları ayrı okunur. |
| WebChart → grafik CSX → aynı sekme | Yerel WebSocket, sekme başına bir çağrı bağlantısı | Betik önce açık grafiğin durumunu okuyabilir ve aynı bağlantıda görünümü değiştirebilir. |

OHLC ve milyonlarca barlık listeler uygulamanın mevcut dosyalarında kalır. İşlemler arası ortak bellek, genel bir HTTP servisi ve sürekli çalışan Python ortamı ilk sürümde yok. İleride küçük işlerin sık tekrarında önce yükleme, derleme ve aktarım sürelerini ayrı ölç. Gerekirse önce kalıcı çalışan süreç, ardından büyük diziler için ortak bellek değerlendir.

[refProje](refProje/Python.md) pythonnet ile Python sürecinde CoreCLR yükler. Bu projede [WorkflowScript](../../codes/src/AlgoTrade.Core/Scripting/WorkflowScript.cs) ve [ConsoleWorkflow](../../codes/AlgoTrade.Console/Program.Scripts.cs) kullanılır. Yeni [BridgeHost](../../codes/AlgoTrade.Bridge/BridgeHost.cs) Console projesine başvurur ve onun IWorkflowSession uygulamasını oluşturur. Normal konsolun Main metodu ve başlangıçtaki log temizliği çağrılmaz. [CSharpBridge](../../codes/src/AlgoTrade.Core/Scripting/CSharpBridge.cs) Core içinde kayıt kontrolünü ve çağrı yönlendirmesini yapar.

## İlk çağrı

Proje kökünde PowerShell ile aşağıdaki komutlar kullanılabilir. Her örnek için ayrı, boş ve güvenilir bir dizin kullan. request.lock aynı dizinin ikinci defa kullanılmasını önler.

~~~powershell
dotnet build codes/AlgoTrade.Bridge/AlgoTrade.Bridge.csproj -c Release
$bridge = (Resolve-Path 'codes/AlgoTrade.Bridge/bin/Release/net10.0/AlgoTrade.Bridge.exe').Path
$job = New-Item -ItemType Directory -Path ("bin/bridge-" + [Guid]::NewGuid().ToString("N"))
Push-Location $job.FullName
try {
    $request = '{"version":1,"requestId":"demo-01","operation":"runWorkflow","scriptId":"sample","args":{"values":[2,3,5]}}'
    Set-Content -LiteralPath request.json -Value $request -Encoding UTF8
    & $bridge
    Get-Content result.json -Raw -Encoding UTF8
}
finally { Pop-Location }
~~~

[BridgeSample.csx](../../codes/inputs/scripts/runs/Helpers/BridgeSample.csx) için beklenen yanıt aşağıdadır. Bu örnek strateji çalıştırmaz.

~~~json
{"version":1,"requestId":"demo-01","success":true,"result":{"count":3,"sum":10},"error":null}
~~~

SingleTrader için örnek istek aşağıdadır. Profillerde seçili gerçek veri okunacağı için önce veri yolu, tarih aralığı ve rapor boyutlarını kontrol et.

~~~json
{"version":1,"requestId":"single-01","operation":"runWorkflow","scriptId":"01","args":{"ReadData":true}}
~~~

- Alan adları büyük ve küçük harfe duyarlı. version 1, requestId 1–128 karakter, args bir JSON nesnesi olmalı. İstek dosyası en çok 1 MiB. scriptId anahtarı kayıtlı dosyaya çözülür. Doğrudan strateji seçimi StrategyConfig içinden yapılır. Yeni süreçte önceden okunmuş veri yoktur.
- Başarıda çıkış kodu 0, hatada 1. Normal çağrı hatalarında success false, error açıklaması ve aynı requestId döner. Kilit veya yazma hatasında dosya oluşmayabilir. result.tmp son adımda result.json adına alınır. Düz metin loglarını JSON olarak ayrıştırma.
- Kaynak AppConfig, Bridge uygulamasının derleme dizinindeki inputs/configs/appConfig altındadır. Kaynak profil dosyalarını değiştirdiğinde yeniden derle. Host yalnız configs ve scripts altındaki .json ve .csx dosyalarını yeni işin run/inputs dizinine kopyalar. Kopyada Automatic seçilir, ChartConfig.Enabled 0 ve ScriptConfig.RunOnAutomatic false olur. Betiği request.json seçer. Normal menünün çalışma ayarları korunur.
- Raporlar varsayılan olarak işin run/outputs dizinindedir. Özel mutlak çıktı yolları, dış veri ve betik içinde kullanılan başka dosya yolları otomatik taşınmaz. [ReplaySignalStrategy](ReplaySignalStrategy.md) kullanırken harici sinyal CSV’sine erişilebilen tam yol tanımla.
- Kayıtlı CSX dosyaları uygulama yetkileriyle çalışır. Kayıt listesi yalnız güvenilen betikleri içermelidir. C# kodu için güvenlik yalıtımı sağlanmaz. Kök dizin ve dosyaların güvenilir olması gerekir.

## Ayarlar

[AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içinde AppSettings.CSharpBridge başlangıç değerleri aşağıdadır. Workflows yolu inputs/scripts/runs, ChartScripts yolu inputs/scripts/bridge dizinine göredir. Kayıt bulunmadığında boş listeler kullanılır.

~~~json
{
  "TimeoutSeconds": 120,
  "WorkflowTimeoutSeconds": 900,
  "Workflows": {
    "sample": "Helpers/BridgeSample.csx",
    "01": "01_RunSingleTraderWithProgressAsync.csx",
    "pipeline": "14_BridgePipeline.csx",
    "diagnostic": "15_ScriptDiagnostic.csx"
  },
  "Programs": {},
  "ChartScripts": {}
}
~~~

1–86400 saniye seçilebilir. WorkflowTimeoutSeconds yalnızca runWorkflow çağrısında veri okuma, hesaplama ve rapor yazımının toplam süresini sınırlar. Alan yoksa TimeoutSeconds kullanılır. Grafik ve harici süreçlerin sınırı 120 saniye olarak kalır. CSX süre aşımı ve Ctrl+C iş birliğine dayalıdır. Uzun döngüler Token kontrolü yapmalı. Alt süreç sonlandırılırken süreç ağacı da kapatılmaya çalışılır. Eşzamanlı işler için farklı dizinler ve ayrı oturumlar kullan.

## C# kullanımı

Açık bir IWorkflowSession ile veya bir koşum CSX’i içinde örnek kullanım aşağıdadır. Aynı betiği kendinden tekrar çağırma.

~~~csharp
var input = new BridgeRequest(1, "cs-01", "runWorkflow", "sample",
    JsonSerializer.SerializeToElement(new { values = new[] { 2, 3, 5 } }));
var answer = await CSharpBridge.ExecuteAsync(Run, input, Log, Token);
return answer;
~~~

Bağımsız .NET uygulaması AlgoTrade.Bridge projesine başvurabilir. Yukarıdaki input ile aşağıdaki çağrı yeni bir hesaplama dizini açar. Uygulama çıktısında inputs/configs ve inputs/scripts bulunmalı.

~~~csharp
var home = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
var response = await AlgoTrade.Bridge.BridgeHost.ExecuteAsync(input, home, Console.WriteLine);
~~~

## Python, C++ ve Lua örnekleri

[01_runSingleTrader.bat](../../codes/inputs/bridge/01_runSingleTrader.bat) Python ile SingleTrader çalıştırır. Her çağrı için codes/outputs/bridge/python altında tarih ve benzersiz kimlikle ayrı dizin açar. result.json bu dizine, STB ve raporlar run/outputs altına yazılır. Bridge konsolunda bar listelerinin yazma ilerlemesi gösterilir. Ayarlar değiştiğinde Bridge Release derlemesini güncelle.

[02_runSingleTraderCpp.bat](../../codes/inputs/bridge/02_runSingleTraderCpp.bat) Release derlemesini günceller ve [single_trader.cpp](../../codes/inputs/bridge/single_trader.cpp) örneğini g++ ile derler. Her çağrı codes/outputs/bridge/cpp altında ayrı bir tarih ve saat dizinine yazılır. İstemci 01 betiğini çalıştırır ve result.json içeriğini konsolda gösterir. BridgeHost, runWorkflow isteğinde args.SummaryOnly true ise yalnızca çağrıya ait AppConfig kopyasında ReportConfig.Args.Enabled ve SaveBinary alanlarını kapatır. Kaynak profili değiştirmez. Bu seçenek betiğin kendi yazdığı özel dosyaları engellemez.

[03_runSingleTraderLua.bat](../../codes/inputs/bridge/03_runSingleTraderLua.bat) önce bin/tools/lua-5.4.7/lua.exe dosyasını, yoksa PATH üzerindeki lua.exe yorumlayıcısını kullanır. Lua 5.3 veya üstü gerekir. Yerel yorumlayıcı Git'e dahil edilmez. Başlatıcı Bridge Release derlemesini günceller. [single_trader.lua](../../codes/inputs/bridge/single_trader.lua) 01 betiğini ReadData ve SummaryOnly açık olarak çağırır. Grafik, rapor ve STB üretimi kapalıdır. İstek ve sonuç codes/outputs/bridge/lua altında her koşumun kendi dizininde saklanır.

[Örnekler](../../codes/inputs/bridge) ayrı dosyalardır. İstemciler için güvenilir Bridge derleme klasörünü geçerli oturumun PATH değişkenine ekle ve her örneği farklı boş çalışma dizininden çağır. İstemci ve işçi programlarının yollarını kendi bilgisayarına göre değiştir.

| Dil | Betik çağırma | C# tarafından çağrılma |
|---|---|---|
| Python | [single_trader.py](../../codes/inputs/bridge/single_trader.py) 01 betiğini seçili profillerle çalıştırır. [client.py](../../codes/inputs/bridge/client.py) subprocess.run kullanır. | [worker.py](../../codes/inputs/bridge/worker.py) |
| C++ | [client.cpp](../../codes/inputs/bridge/client.cpp) Windows CreateProcessW kullanır. | [worker.cpp](../../codes/inputs/bridge/worker.cpp) |
| Lua | [client.lua](../../codes/inputs/bridge/client.lua) sabit os.execute komutuyla çalışır. | [worker.lua](../../codes/inputs/bridge/worker.lua) |

~~~powershell
$env:Path = (Split-Path -Parent $bridge) + ";" + $env:Path
g++ -std=c++17 codes/inputs/bridge/client.cpp -o bin/client.exe
g++ -std=c++17 codes/inputs/bridge/worker.cpp -o bin/worker.exe
~~~

### C# içinden üç dilde işlem özeti

Sırayla [04_runCSharpToPython.bat](../../codes/inputs/bridge/04_runCSharpToPython.bat), [05_runCSharpToCpp.bat](../../codes/inputs/bridge/05_runCSharpToCpp.bat) ve [06_runCSharpToLua.bat](../../codes/inputs/bridge/06_runCSharpToLua.bat) çalıştırılır. Python 3, g++ ve Lua 5.3 veya üstü gerekir. [Ortak başlatıcı](../../codes/inputs/bridge/runTradeStats.ps1) dil başına bin/bridgeExamples altında bir Release kopyası hazırlar. Yalnızca bu kopyanın AppConfig dosyasına ilgili programın yerel yolunu ve örnek iş akışını kaydeder. Her denemenin request.json ve result.json dosyaları codes/outputs/bridge/csharp-to-<dil> altında ayrı bir dizindedir.

[BridgeTradeStats.csx](../../codes/inputs/scripts/runs/Helpers/BridgeTradeStats.csx) beş örnek işlem sonucunu [Python](../../codes/inputs/bridge/trade_stats.py), [C++](../../codes/inputs/bridge/trade_stats.cpp) veya [Lua](../../codes/inputs/bridge/trade_stats.lua) programına standart girdiden JSON tam sayı dizisi olarak gönderir. Bu örnekte piyasa verisi okunmaz ve SingleTrader çalıştırılmaz. 120, -40, 80, -20 ve 0 için 2 kârlı, 2 zararlı, 1 başa baş işlem ve 140 net sonuç beklenir. C# dil adını ve tüm sayıları yeniden kontrol eder. Eşleşmede result.verified true olur. Üç başlatıcı da ayrı kopyada doğrulandı. Net sonucu 141 olarak döndüren test kopyasında success false alındı.

### Harici programları elle kaydetme

Ters yönde Programs için örnek kayıt aşağıdadır. Uygun olanları ekle. Arguments alanı sabit dizi olmalı. İstek verisi bu listeye eklenmez.

~~~json
{
  "python": {
    "Executable": "C:/Program Files/Python313/python.exe",
    "Arguments": ["D:/Aykut/Projects/AlgoTradeWithGPT/codes/inputs/bridge/worker.py"]
  },
  "lua": {
    "Executable": "C:/Lua/lua.exe",
    "Arguments": ["D:/Aykut/Projects/AlgoTradeWithGPT/codes/inputs/bridge/worker.lua"]
  },
  "cpp": {
    "Executable": "D:/Aykut/Projects/AlgoTradeWithGPT/bin/worker.exe",
    "Arguments": []
  }
}
~~~

~~~json
{"version":1,"requestId":"python-call","operation":"runExternal","scriptId":"python","args":{"symbol":"VIP-X030-T","period":"01"}}
~~~

Alt süreç yalnız args nesnesini UTF-8 standart girdiden okur. Girdi sonunda akış kapanır. Standart çıktı tek bir geçerli JSON değeri olmalı. Örnek işçiler dil adını ve args içeriğini geri döndürür. Hata akışı loga gider. Her çıktı akışının sınırı 1.048.576 karakterdir. Doğrudan CSX içinde de çağrılabilir.

~~~csharp
return await CSharpBridge.RunExternalAsync(Run.Engine.Settings.CSharpBridge, "python", Args, Log, Token);
~~~

## WebChart ve JavaScript

Varsayılan durumda ek düğme veya WebSocket uç noktası yoktur. AppSettings.CSharpBridge.ChartScripts değerini aşağıdaki gibi ayarlayıp normal SingleTrader grafiğini yeniden aç.

~~~json
{"Son 100 bar":"Focus.csx"}
~~~

Grafikte hızlı görünüm grubunun yanındaki CSX listesinden Son 100 bar seçildiğinde [Focus.csx](../../codes/inputs/scripts/bridge/Focus.csx) tetiklenir. Aynı çağrı tarayıcıdan da yapılabilir.

~~~javascript
const ranges = await window.algoTradeBridge.run("Son 100 bar", { bars: 250 });
console.log(ranges.before, ranges.after);
~~~

1. [chart.js](../../codes/src/AlgoTrade.LightweightCharts/Web/chart.js) açık sekme için yerel WebSocket bağlantısı açar. Kayıtlı kimliği ve parametreleri gönderir.
2. [ChartBridge](../../codes/src/AlgoTrade.LightweightCharts/ChartBridge.cs) aynı kaynak ve oturum bilgisini doğrular. Aynı sunucuda bir etkin betiğe izin verir.
3. [ChartScript](../../codes/src/AlgoTrade.Core/Scripting/ChartScript.cs) içinden GetSelectionAsync görünür OHLC aralığını ve toplam bar sayısını alır. İlk ve son indeksler sıfır tabanlı ve dahildir. Bu komut elle seçilmiş çizim aralığını döndürmez.
4. C# SetVisibleRangeAsync ile aynı sekmedeki grafiğe yeni aralığı uygulatır. Sekme komut sıra numarasıyla sonucu döndürür. Sembol veya grafik verisi değişirse bağlantı bırakılır.

Bu sürümde açık ve canlı OHLC grafiği gerekir. Bağlantı bir betik çağrısı boyunca açıktır. Arşiv grafikleri, kapalı sekmeyi dışarıdan açma ve sürekli bildirim kapsam dışıdır. Grafik komutları ham JavaScript kodu çalıştırmaz.

### Grafik serisi ve işaret örneği

İsteğe bağlı kayıt için AppConfig.json içinde CSharpBridge.ChartScripts alanına şu iki girdi eklenebilir. Varsayılan seçim değiştirilmedi.

~~~json
{
  "SMA 20": "MovingAverage.csx",
  "CSX çizimini kaldır": "ClearOverlay.csx"
}
~~~

GetClosesAsync bir istekte en fazla 1024 kapanış alır. MovingAverage.csx görünür son 500 barın 20 dönemlik basit ortalamasını, başlangıçtan önceki 19 barı da kullanarak hesaplar. SetOverlayAsync aynı sekmedeki tek CSX çizgisini ve işaretini değiştirir. Başka bir veri serisine geçildiğinde ya da ClearOverlayAsync ile kaldırılır. Emir veya raporlar değişmez. Seri ve işaret indeksleri sıfır tabanlıdır.

## Kabul planı

- [x] Release derlemesi uyarısız tamamlandı. [BridgeTests.cs](../../codes/tests/AlgoTrade.Tests/BridgeTests.cs) dahil 141 test geçti.
- [x] Python, C++ ve Lua istemcileri aynı CSX örneğinden count=3 ve sum=10 aldı. Ters yönde üç süreç de Türkçe karakterleri, emojiyi ve sayı dizisini korudu. Lua 5.4.7 geçici dizinde derlendi. Kalıcı kurulum yapılmadı.
- [x] Bozuk istek ve çıktı, bilinmeyen kimlik, 7 çıkış kodu ve süre aşımı denendi. Aynı dizindeki ikinci çağrı önceki sonucu değiştirmedi. Bir saniyelik sınır aşıldığında “Süre aşıldı.” yanıtı doğrulandı. Çağıranın iptali ayrı işlenir.
- [x] VIP-X030-T 01 verisinin ilk 2.000 barında menü [8] ve Bridge üzerinden 01 koşumunun özetleri eşleşti. 49 işlem, 1980 komisyon, -2280 net sonuç ve 97720 son bakiye görüldü. Test öncesi ve sonrası 16 kaynak ayar dosyasının özet değerleri aynı kaldı.
- [x] Chromium üzerinde focus betiği JavaScript ile son 250 barı, CSX menüsüyle son 100 barı gösterdi. İkinci sekmenin aralığı birinciyi etkilemedi. Eşzamanlı çağrı, yanlış oturum, farklı kaynak ve kayıtsız betik reddedildi. Bağlantı kapandıktan sonra yeni çağrı başarılı oldu. OHLC üzerinden Renko görünümüne geçildiğinde bekleyen komut iptal edildi.
