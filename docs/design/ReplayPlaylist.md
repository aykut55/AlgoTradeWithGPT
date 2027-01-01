# Çevrimdışı Replay oynatma listeleri

[CSX 16 ve 17](ScriptTools.md) ile örnek liste üretilir, mevcut listeler düzenlenir ve birleştirilir.

[9m] Offline Replay Playlist, önceden kaydedilmiş STB koşumlarını aynı WebChart grafiğinde karşılaştırır. CSV okuma, strateji çalıştırma ve emir üretme adımları yoktur. [ReplaySignalStrategy](ReplaySignalStrategy.md) ayrı bir özelliktir.

## Kullanım

1. [9m] seç. Kayıtlı listeyi numarasıyla aç veya N ile yeni liste oluştur.
2. Yeni listede aynı sembol, periyot ve tarih aralığındaki STB numaralarını istediğin sırada gir. Örneğin `3,1,2` seçildiğinde 3 numaralı kayıt ana hesaptır. Aynı dosya iki kez seçilemez.
3. Bir liste adı ver. Uygulama kaynakları doğrular, listeyi kaydeder ve grafik açıksa gösterir. Mevcut dosyanın üzerine yazılmaz. Seçim sırasında Esc veya 0 işlemi iptal eder.
4. Sonradan [9m] ile listeyi seç. İlk açılışta OHLC ve Replay karşılaştırma panelleri görünür. Replay menüsünde hesap seçimi OHLC mum renklerini ve pozisyon giriş çizgilerini değiştirir. Sinyalleri gizle seçeneği de bulunur. Pozisyon paneli listeden çıkarılsa bile hesap seçimi için pozisyon serisi aktarılır.

Panels → Ana hesabın panelleri ile ilk STB’nin standart analizlerini aç. Panels → Replay ile sade görünüme dön. Full seçildiğinde karşılaştırma ve normal paneller birlikte görünür. Tek tek seçim de yapılabilir. Normal panel adları ve Report Viewer ilk hesabı belirtir. OHLC seçimi bu hesabı değiştirmez. Replay düzeni ayrı kaydedilir.

[9m] açıldığında kayıtlı JSON listeleri taranır. N seçimi STB arşivlerini alt klasörlerle birlikte tarar. Tekli koşum için tek STB, çoklu koşum için Main ve Children altındaki istenen STB dosyaları seçilebilir. [9j] mevcut grup arşivini kendi görünümünde açmaya devam eder.

## Dosyalar

STB klasörü AppConfig.json ile seçilen rapor profilinin LoadBinary bölümünden gelir. Varsayılan kök `inputs/binaries` dizinidir. Grafik kapalıyken liste oluşturulabilir ve doğrulanabilir. Görüntüleme için ChartConfig etkin olmalıdır.

Listeler `outputs/replayPlaylists/<ad>.json` dosyalarında saklanır. Bu dizini temizlemek listeleri siler. Oluşturulan listeyi düzenlemek için dosyayı farklı bir adla kopyalayıp Tracks sırasını, Label ve Panels alanlarını değiştirebilirsin. File ve Sha256 birlikte kalmalıdır. Kaynak seçerken sonraki koşumda değişebilecek SingleTrader.stb yerine tarihli kaydı veya kalıcı grup arşivini tercih et.

| Panel | Gösterilen değer |
|---|---|
| NetReturn | Net getiri tutarı |
| NetReturnPercent | Hesabın kendi başlangıç sermayesine göre net getiri yüzdesi |
| Position | Gerçekleşen pozisyon yönü |
| Signal | Strateji sinyal yönü |
| RealizedPnL | Kapanmış işlemlerin toplam net sonucu |
| OpenPnL | Açık pozisyonun net sonucu |

İlk üç panel varsayılan olarak eklenir. Yön değerleri AL için +1, SAT için −1 ve FLAT için 0 olur. Renkler grafik profilinin PlotColors sırasına göre seçilir. Net tutarları karşılaştırırken para birimlerinin uyumunu kontrol et. Döviz dönüşümü yapılmaz.

## Uygulama ve sınırlar

[Program.Replay](../../codes/AlgoTrade.Console/Program.Replay.cs) yalnızca STB başlıklarını listeleyerek seçimi alır. [ReplayPlaylist](../../codes/src/AlgoTrade.Core/Trading/Analysis/ReplayPlaylist.cs) kaynakları sırasıyla açar, dosya özetini, sembolü, periyodu, tam bar sayısını ve her barın zamanını ve OHLC değerlerini denetler. İlk uyuşmazlıkta işlem durdurulur. Tarih kesişimi alınmaz ve eksik bar doldurulmaz.

Ana arşivin bellekteki PlotSeries listesine karşılaştırma serileri eklenir. Diğer arşivlerin yalnızca seçilen serileri tutulur. Her seri bar başına 8 bayt ek yer gerektirir. Kaynak STB dosyaları değiştirilmez. Yerel Python grafiği, birleşik NPZ dosyası veya zamanlayıcıyla bar oynatma üretilmez.

[Testler](../../codes/tests/AlgoTrade.Tests/ReplayPlaylistTests.cs) menüden kayıt ve yeniden açma, ChartFrame aktarımı, ek paneller, iptal, geçersiz yollar, değişen dosya ve bar uyuşmazlığını kapsar.
