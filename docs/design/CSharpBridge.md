# CSharpBridge — iki yönlü çalışma taslağı

30.12.2026 · Öneri. Bu belge yeni bir servis veya çalışan API tanımlamıyor. [ReplaySignalStrategy](ReplaySignalStrategy.md) bu köprü olmadan çalışır.

## Mevcut kaynaklar

- [refProje](refProje/Python.md) Python sürecine pythonnet üzerinden CoreCLR yükler. .NET nesneleri bellekte kalabilir.
- Bu projede [WorkflowScript.ExecuteAsync](../../codes/src/AlgoTrade.Core/Scripting/WorkflowScript.cs) CSX koşumlarını yürütür. WorkflowGlobals içinde Run, Args, Token, SourceIdentity ve loglama vardır. [ConsoleWorkflow](../../codes/AlgoTrade.Console/Program.Scripts.cs) şu anda konsol içindeki özel IWorkflowSession uygulamasıdır. Önce konsola bağımlı kısımları ayırmak gerekir.
- [StrategyManager](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs) strateji fabrikası üretir. Harici çağrıda strateji dosyası doğrudan iş akışı gibi yürütülmez. İlgili koşum betiği üzerinden profil seçilir.
- [WebChart](../../codes/src/AlgoTrade.LightweightCharts/Web/chart.js) JavaScript kullanır. [LightweightChartsPlotter](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs) bugün /indicator, /rerun, /reports ve /archive-script gibi belirli uçlar sunar. Genel iki yönlü CSX komut kanalı henüz yoktur.

## Önerilen çağrılar

| İstemci | İstemciden C# tarafına | C# tarafından istemciye |
|---|---|---|
| C# | Ortak .NET sınıfında ExecuteAsync | Kayıtlı .NET metodu veya iş akışı ve tipli sonuç |
| Python | subprocess.run ile küçük .NET çalıştırıcısı | Python yorumlayıcısına kayıtlı .py dosyası ver |
| C++ | CreateProcessW, işlem sonu ve çıkış kodu | Derlenmiş uygulamayı çalıştır |
| Lua | os.execute, çağrı dizininden JSON oku | Lua yorumlayıcısına kayıtlı .lua dosyası ver |
| JavaScript / Lightweight Charts | Yerel HTTP üzerinden kayıtlı CSX çağrısı, sonucu grafikte çiz | Açık oturuma kayıtlı grafik komutu gönder, seçim veya işlem sonucunu geri al |

İlk üç harici dil için her çağrıda ayrı süreç ve çalışma dizini yeterli. Bellek paylaşımı veya sürekli çalışan servis için önce ölçüm yapılacak. Python ve Lua yorumlayıcılarının ve C++ uygulamasının yolu yapılandırmadan çözülecek. Çalışma ayarları AppConfig ile seçilecek. Mevcut ana uygulamaya komut satırı seçeneği eklenmeyecek.

## Sözleşme önerisi

Her iş için ayrı klasörde request.json ve result.json. Günlükler ayrı. Büyük fiyat ve sinyal dizileri için dosya kimliği taşı. Örnek alanlar şimdilik taslaktır.

~~~json
{
  "version": 1,
  "requestId": "example-001",
  "operation": "runWorkflow",
  "scriptId": "01",
  "args": { "ReadData": true }
}
~~~

~~~json
{
  "version": 1,
  "requestId": "example-001",
  "success": true,
  "result": { "artifacts": [] },
  "error": null
}
~~~

Senaryo örneği. C# bir Python programını çağırır. Python tarih, saat ve karar içeren bir CSV üretir. C# bu dosyayı ReplaySignalStrategy ile çalıştırır. WebChart sonuç serisini ve işaretleri gösterir. Ters yönde WebChart kayıtlı koşumu başlatıp sonuç ve hata bilgisini alır.

## Uygulama sırası

1. Konsol girişi beklemeyen ortak oturum, iptal, sürümlü istek ve sonuç modeli, kayıtlı betik listesi. Önce C# içinden ve [8] menüsünden aynı girdilerin eşitliğini kontrol et.
2. Küçük .NET çalıştırıcısı. Python, C++ ve Lua için tek örneğin aynı sonucu üretmesini doğrula. Kullanıcı girdisini kabuk komutu içine yerleştirme. Lua tarafında sabit komut ve JSON dosyası kullan.
3. Ters yön. C# ProcessStartInfo.ArgumentList ile kayıtlı programları başlatır. Hata akışını ayrıca oku, zaman aşımında çağrıyı sonlandır. İptal, eksik çalışma ortamı ve yarım sonuçla ilgili kontroller ekle.
4. WebChart tarafında önce JS → C# çağrısı. Sonra C# → JS için WebSocket veya oturumla eşlenmiş HTTP komut kuyruğu. Örnek komutlar addSeries, setMarkers, getSelection ve setVisibleRange. İstek kimliğiyle yanıtı eşleştir. Kapalı grafik, çoklu sekme ve bağlantı kaybını doğrula.
5. Her iki yönde yetkili yerel oturum, izinli işlem listesi, bağımsız çıktı klasörleri ve eşzamanlı koşum kontrolleri. Tarayıcıdan serbest C# veya JavaScript metni, yürütülebilir dosya yolu ve kabuk komutu kabul etme. CSX kodu uygulama yetkileriyle çalıştığından yalnız güvenilen dosyalar seçilmeli.
