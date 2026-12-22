# Oturum notu — 22 Aralık 2026

## Kaldığımız yer

CSV okuma için beş mod çalışıyor. Son görüşmede iki tekli modun aynı okuma metodunu nasıl kullandığı açıklandı. Bekleyen bir kod değişikliği talebi yok. Yeni oturumda önce [çalışma kurallarını](../AGENTS.md), [mimariyi](design/README.md) ve güncel Git durumunu kontrol et.

Dosyadaki son seçim `SingleData`, filtre `All`. Önceki denemelerde farklı seçimler kullanıldı. Güncel değer için [AppConfig.json](../codes/inputs/configs/appConfig/AppConfig.json) içindeki `AppSettings.ReadData.ReadMode` alanına bak.

## Okuma akışı

[Program.cs](../codes/AlgoTrade.Console/Program.cs) içinde `LoadConfig()` ile alınan `AppConfig`, `new AlgoTrader(appConfig)` çağrısına verilir. Her modun kendi filtreleri vardır.

| ReadMode | Ayar grubu | Dosya seçimi | Son testte okunan CSV |
| --- | --- | --- | --- |
| SingleData | ReadSingleData | StockDataFile tam yolu, tarama yok | 1 |
| SingleSymbolSinglePeriod | ReadSingleData | VIP-X030-T ve 05, CsvFilesDir altında arama | 1 |
| SingleSymbolMultiPeriod | ReadMultipleData | THYAO, 12 periyot | 12 |
| MultiSymbolSinglePeriod | ReadMultipleData | 3 sembol, 05 | 3 |
| MultiSymbolMultiPeriod | ReadMultipleData | 3 sembol, 12 periyot | 36 |

- İlk iki mod `RunSingleData()` kullanır. [GetSingleDataSettings()](../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs) tam yol ayarlarını döndürür veya `ScanFiles()` ile dosyayı bulup `ForFile()` çağırır. İki durumda da `ReadSingleData(ReadDataSettings settings)` hazır dosya yolu ve filtreler alır.
- Diğer üç mod `RunMultipleData()` kullanır. `GetData()` aktif veriye, `GetData(sembol, periyot)` saklanan seriye erişir. Gereksiz liste kopyaları oluşturma. Her iki akışta da `finally` içinde `ClearAllData()` çağrılır.

## Doğrulama ve açık işler

- Son derlemede hata veya uyarı yoktu. Geçici kopyada beş mod da çıkış kodu 0 ile tamamlandı. Ayrı filtre denemesinde VIP-X030-T için FirstN ile 17, THYAO için LastN ile 23 bar okundu. Bunlar test değerleridir.
- Son kontrolde HEAD `2f664a5` idi. Console, Core, WinForms, JSON ve tasarım belgesinde commit edilmemiş değişiklikler vardı. Yeni oturumda `git status --short` ve `git diff` ile güncel durumu incele. Kullanıcının değişikliklerini koru. Commit kullanıcıya ait.
- `SingleTrader` henüz oluşturulmadı. Arayüzü kararlaştırılmadı. Hizalı log sütunları [yapılacaklar listesinde](design/TODO.md). Kullanıcı istemeden bu işlere başlama.
