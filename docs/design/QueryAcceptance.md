# Query ve Scanner kabul kontrolleri

31.12.2026 · [Profil ve uyumluluk testleri](../../codes/tests/AlgoTrade.Tests/QueryAcceptanceTests.cs) · [Viewer testi](../../codes/tests/AlgoTrade.Tests/ScannerViewerTests.cs)

## Tekrar çalıştırma

Depo kökünden .NET 10 SDK ile aşağıdaki komut çalıştırılır.

```powershell
dotnet test codes/tests/AlgoTrade.Tests/AlgoTrade.Tests.csproj -m:1 -c Release --filter "TestCategory=QueryAcceptance" --logger "trx;LogFilePrefix=QueryAcceptance"
```

Varsayılan profil testi sabit 1.024 VİOP barını kullanır. Uzun deney için ayrı çalışma kopyasında `codes/tests/AlgoTrade.Tests/bin/Release/net10.0/Regression/Long` dizinine orijinal THYAO ve VIP-X030-T CSV dosyaları konur. Bu dizin varsa test oradaki tüm CSV serilerini kullanır. Veriler dakika periyodunda ve en az 1.024 bar olmalıdır. Bellek testi bu dizindeki VIP-X030-T.csv dosyasını kullanır. TRX içinde PROFILE, FILTER ve MEMORY satırları bulunur. Kullanıcının uygulama ayarları ve çıktı arşivleri değiştirilmez.

## Katalog ve filtreler

- THYAO 05 için 02.07.2015–11.12.2026 arasında 265.225 bar, VIP-X030-T 05 için 11.06.2007–11.12.2026 arasında 567.983 bar kullanıldı. Her seride 34 sorgunun v1 ve v2 profilleri çalıştırıldı. Toplam 56.658.144 profil ve bar çifti kontrol edildi.
- StrategyAndQuery ile ham AL ve SAT yönleri ve hazır barlardaki iki gösterge değeri karşılaştırıldı. SimpleMostQuery çıktısı önce EXMOV, sonra MOST değerini taşır. SuperTrend yönü ikinci grafik serisinden alınır. QueryOnly tekrarında hazırlık, yön, neden, değerler, ilk ve son eşleşme karşılaştırıldı. Emir oluşmadığı kontrol edildi. Ortak gösterge ve strateji kodları kullanıldığı için bu çalışma gösterge formüllerinin bağımsız doğrulaması değildir.
- Gün filtresinde pazartesi, çarşamba ve cuma seçildi. Saat aralığı 10.00 dahil, 16.00 hariç tutuldu. Seans sonu 17.00 olarak seçildi. OnlyBuySell profilinde kapalı gelen üç filtre testte açıldı. Stratejinin AllowEntry ve ShouldCloseSession kararları aynı zaman girdisiyle sorguya ve bağımsız takvim kontrolüne karşı sınandı.
- Query gün ve saat kontrolünde barın açılış zamanını kullanır. Strategy yönetiminde strateji sinyal filtresi barın kapanışını kullanır. Örneğin 15.34 açılışlı bir dakikalık SAT barında başlangıç 15.35 dahil seçilirse Query eşleşmez, strateji sinyal verebilir. Bitiş 15.35 hariç olursa tersi görülür. Yedi sınır örneği dahil ve hariç uçları ve geceye taşan aralığı kapsar. Gerçekleşen işlemler ayrıca pozisyon ve emir zamanına bağlıdır.
- SimpleHYLY iki serinin varsayılan v1 ve v2 profillerinde hiç eşleşmedi. Ek olarak 512 barlık VİOP 01 örneğinde her iki yönde mod 2 ile AL ve SAT üretildi ve ham yönler karşılaştırıldı.

## Eski ayarlar ve bellek

Geçici dizindeki QueryConfig, MultipleQueryConfig ve QueryScannerConfig bağlantıları, dosyaları ve sorgu betikleri kaldırıldı. Aynı 512 bar ile SingleTrader koşumunun bar sayısı, kapanan işlem sayısı, net sonucu ve komisyonu korundu. Konfigürasyon logu okunabildi.

