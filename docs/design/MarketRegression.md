# Kalıcı piyasa regresyon testleri

[RunMarketRegression.bat](../../codes/tests/RunMarketRegression.bat) dosyasını çift tıklayın. .NET 10 SDK ile Release derlemesi ve 13 test çalışır. Ana uygulama açılmaz. Testler kendi geçici ayarlarını kullanır. Piyasa veri klasörüne erişim gerekmez.

BAT her çalıştırıldığında `codes/outputs/regression` altında zaman damgalı bir TRX raporu oluşturulur. Aynı dizindeki yeni `Bars-*` klasöründe `THYAO.actual.tsv` ve `VIP-X030-T.actual.tsv` bulunur. Bu dosyalar ilgili hesaplamalar tamamlandığında, beklenen sonuçla karşılaştırma yapılmadan önce yazılır.

Yalnızca testleri çalıştırmak için depo kökünde şu komut kullanılabilir.

```powershell
dotnet test codes/tests/AlgoTrade.Tests/AlgoTrade.Tests.csproj -m:1 -c Release --filter "TestCategory=RealDataRegression"
```

## Sabit veri ve beklenen sonuçlar

[Regression dizini](../../codes/tests/AlgoTrade.Tests/Regression) yerel `C:/data/csvFiles` arşivindeki iki serinin ilk 1.024 barını içerir. CSV üst bilgisindeki bar sayısı ve bitiş zamanı örneğe uyarlandı. Dosya içerikleri SHA-256 ile kontrol edilir. Beklenen TSV kayıtları `45d1b7e` sürümünün işlem motoruyla oluşturuldu. Bunlar o sürümün davranışını kaydeder. Bağımsız bir hesap doğrulaması sağlamaz.

| Seri | Periyot | Başlangıç | Bitiş | Tekli | Teyitli tekli | Çoklu | Teyitli çoklu | Sorgu eşleşmesi |
|---|---|---|---|---:|---:|---:|---:|---:|
| THYAO | 5 dk | 02.07.2015 09.30 | 22.07.2015 16.15 | 16 | 8 | 18 | 9 | 17 |
| VIP-X030-T | 1 dk | 12.07.2013 13.52 | 16.07.2013 13.57 | 25 | 2 | 32 | 2 | 26 |

Dört işlem sütununda kapanan işlem sayıları gösterilir. Çoklu hesabın sanal tarafı teyitsiz karşılaştırma için kullanılır. Tekli stratejide EMA dönemleri 20 ve 50, teyitte her iki yönde kâr ve zarar eşikleri %0,75, bekleme sınırı 0 olarak seçildi.

## Kontroller ve fark inceleme

- [Piyasa testleri](../../codes/tests/AlgoTrade.Tests/MarketRegressionTests.cs) her barda zamanı, sorgu durumunu ve dört hesap için kararları, uygulanan komutu, pozisyonu ve net sonucu karşılaştırır. Son bölümde hesap özetleri ve kapalı işlemlerin giriş ve çıkış bilgileri bulunur.
- Strategy Scanner ve Query Scanner sonuçları aynı girdilerle yapılan koşumlarla karşılaştırılır. Tekli, teyitli tekli ve teyitli çoklu optimizasyonlarda birer adayın işlem sayısı ve net sonucu kontrol edilir.
- [Teyit testleri](../../codes/tests/AlgoTrade.Tests/ConfirmationParityTests.cs) sentetik fiyatlarla 108 eşik karşılaştırması ve dört emir zamanlama senaryosu içerir. [refProje karşılaştırmasında](refProje/Karsilastirma.md#equitycurvefilter-ve-entry-confirmation) kullanılan formüller bağımsız olarak sınanır. refProje çalıştırılmaz.
- Bir test, kontrollü bir değişiklik yaparak ilk farklı barın, alanın ve beklenen ve gerçekleşen değerlerin hata mesajına yazıldığını denetler.

Bir fark çıktığında önce TRX içindeki ilk hata incelenir. İlgili `.actual.tsv` ile sabit `.tsv` karşılaştırılır. CSV doğrulaması başarısızsa önce kaynağın ve satır sonlarının değişip değişmediği kontrol edilir. Testler beklenen dosyaları güncellemez. Bilinçli davranış değişikliklerinde işlem ve özet farkları incelendikten sonra ilgili TSV, sürüm bilgisi ve tablo birlikte güncellenir.
