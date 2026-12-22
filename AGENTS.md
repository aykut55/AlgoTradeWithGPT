# Zorunlu satır sonu kuralı

Bu projede tüm metin dosyalarında Windows satır sonu (CRLF, `\r\n`) kullan. Yeni, düzenlenen veya kopyalanan dosyaları teslimden önce kontrol et. Tek başına LF veya CR bırakma. Satır sonlarını düzeltirken dosyanın kodlamasını ve BOM bilgisini koru.

# Referans proje

Kullanıcı `refProje` dediğinde `D:\Aykut\Projects\AlgoTrade` dizinini kastediyor. “refProjeye bak” dediğinde bu dizindeki proje kodlarını incele.

Güncel odak `D:\Aykut\Projects\AlgoTrade\src\AlgoTrade.Core` dizini ve alt klasörleridir. Kullanıcı başka bir hedef belirtmeden “bak” veya “refProjeye bak” dediğinde önce burada konuyla ilgili sınıfları ve diğer kaynak kodları incele.

## Geliştirme yaklaşımı

Kodu bu projede sıfırdan yaz. Gerektiğinde refProje’den ilgili kodları bu projeye kopyala ve mevcut yapıya uyarla.

## C# kod tercihi

Başlangıçta null olan referans değişkenlerini türün sonuna `?` eklemeden açık türle tanımla. Örneğin `AlgoTrader algoTrader = null;` yaz. Kullanım yerinde `if (algoTrader != null)` ile açık kontrol yap. Bu değişkenlerde `?.` kullanma. Proje genelindeki nullable denetimini koru.

## Loglama tercihi

Debug ve Release sürümlerinde aynı hedef kayıtlarını kullan. Kullanıcı DebugSink'i Program.cs içindeki kayıt satırını yorum yaparak yönetir. Bu satırı `#if DEBUG` koşuluna bağlama.

## Mimari belgeler

Mimari değişikliklerden önce `docs/design/README.md` dosyasını incele. Proje bağımlılıkları, sınıf sorumlulukları, çalışma akışı veya mimari kararlar değiştiğinde aynı çalışmada `docs/design` altındaki ilgili belgeleri Türkçe güncelle. Çalışan kod ile henüz uygulanmamış önerileri ayır.

## Çalışma parametreleri

AppConfig.json değerlerini başlangıç ayarları olarak ele al. Tasarımda, ayarlar yüklendikten sonra kullanıcı seçimi veya çalışma argümanlarıyla belirli değerlerin geçersiz kılınabilmesini gözet. Örneğin refProje'de SingleTraderRunMode kullanıcı seçimine göre sonradan değiştiriliyor.

JSON dosyalarında kullanıcının belirlediği bölüm ve alan sırasını koru. AppConfig.json dosyasında tek kök bölüm AppSettings olmalıdır. Tüm ayarlar bu bölümün içinde yer alır. Önce DataDirectories, ardından ReadData gelir. StockDataFile ve okuma filtreleri ReadData içinde yer alır.

## Yapay zekâ agent'larıyla test

Kullanıcı “agent” dediğinde öncelikle kod geliştiren ve test eden yapay zekâ asistanını kastediyor. Test senaryolarını bağımsız deneyebilmelisin. Hedef, C# kodunu değiştirmeden ve yeniden derlemeden AppConfig.json üzerinden senaryo ve parametreleri seçebilmek. Mevcut derlemeyi çalıştır, logları ve sonuçları beklenen değerlerle karşılaştır, gerekirse ayarları değiştirip tekrar dene. Kullanıcının ayarlarını ve loglarını korumak için testleri ayrı bir kopyada yap. Kodda sabit değerlerin test ayarlarını ezip ezmediğini kontrol et.

## Oturum açılışı ve kapanışı

Yeni oturumda çalışmaya başlamadan önce `docs/SESSION.md` dosyasını oku. Güncel kod, ayarlar ve Git durumuyla karşılaştır. Kullanıcının son değişikliklerini koru.

Kullanıcı “seni kapatacam”, “seni kapatacağım”, “oturumu kapatıyorum” veya aynı anlamda bir ifade kullandığında, son yanıtı vermeden önce mutlaka `docs/SESSION.md` dosyasını güncelle. Kullanıcının ayrıca hatırlatmasını bekleme. Tarihi, son çalışma noktasını, alınan kararları, güncel ayarları, yapılan testleri ve sonuçlarını, commit edilmemiş çalışmaları ve varsa açık işleri kaydet. Yapılmayan testleri ve henüz uygulanmamış önerileri açıkça ayır.

Dosyayı kaydettikten sonra yeniden oku, son durumu yansıttığını ve CRLF satır sonlarını doğrula. Son yanıtta güncellemeyi kısaca bildir. Kaydetme başarısız olursa sebebini belirt ve oturum özetini yanıtta paylaş.

## Git işlemleri

Commitleri her zaman kullanıcı atar. Asistan commit atmaz. İstendiğinde dosyaları stage alanına ekler ve commit açıklamasını edilgen dilde hazırlar.