567.983 VİOP barında SimpleQuery v1 aynı motorda dört kez çalıştırıldı. Her seferinde 10.195 eşleşme, sıfır işlem ve sıfır işlem listesi barı kaydedildi. Adım döngüsü ve Terminate sırasında ölçülen iş parçacığı tahsisi koşum başına 120 bayttı. Zorlanmış çöp toplama sonrası yönetilen bellek 69.228.224 bayttan 69.231.608 bayta çıktı. Bu ölçüm test sürecine aittir. Veri yükleme ve Init tahsisleri 120 baytlık ölçüme dahil değildir. Dört tekrar tüm senaryolar için bellek sızıntısı olmadığını kanıtlamaz.

## Viewer doğrulaması

Kalıcı test geçici dizinde gerçek Kestrel sunucusunu dinamik bir 127.0.0.1 portunda açar. Query Scanner satırı yayımlandığında koşum Running durumundayken veri okunur. Her iki Scanner için yeni koşumla önceki arşive taşınır. Arşivdeki satır yeniden çalıştırılır. Sorgu raporunda eşleşmeler ve grafik, strateji raporunda katalog ile seçilen STB özeti okunur.

Ayrı kopyada başsız Chromium ile de denendi. 512 barlık seri kullanıldı. Yayın sırasında 1/1 görüldü, piyasa filtresi uygulandı ve indirilen CSV içinde VIP-X030-T bulundu. Arşivden seçilen sorgunun raporunda sekiz eşleşme ile OHLC grafiği açıldı. Stratejide bağlantının belirttiği STB seçildi, SimpleStrategy başlığı ile 512 bar görüntülendi. Tarayıcı denemesi tek seferliktir. Kalıcı testler Chromium gerektirmez. Tam BIST ve VİOP taramasında çok çalışanlı arayüz yükü ölçülmedi.

## Profil sonuçları

İlk ve son sütunları filtresiz eşleşmelerin sıfırdan başlayan bar indeksleridir. Engellenen sütunu gün, saat ve seans sonu kurallarının elediği eşleşme sayısıdır.

### THYAO 05

