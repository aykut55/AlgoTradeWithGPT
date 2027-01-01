# CSX koşum ve Replay araçları

Ana menüden [8] → [1] ile runs dizinini açın. Aşağıdaki numaralar betik ön ekleridir. Örneğin ana menü [14] Strategy Scanner çalıştırır. 14_BridgePipeline.csx için [8] → [1] → 14 seçilir.

| Betik | Varsayılan işlem | Girdi |
|---|---|---|
| [14_BridgePipeline](../../codes/inputs/scripts/runs/14_BridgePipeline.csx) | Veri, EMA kesişimi, SMA filtresi ve SingleTrader | AppSettings.ScriptConfig.Args veya pipeline isteği |
| [15_ScriptDiagnostic](../../codes/inputs/scripts/runs/15_ScriptDiagnostic.csx) | Çalışma ortamı, bar sayısı, ilk ve son bar | Bellek veya ReadData=true ile ayrı oturum |
| [16_GenerateReplaySamples](../../codes/inputs/scripts/runs/16_GenerateReplaySamples.csx) | SimpleStrategy ve SuperTrendStrategy için birer STB ve ortak liste | Strategies içinde benzersiz v1 strateji kimlikleri |
| [17_EditReplayPlaylist](../../codes/inputs/scripts/runs/17_EditReplayPlaylist.csx) | Liste adlarını, sıraları, etiketleri ve STB yollarını gösterir | Lists verilirse yeni liste yazar |

Menüde sonuç outputs/scripts/LastRun.json dosyasına yazılır. Bu dosya sonraki koşumda yenilenir. Örnekler için mevcut ScriptConfig.Args alanını kullanın. Denemeden sonra kendi ayarlarınızı geri yükleyin.

## CSharpBridge

[Bridge protokolündeki](CSharpBridge.md) runWorkflow çağrısında scriptId olarak pipeline veya diagnostic verilir. Menüde yalnızca aşağıdaki args nesnesi ScriptConfig.Args alanına karşılık gelir.

~~~json
{
  "version": 1,
  "requestId": "ema-01",
  "operation": "runWorkflow",
  "scriptId": "pipeline",
  "args": {
    "ReadData": true, "Signal": true, "Filter": true, "Calculate": true,
    "Plot": false, "WriteToDisk": true, "CreateBundle": true,
    "Fast": 10, "Slow": 20, "Trend": 50
  }
}
~~~

1. ReadData mevcut veri profilini ayrı bir motorda okur. false seçilirse açık oturumun yüklü barları paylaşılır. Yeni bir Bridge sürecinde önceden yüklenmiş veri yoktur.
2. Signal hızlı EMA'nın yavaş EMA'yı yukarı veya aşağı kesmesiyle ham AL/SAT üretir. false olduğunda Filter ve Calculate da varsayılan olarak kapanır.
3. Filter sadece kapanışı SMA üzerinde olan AL ve altında olan SAT kararlarını geçirir. İlk Trend barı dolmadan karar geçmez. Filter kapalı olduğunda motorun işlem kuralları geçerliliğini korur.
4. Calculate ham kararları bellekte ReplaySignalStrategy ile SingleTrader'a verir. Bu adım kapalıyken de sinyal dosyası yazılabilir.
5. Plot tamamlanan hesaba ait grafiği açar. ChartConfig.Enabled açık olmalıdır. Etkileşimsiz çağrılarda kapalı tutun.
6. WriteToDisk özet JSON'u ve Signal etkinse ham sinyal bulunan satırların CSV dosyasını outputs/bridge/pipeline altında benzersiz bir klasöre yazar.
7. CreateBundle aynı klasöre Run.stb yazar. Plot ve CreateBundle hesaplama gerektirir. Son üç adım varsayılan olarak kapalıdır.

refProje örneğindeki Bollinger ve HY/LY kuralı yerine bu örnekte EMA ve SMA kullanılır. Grafik LightweightCharts, paket STB biçimindedir. NPZ ve Python panel uyumluluğu kapsam dışındadır.

## Özel bileşke

[CustomConsensus.csx](../../codes/inputs/scripts/consensus/CustomConsensus.csx) örneği için AppSettings.MultipleTraderConfig.Args.Consensus alanında aşağıdaki yapı kullanılabilir. Varsayılan MajorityConsensus değiştirilmedi.

~~~json
{
  "File": "../../scripts/consensus/CustomConsensus.csx",
  "Args": { "Source": "Position", "Mode": "Weighted", "Weights": [3, 1, 1] }
}
~~~

