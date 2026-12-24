# Zorunlu satır sonu kuralı

Bu projede tüm metin dosyalarında Windows satır sonu (CRLF, `\r\n`) kullan. Yeni, düzenlenen veya kopyalanan dosyaları teslimden önce kontrol et. Tek başına LF veya CR bırakma. Satır sonlarını düzeltirken dosyanın kodlamasını ve BOM bilgisini koru.

# Referans proje

Kullanıcı `refProje` dediğinde `D:\Aykut\Projects\AlgoTrade` dizinini kastediyor. “refProjeye bak” dediğinde bu dizindeki proje kodlarını incele.

refProje hakkındaki soruları yanıtlarken önce [refProje kaynak haritasını](docs/design/refProje/README.md) ve ilgili Markdown bölümünü kullan. Kullanıcı doğrudan kodu incelemeyi isterse veya belge eksikse, kaynak değişmişse ya da ayrıntı belirsizse ilgili koddan doğrula. Doğrulanan farkları ilgili belgeye işle. refProje ile AlgoTradeWithGPT davranışlarını ayrı belirt.

Güncel odak `D:\Aykut\Projects\AlgoTrade\src\AlgoTrade.Core` dizini ve alt klasörleridir. Kullanıcı başka bir hedef belirtmeden “bak” veya “refProjeye bak” dediğinde önce burada konuyla ilgili sınıfları ve diğer kaynak kodları incele.

## Geliştirme yaklaşımı

Kodu bu projede sıfırdan yaz. Gerektiğinde refProje’den ilgili kodları bu projeye kopyala ve mevcut yapıya uyarla.

## C# kod tercihi

C# kodunda erken return kullanmaktan kaçın. Alternatif çalışma yollarını açık if/else bloklarıyla göster ve mümkün olduğunda metodu tek noktadan sonlandır.

Başlangıçta null olan referans değişkenlerini türün sonuna `?` eklemeden açık türle tanımla. Örneğin `AlgoTrader algoTrader = null;` yaz. Kullanım yerinde `if (algoTrader != null)` ile açık kontrol yap. Bu değişkenlerde `?.` kullanma. Proje genelindeki nullable denetimini koru.

Tüm CSX stratejilerinde aynı #region sırasını kullan. Identity, Fields, Lifecycle, Filters, Signal Logic, Parameters, Indicators & Plots. Lifecycle içinde OnReset, OnInit, OnStep ve OnTerminate arka arkaya bu sırada bulunur. Ortak filtreler StrategyBase sınıfından alınır. Özel filtre gerekiyorsa OnTerminate sonrasındaki Filters bölümünde override edilir. Parametre özellikleri, GetParameters ve IsValidParameterCombination, Parameters bölümünde yer alır. Gösterge erişim ve grafik serisi metotları son bölüme konur.

## SingleTrader yaşam döngüsü

1. Reset() aynı SingleTrader nesnesini yeniden kullanılabilir hale getirmeli. Önceki koşumdan pozisyon, kâr/zarar, bar, sinyal, sayaç veya geçici strateji durumu kalmamalı.
2. Init() tek başına da koşum durumunu ilklemeli ve stratejiyi güncel girdilerle hazırlamalı. Kimlik ve açıkça SetData, SetTradeParams, SetStrategy ile atanmış girdiler Reset ve Init sırasında korunmalı. Yeni alan eklerken koşum durumunu girdilerden ayır.

## Loglama tercihi

Debug ve Release sürümlerinde aynı hedef kayıtlarını kullan. Kullanıcı DebugSink'i Program.cs içindeki kayıt satırını yorum yaparak yönetir. Bu satırı `#if DEBUG` koşuluna bağlama.

## Mimari belgeler

İşlem motoru, stratejiler, göstergeler ve grafik etkileşimi üzerinde çalışırken önce [tasarım kararlarını](docs/design/Trader.md) oku. Kararları, önerileri ve uygulanmış özellikleri ayrı tut.

Mimari değişikliklerden önce `docs/design/README.md` dosyasını incele. Proje bağımlılıkları, sınıf sorumlulukları, çalışma akışı veya mimari kararlar değiştiğinde aynı çalışmada `docs/design` altındaki ilgili belgeleri Türkçe güncelle. Çalışan kod ile henüz uygulanmamış önerileri ayır.

## Çalışma parametreleri

Çalışma ve grafik ayarlarını yalnızca AppConfig.json üzerinden yönet. Kullanıcı istemeden komut satırı seçenekleri ekleme. Agent testlerinde ayrı kopyadaki JSON dosyasını düzenleyip aynı derlemeyi argümansız çalıştır. RunMode ve ChartSettings.Enabled bağımsızdır. Kullanıcı girişi beklemeyen testler için AppSettings.RunMode değerini Automatic ve AppSettings.ChartSettings.Enabled değerini 0 yap.

JSON dosyalarında kullanıcının belirlediği bölüm ve alan sırasını koru. AppConfig.json dosyasında tek kök bölüm AppSettings olmalıdır. Tüm ayarlar bu bölümün içinde yer alır. Önce DataDirectories, ardından ReadData gelir. StockDataFile ve okuma filtreleri ReadData içinde yer alır.

## Yapay zekâ agent'larıyla test

Kullanıcı “agent” dediğinde öncelikle kod geliştiren ve test eden yapay zekâ asistanını kastediyor. Test senaryolarını bağımsız deneyebilmelisin. Hedef, C# kodunu değiştirmeden ve yeniden derlemeden AppConfig.json üzerinden senaryo ve parametreleri seçebilmek. Şimdilik kullanıcı uygulamayı kendisi çalıştırıp logları inceleyecek. Açıkça koşum veya test istemedikçe uygulamayı başlatma. Derlemeyi kontrol edebilirsin. Kullanıcının logdan takip edebileceği kısa ve açıklayıcı kayıtları önceliklendir. Kullanıcının ayarlarını ve loglarını korumak için testleri ayrı bir kopyada yap. Kodda sabit değerlerin test ayarlarını ezip ezmediğini kontrol et.

## Oturum açılışı ve kapanışı

Yeni oturumda çalışmaya başlamadan önce `docs/SESSION.md` dosyasını oku. Güncel kod, ayarlar ve Git durumuyla karşılaştır. Kullanıcının son değişikliklerini koru.

Kullanıcı “seni kapatacam”, “seni kapatacağım”, “oturumu kapatıyorum” veya aynı anlamda bir ifade kullandığında, son yanıtı vermeden önce mutlaka `docs/SESSION.md` dosyasını güncelle. Kullanıcının ayrıca hatırlatmasını bekleme. Tarihi, son çalışma noktasını, alınan kararları, güncel ayarları, yapılan testleri ve sonuçlarını, commit edilmemiş çalışmaları ve varsa açık işleri kaydet. Yapılmayan testleri ve henüz uygulanmamış önerileri açıkça ayır.

Dosyayı kaydettikten sonra yeniden oku, son durumu yansıttığını ve CRLF satır sonlarını doğrula. Son yanıtta güncellemeyi kısaca bildir. Kaydetme başarısız olursa sebebini belirt ve oturum özetini yanıtta paylaş.

## Git işlemleri

Commitleri her zaman kullanıcı atar. Asistan commit atmaz. İstendiğinde dosyaları stage alanına ekler ve commit açıklamasını edilgen dilde hazırlar.