| Sorgu | Sürüm | Hazır | Eşleşme | İlk | Son | Engellenen |
|---|---|---:|---:|---:|---:|---:|
| Query001_BarAcilisi | v1 | 265225 | 252959 | 1 | 265224 | 142403 |
| Query001_BarAcilisi | v2 | 265225 | 252959 | 1 | 265224 | 142403 |
| Query002_MaDamar | v1 | 265184 | 265184 | 41 | 265224 | 149783 |
| Query002_MaDamar | v2 | 265184 | 265184 | 41 | 265224 | 149783 |
| Query003_SaatReferansi | v1 | 265225 | 246199 | 7 | 265224 | 138545 |
| Query003_SaatReferansi | v2 | 265225 | 227229 | 14 | 265224 | 131077 |
| Query004_MAQuery | v1 | 265225 | 121178 | 199 | 265224 | 66656 |
| Query004_MAQuery | v2 | 265225 | 92753 | 200 | 265224 | 51831 |
| SimpleADXQuery | v1 | 265196 | 5294 | 92 | 264896 | 3345 |
| SimpleADXQuery | v2 | 265182 | 2366 | 93 | 264419 | 1479 |
| SimpleATRQuery | v1 | 265204 | 11864 | 50 | 265222 | 7520 |
| SimpleATRQuery | v2 | 265204 | 11832 | 70 | 265222 | 7569 |
| SimpleAlphaTrendQuery | v1 | 265209 | 30998 | 25 | 265212 | 18094 |
| SimpleAlphaTrendQuery | v2 | 265203 | 31142 | 25 | 265212 | 18232 |
| SimpleBollingerQuery | v1 | 265204 | 16760 | 25 | 265217 | 10419 |
| SimpleBollingerQuery | v2 | 265203 | 16402 | 25 | 265222 | 10228 |
| SimpleCMFQuery | v1 | 265204 | 21452 | 22 | 265222 | 12095 |
| SimpleCMFQuery | v2 | 265203 | 20618 | 22 | 265223 | 11652 |
| SimpleComboQuery | v1 | 265224 | 262888 | 7 | 265224 | 148486 |
| SimpleComboQuery | v2 | 265224 | 74597 | 17 | 265222 | 42338 |
| SimpleComboQueryRule001 | v1 | 265217 | 262887 | 8 | 265224 | 148485 |
| SimpleComboQueryRule001 | v2 | 265217 | 255971 | 8 | 265224 | 144729 |
| SimpleComboQueryRule002 | v1 | 265211 | 74597 | 17 | 265222 | 42338 |
| SimpleComboQueryRule002 | v2 | 265211 | 66705 | 17 | 265222 | 37984 |
| SimpleComboQueryRule003 | v1 | 265190 | 124415 | 35 | 265224 | 73040 |
| SimpleComboQueryRule003 | v2 | 265190 | 123585 | 35 | 265224 | 72461 |
| SimpleDIQuery | v1 | 265210 | 19274 | 25 | 265128 | 11469 |
| SimpleDIQuery | v2 | 265203 | 15248 | 49 | 265128 | 9148 |
| SimpleHHVLLVQuery | v1 | 265204 | 19120 | 50 | 265222 | 11749 |
| SimpleHHVLLVQuery | v2 | 265203 | 18662 | 50 | 265222 | 11498 |
| SimpleHYLYQuery | v1 | 265204 | 0 | — | — | 0 |
| SimpleHYLYQuery | v2 | 265203 | 0 | — | — | 0 |
| SimpleIchimokuQuery | v1 | 265198 | 13492 | 27 | 265221 | 7708 |
| SimpleIchimokuQuery | v2 | 265198 | 13975 | 27 | 265219 | 8047 |
| SimpleKairiQuery | v1 | 265204 | 66 | 6285 | 252750 | 42 |
| SimpleKairiQuery | v2 | 265203 | 66 | 6285 | 252750 | 42 |
| SimpleMACDQuery | v1 | 265189 | 21138 | 47 | 265215 | 12448 |
| SimpleMACDQuery | v2 | 265189 | 24888 | 47 | 265214 | 14518 |
| SimpleMAQuery | v1 | 265205 | 15526 | 21 | 265215 | 8752 |
| SimpleMAQuery | v2 | 265205 | 15711 | 20 | 265215 | 8910 |
| SimpleMFIQuery | v1 | 265210 | 10817 | 35 | 265189 | 6176 |
| SimpleMFIQuery | v2 | 265203 | 5723 | 35 | 265190 | 3251 |
| SimpleMavilimWQuery | v1 | 265125 | 18687 | 103 | 265128 | 11386 |
| SimpleMavilimWQuery | v2 | 265125 | 18687 | 103 | 265128 | 11386 |
| SimpleMomentumQuery | v1 | 265212 | 39764 | 14 | 265212 | 22617 |
| SimpleMomentumQuery | v2 | 265203 | 30017 | 23 | 265215 | 17019 |
| SimpleMostQuery | v1 | 265204 | 7344 | 130 | 265032 | 4458 |
| SimpleMostQuery | v2 | 265211 | 7320 | 130 | 265010 | 4408 |
| SimpleOTTQuery | v1 | 265223 | 4204 | 150 | 265118 | 2616 |
| SimpleOTTQuery | v2 | 265204 | 5064 | 153 | 265053 | 2974 |
| SimplePMaxQuery | v1 | 265214 | 798 | 672 | 263147 | 491 |
| SimplePMaxQuery | v2 | 265204 | 1446 | 151 | 264739 | 914 |
| SimpleParabolicSARQuery | v1 | 265223 | 18173 | 22 | 265214 | 10915 |
| SimpleParabolicSARQuery | v2 | 265223 | 23570 | 22 | 265214 | 13984 |
| SimpleQuery | v1 | 265175 | 4666 | 50 | 265129 | 2838 |
| SimpleQuery | v2 | 265175 | 6155 | 53 | 265129 | 3749 |
| SimpleRSIQuery | v1 | 265210 | 7806 | 134 | 265192 | 4581 |
| SimpleRSIQuery | v2 | 265203 | 3961 | 154 | 265192 | 2290 |
| SimpleStochasticQuery | v1 | 265207 | 48902 | 26 | 265219 | 27548 |
| SimpleStochasticQuery | v2 | 265212 | 47266 | 13 | 265219 | 26761 |
| SimpleSuperTrendQuery | v1 | 265215 | 2430 | 150 | 265129 | 1572 |
| SimpleSuperTrendQuery | v2 | 265215 | 2430 | 150 | 265129 | 1572 |
| SimpleTillsonT3Query | v1 | 265194 | 70618 | 33 | 265222 | 39832 |
| SimpleTillsonT3Query | v2 | 265098 | 27959 | 146 | 265214 | 16471 |
| SimpleWaveTrendQuery | v1 | 265183 | 40504 | 47 | 265213 | 23294 |
| SimpleWaveTrendQuery | v2 | 265179 | 38000 | 47 | 265213 | 21841 |
| SuperTrendQuery | v1 | 265215 | 2430 | 150 | 265129 | 1572 |
| SuperTrendQuery | v2 | 265204 | 2810 | 150 | 265129 | 1854 |