First ilk etkin hesabın pozisyonunu izler. All tüm hesaplar aynı yöndeyse o yönü, aksi halde Flat döndürür. Weighted etkin hesap sırasındaki her çocuk için bir pozitif tam sayı ister. Uzun pozisyonun ağırlığı eklenir, kısa pozisyonunki çıkarılır. Eşitlikte hedef Flat olur. Karar sonrasında ana hesabın mevcut yeniden giriş ve emir kuralları uygulanır.

## Toplu üretim ve liste düzenleme

16 aynı veriyi paylaşan ayrı motorlarla sırayla çalışır. Örnek seçim için ScriptConfig.Args içine aşağıdaki nesneyi yazabilirsiniz.

~~~json
{ "Strategies": ["SimpleStrategy", "SuperTrendStrategy"] }
~~~

İşlem STB okuma dizinindeki ReplaySamples altında yeni dosyalar oluşturur. Dosyalar doğrulanınca outputs/replayPlaylists içine yeni JSON yazılır. [9m] ile listeyi açmak için LoadBinary ve grafik etkin olmalıdır. Eski listeler ve normal SingleTrader.stb korunur. Büyük verilerde hesap başına bir STB için alan bırakın. Kesinti halinde tamamlanmış STB dosyaları kalabilir.

17 ile önce boş Args kullanıp dosya adlarını öğrenin. Aşağıdaki örnekte iki listedeki tüm kayıtlar önce verilen sırada bir araya getirilir. Birden başlayan Order ile üçüncü ve birinci kayıt seçilir. İlk seçilen kayıt ana hesaptır. Tek liste ile de çalışır.

~~~json
{
  "Lists": ["bir.json", "iki.json"],
  "Order": [3, 1],
  "Labels": ["Trend", "EMA"],
  "Panels": ["NetReturn", "Position", "Signal"],
  "Name": "Karsilastirma"
}
~~~

Order, Labels, Panels ve Name isteğe bağlıdır. Aynı STB iki defa seçilemez. Seçilen STB dosyaları, kayıtlı özetleri ve seri uyumu [ReplayPlaylist.Prepare](ReplayPlaylist.md) üzerinden denetlenir. Kaynaklar kopyalanmadan yeni bir JSON üretilir. Var olan dosya üzerine yazılmaz.

## Kabul kontrolleri

1 Ocak 2027 tarihinde ayrı çalışma kopyasında .NET 10 Release ile 320 test geçti. Aşağıdaki iki yerel kontrol bu sayıya dahil değildir. İkisi de geçici testlerle gerçekleştirildi. Ayarlar test kopyasında değiştirildi. Var olan koşum çıktıları korundu. Piyasa dosyası salt okunur açıldı.

- **CSX 14** için 512 barlık VİOP örneğinde Plot ve grafik etkinleştirildi. Kestrel üzerinden gerçek grafik açıldı. Başsız Chromium, VIP-X030-T 01 için /bars yanıtını HTTP 200 ile aldı. Grafikte 0–511 aralığı, OHLC, hacim, işlem yönü, giriş çizgileri, Signals, PnL % ve PnL görüntülendi. Sayfa hatası alınmadı. Grafik kapatıldığında betik tamamlandı.
- **CSX 16** için VIP-X030-T, 01 periyodu, 12.07.2013 13:52 – 31.12.2026 18:09 aralığında 2.050.990 bar kullanıldı. Tek seri okundu. Grafik kapalıydı. SimpleStrategy ve SuperTrendStrategy v1 sırayla çalıştırıldı. Her STB yeniden açılıp seri ve liste uyumu kontrol edildi.

| Ölçüm | Sonuç |
|---|---:|
| SimpleStrategy STB | 128.505.819 bayt |
| SuperTrendStrategy STB | 93.365.614 bayt |
| İki STB toplamı | 211,59 MiB |
| Betik çağrısından liste ve arşiv kontrolleri sonuna kadar | 9,88 sn |
| Test sürecinin en yüksek fiziksel bellek kullanımı | 1.785 MiB |

Süre tek yerel koşuma aittir. Bellek değeri test sürecinin PeakWorkingSet64 ölçümüdür. Disk toplamına JSON ve kaynak CSV dahil değildir. Test temizliğinde geçici STB ve liste kaldırıldı. Kendi menünüzde yeni liste görmek için CSX 16 çalıştırılır.