### VIP-X030-T 05

| Sorgu | Sürüm | Hazır | Eşleşme | İlk | Son | Engellenen |
|---|---|---:|---:|---:|---:|---:|
| Query001_BarAcilisi | v1 | 567983 | 560606 | 1 | 567982 | 359924 |
| Query001_BarAcilisi | v2 | 567983 | 560606 | 1 | 567982 | 359924 |
| Query002_MaDamar | v1 | 567942 | 567942 | 41 | 567982 | 364657 |
| Query002_MaDamar | v2 | 567942 | 567942 | 41 | 567982 | 364657 |
| Query003_SaatReferansi | v1 | 567983 | 516362 | 49 | 567982 | 320476 |
| Query003_SaatReferansi | v2 | 567983 | 487221 | 56 | 567982 | 308895 |
| Query004_MAQuery | v1 | 567983 | 264531 | 205 | 567982 | 168918 |
| Query004_MAQuery | v2 | 567983 | 200872 | 206 | 567981 | 129000 |
| SimpleADXQuery | v1 | 567954 | 10362 | 33 | 567903 | 6638 |
| SimpleADXQuery | v2 | 567940 | 4673 | 150 | 567711 | 3076 |
| SimpleATRQuery | v1 | 567962 | 30163 | 29 | 567946 | 19765 |
| SimpleATRQuery | v2 | 567962 | 29489 | 29 | 567948 | 19247 |
| SimpleAlphaTrendQuery | v1 | 567967 | 66320 | 26 | 567923 | 41465 |
| SimpleAlphaTrendQuery | v2 | 567961 | 65642 | 26 | 567923 | 40825 |
| SimpleBollingerQuery | v1 | 567962 | 35572 | 21 | 567977 | 23609 |
| SimpleBollingerQuery | v2 | 567961 | 34829 | 34 | 567977 | 23141 |
| SimpleCMFQuery | v1 | 567962 | 51556 | 23 | 567981 | 33675 |
| SimpleCMFQuery | v2 | 567961 | 49696 | 33 | 567981 | 32564 |
| SimpleComboQuery | v1 | 567982 | 565144 | 7 | 567982 | 362881 |
| SimpleComboQuery | v2 | 567982 | 169684 | 20 | 567980 | 109443 |
| SimpleComboQueryRule001 | v1 | 567975 | 565143 | 8 | 567982 | 362881 |
| SimpleComboQueryRule001 | v2 | 567975 | 558135 | 8 | 567982 | 358597 |
| SimpleComboQueryRule002 | v1 | 567969 | 169684 | 20 | 567980 | 109443 |
| SimpleComboQueryRule002 | v2 | 567969 | 153022 | 20 | 567980 | 98940 |
| SimpleComboQueryRule003 | v1 | 567948 | 272427 | 35 | 567953 | 178697 |
| SimpleComboQueryRule003 | v2 | 567948 | 268911 | 35 | 567981 | 176321 |
| SimpleDIQuery | v1 | 567968 | 43640 | 33 | 567934 | 27706 |
| SimpleDIQuery | v2 | 567961 | 34058 | 34 | 567927 | 21937 |
| SimpleHHVLLVQuery | v1 | 567962 | 55331 | 21 | 567977 | 36928 |
| SimpleHHVLLVQuery | v2 | 567961 | 54002 | 34 | 567977 | 36097 |
| SimpleHYLYQuery | v1 | 567962 | 0 | — | — | 0 |
| SimpleHYLYQuery | v2 | 567961 | 0 | — | — | 0 |
| SimpleIchimokuQuery | v1 | 567956 | 28460 | 39 | 567930 | 18163 |
| SimpleIchimokuQuery | v2 | 567956 | 29558 | 37 | 567929 | 18895 |
| SimpleKairiQuery | v1 | 567962 | 52 | 12197 | 558633 | 46 |
| SimpleKairiQuery | v2 | 567961 | 54 | 12197 | 558633 | 48 |
| SimpleMACDQuery | v1 | 567947 | 41678 | 52 | 567954 | 26738 |
| SimpleMACDQuery | v2 | 567947 | 48872 | 51 | 567982 | 31292 |
| SimpleMAQuery | v1 | 567963 | 32299 | 34 | 567973 | 20754 |
| SimpleMAQuery | v2 | 567963 | 32629 | 34 | 567970 | 21037 |
| SimpleMFIQuery | v1 | 567968 | 18030 | 112 | 567982 | 12687 |
| SimpleMFIQuery | v2 | 567961 | 10091 | 177 | 567956 | 7398 |
| SimpleMavilimWQuery | v1 | 567883 | 35753 | 162 | 567927 | 23117 |
| SimpleMavilimWQuery | v2 | 567883 | 35753 | 162 | 567927 | 23117 |
| SimpleMomentumQuery | v1 | 567970 | 79051 | 28 | 567974 | 50839 |
| SimpleMomentumQuery | v2 | 567961 | 59536 | 34 | 567977 | 38414 |
| SimpleMostQuery | v1 | 567962 | 11044 | 105 | 567893 | 7343 |
| SimpleMostQuery | v2 | 567969 | 10850 | 88 | 567888 | 7077 |
| SimpleOTTQuery | v1 | 567981 | 5232 | 115 | 567888 | 3580 |
| SimpleOTTQuery | v2 | 567962 | 7866 | 115 | 567865 | 5104 |
| SimplePMaxQuery | v1 | 567972 | 2616 | 85 | 567221 | 2030 |
| SimplePMaxQuery | v2 | 567962 | 4938 | 85 | 567831 | 3672 |
| SimpleParabolicSARQuery | v1 | 567981 | 41460 | 26 | 567968 | 26562 |
| SimpleParabolicSARQuery | v2 | 567981 | 53730 | 26 | 567967 | 34165 |
| SimpleQuery | v1 | 567933 | 10195 | 170 | 567935 | 6808 |
| SimpleQuery | v2 | 567933 | 13067 | 166 | 567934 | 8607 |
| SimpleRSIQuery | v1 | 567968 | 18343 | 19 | 567951 | 11812 |
| SimpleRSIQuery | v2 | 567961 | 9589 | 26 | 567832 | 6060 |
| SimpleStochasticQuery | v1 | 567965 | 110816 | 19 | 567980 | 71017 |
| SimpleStochasticQuery | v2 | 567970 | 109373 | 16 | 567980 | 70001 |
| SimpleSuperTrendQuery | v1 | 567973 | 6980 | 34 | 567935 | 4870 |
| SimpleSuperTrendQuery | v2 | 567973 | 6980 | 34 | 567935 | 4870 |
| SimpleTillsonT3Query | v1 | 567952 | 141645 | 31 | 567982 | 90706 |
| SimpleTillsonT3Query | v2 | 567856 | 52758 | 139 | 567968 | 33465 |
| SimpleWaveTrendQuery | v1 | 567941 | 85409 | 51 | 567977 | 54856 |
| SimpleWaveTrendQuery | v2 | 567937 | 80217 | 51 | 567977 | 51651 |
| SuperTrendQuery | v1 | 567973 | 6980 | 34 | 567935 | 4870 |
| SuperTrendQuery | v2 | 567962 | 7806 | 34 | 567878 | 5314 |
