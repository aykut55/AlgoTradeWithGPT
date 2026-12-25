# StrategyConfig.json ayarları

[AppConfig.json](AppConfig.json) içindeki `StrategyConfig.Id` ile [StrategyConfig.json](StrategyConfig.json) dosyasının `Strategies` listesinden bir strateji seç. `File` çalıştırılacak CSX dosyasını, `Args` başlangıç parametrelerini belirtir.

## Parametre sürümünü seçme

AppConfig.json içinde `AppSettings.StrategyConfig` bölümünü şöyle ayarla.

```json
"StrategyConfig": {
  "File": "StrategyConfig.json",
  "Id": "SimpleSuperTrendStrategy",
  "Version": "v1",
  "Args": {}
}
```

`Id` betiği, `Version` o betiğin parametrelerini seçer. CSX içindeki `Version` kodun sürümüdür. Her stratejinin `v1` profili mevcut ayarları korur. Diğer 33 stratejide `v2` tek parametre değiştirir. Örneğin SimpleRSIStrategy için Period 14 yerine 21 olur.

| SimpleSuperTrendStrategy | Değişiklik |
|---|---|
| v1 | Mevcut ayarlar |
| v2 | Kâr al 5500 |
| v3 | Zarar kes -5500 |
| v4 | Kâr al 5500 ve zarar kes -5500 |
| v5 | Kâr al %3 |
| v6 | Zarar kes %-2 |
| v7 | Kâr al %3 ve zarar kes %-2 |
| v100 | BuyModeIndex ve SellModeIndex 1 |

Çıkış yönetimi Strategy olduğunda v2–v7 ilgili sinyali ve çıkış kuralını OnlyBuySell profilinde de açar. Diğer kurallar devralınır. Tutar modu 5, yüzde modu 6 kullanır. Central yönetiminde merkezi çıkış ayarları korunur.

Yeni bir sürüm için aynı stratejinin `Versions` listesine benzersiz bir `Id`, isteğe bağlı bir `Name` ve yalnızca farkları içeren bir `Overrides` nesnesi ekle. Sürüm adları büyük ve küçük harfe duyarsızdır. `Version` belirtilmezse liste varsa v1 seçilir. Liste ve seçim yoksa eski ayarlar geçerlidir. Bilinmeyen veya tekrarlanan sürüm kimliği yüklemeyi durdurur.

## Ortak değerler ve stratejiye özel ayarlar

Ayarlar şu sırayla okunur. Sonraki katman yalnızca yazılan alanları değiştirir.

1. StrategyConfig.json içindeki `Default.Args` tüm stratejilere uygulanır.
2. Seçilen stratejinin `Args` alanı kendi parametrelerini ekler.
3. Aynı stratejinin `Overrides` alanı ortak veya yerel değerleri değiştirir.
4. Seçilen sürümün `Overrides` alanı uygulanır.
5. AppConfig.json içindeki `AppSettings.StrategyConfig.Args` tek koşum için son sözü söyler.

Nesneler alan bazında birleştirilir. Diziler bütünüyle değiştirilir. `Default` ve `Overrides` bulunmayan eski strateji dosyaları da okunur.

### Örnek

Yalnızca SimpleStrategy için aşağıdaki nesneyi o stratejinin `Overrides` alanına yazabilirsin.

```json
{
  "StopLossPricePercent": -1.5,
  "TradeFilter": {
    "FilterDays": true,
    "Days": ["Monday", "Wednesday", "Friday"],
    "FilterTime": true,
    "Start": "10:00:00",
    "End": "17:30:00",
    "IncludeStart": true,
    "IncludeEnd": false
  }
}
```

Zarar kes yüzdesi 4 numaralı strateji yönteminde kullanılır. Yöntem seçimi TradeParamsConfig içindeki Signals bölümünde kalır. Mevcut profilin seans sonu ayarları korunur. Sadece kapanış saatini değiştirmek için `{"TradeFilter":{"End":"16:45:00"}}` yeterlidir. Saat kontrolünün çalışması için FilterTime açık olmalıdır.

### Gün, saat ve seans

Her sembol önce TradeParamsConfig profilinin çözümlenmiş TradeFilter değerlerini alır. Stratejinin birleştirilmiş TradeFilter alanları bu kopyanın üzerine uygulanır. Boş nesne tüm ayarları korur. Strateji filtresi hem Central hem Strategy yönetiminde aynı işlem ayarlarına yansır. Strategy yönetiminde DayFilterEnabled ve TimeFilterEnabled açık, ilgili indeksler 0 olmalıdır. CloseAtSessionEnd ve SessionEnd seans kapanışını yönetir. Gece yarısını geçen aralıkta sabah bölümü önceki işlem gününe aittir.

SimpleStrategy içindeki IsDayEnabled, StartDay ve StopDay takvim tarihlerini sınırlar. Days haftanın günlerini seçer. IsTimeEnabled, StartTime ve StopTime bar açılışındaki ek kontrolü yönetir. Bu aralıklar varsayılan olarak kapalıdır.

### Ortak çıkış ayarları

İki strateji de aşağıdaki son ekleri TakeProfit ve StopLoss ön ekleriyle kullanır. Örneğin TakeProfitAmountStepStart kâr al tutarının ilk kademesidir. Aşağıdaki sayılar varsayılan değerlerdir.

| Mod | Alanların son ekleri | Kâr al | Zarar kes |
|---|---|---|---|
| 0 | TradeParams çıkış kuralları | Profil | Profil |
| 1 | AmountStepStart, AmountStepEnd, AmountStepMultiplier | 5, 50, 1000 | −1, −10, 1000 |
| 2 | PercentStepStart, PercentStepEnd, PercentStepMultiplier | 2, 10, 0.01 | −2, −10, 0.01 |
| 3 | AmountCross | 2000 | −1000 |
| 4 | PricePercent | 2 | −1 |
| 5 | PnlAmount | 1000 | −500 |
| 6 | PnlPercent | 3 | −2 |

Kademelerin bitişi hariçtir. Çarpanlar pozitiftir. Yüzde kademesinde 0.01 bir yüzde puanıdır. Tek seviyede 2 değeri %2 anlamına gelir. Kâr al eşikleri pozitif, zarar kes eşikleri negatiftir. Eski KarAlFiyatSeviyesi, KarAlYuzdesi, ZararKesFiyatSeviyesi ve ZararKesYuzdesi adları da kabul edilir. Aynı katmanda iki ad varsa İngilizce ad önceliklidir.

## SimpleStrategy

| Alan | Kullanımı |
|---|---|
| `MaType` | Ortak ortalama türü. Seçenekler `EMA`, `SMA` ve `WMA`. |
| `FastMaType`, `SlowMaType` | İki ortalama için türü ayrı ayrı belirler. Yazılmazsa `MaType` kullanılır. |
| `FastEmaPeriod`, `SlowEmaPeriod` | Hızlı ve yavaş ortalama periyotları. |
| `FirstSignalBarIndex` | Sinyal değerlendirmesinin başlayabileceği ilk bar indeksi. |
| `PriceSource` | İki ortalamanın fiyat kaynağı. Varsayılan Close. |
| `BandThreshold` | Mod 4 uzaklık oranı. 0.01 değeri %1 anlamına gelir. |
| `RetestLookback` | Mod 5 için geriye bakılan bar sayısı. Varsayılan 10. |
| `ConfirmBars` | Mod 6 için kesişimden sonraki onay barı sayısı. Varsayılan 3. |
| `SlopeLookback` | Mod 7 için eğim karşılaştırma aralığı. Varsayılan 3. |

## SuperTrendStrategy

`Period` gösterge periyodunu, `Multiplier` çarpanı belirler.

Tek koşum için parametre değiştirmek istersen `AppConfig.json` içindeki `StrategyConfig.Args` alanına yalnızca farklı değerleri yaz. İşlem izinleri ve çıkış kuralları için [TradeParamsConfig](TradeParamsConfig.md) rehberine bak.

## Dönüştürülen stratejiler

AppConfig.json içindeki AppSettings.StrategyConfig.Id değerini seçmek istediğin profilin Id değeriyle değiştir. Örneğin SimpleRSIStrategy seçildiğinde [SimpleRSIStrategy.csx](../../scripts/strategies/simpleStrategies/SimpleRSIStrategy.csx) yüklenir. Aynı betiğin farklı ayarlarını stratejinin `Versions` listesine ekleyebilirsin.

### simpleStrategies

[Bu klasörde](../../scripts/strategies/simpleStrategies) 30 betik bulunur. Her dosyanın uzantısız adı profil kimliğidir. Mevcut SimpleStrategy varsayılan EMA 20/50 ile çalışır. Yeni SimpleMAStrategy, referanstaki SIMPLE 10/20 varsayılanlarını kullanır. SuperTrendStrategy yön değişimini izler. SimpleSuperTrendStrategy için 0 fiyat kırılımını, 1 yön değişimini seçer.

- 23 betikte BuyModeIndex ve SellModeIndex için 0–7 yöntemleri vardır. SimpleHHVLLVStrategy ayrıca 8, SimpleWaveTrendStrategy ise 0–5 yöntemlerini kullanır.
- SimpleComboStrategy için RuleModeIndex 0 iki MA, 1 üç MA ve RSI, 2 MACD ve SuperTrend kuralını seçer. SimpleComboStrategyRule001, Rule002 ve Rule003 bunların ayrı parametreli sürümleridir. Combo ailesinde 0 koşul sürdükçe, pozitif indeks ise koşul yeni oluştuğunda sinyal üretir.
- FirstSignalBarIndex, gösterge hazırlık süresinden sonra girişleri ayrıca geciktirebilir. İşlem pencereleri varsayılan olarak kapalıdır. Etkinleştirildiğinde varsayılan saatler 10:05–16:45, tetik saati 14:07 olur.
- Ana profilin Signals izinleri ve modları geçerlidir. Referanstaki kâr al ve zarar kes 0–5 yöntemleri burada 1–6 ile seçilir. 0 mevcut TradeParams yöntemini korur. −1 ilgili yönü veya yöntemi kapatır.

### customStrategies

| Profil | Davranış |
|---|---|
| [Strategy001_BarAcilisi](../../scripts/strategies/customStrategies/Strategy001_BarAcilisi.csx) | 0 gün açılışına göre konum, 1 kesişim, 2 günün NthBar barında kesişim, 3 tetik saatindeki açılışla kesişim. 4 boş, 5 bar uçları, 6 açılış boşluğu, 7 saat penceresindeki konum. 3 için IsTriggerTimeEnabled açık olmalıdır. Referansta ADX filtresi yorumdadır. |
| [Strategy002_MaDamar](../../scripts/strategies/customStrategies/Strategy002_MaDamar.csx) | SignalModeIndex varsayılan 2 ile hızlı ve yavaş MA konumunu izler. −1 seçilirse iki yön ayrı mod kullanır. FirstEntryModeIndex 0 doğrudan, 1 aynı gün yön değişimi, 2 tetik ortalaması kesişimidir. GunSonuKapat ve IslemPenceresi isteğe bağlıdır. |
| [Strategy003_SaatReferansi](../../scripts/strategies/customStrategies/Strategy003_SaatReferansi.csx) | ReferansSaat barındaki fiyatı gün boyunca saklar. İlgili saat yoksa o gün giriş üretmez. Varsayılan işlem aralığı 10:00 dahil, 18:00 hariçtir. |
| [Strategy004_MAStrategy](../../scripts/strategies/customStrategies/Strategy004_MAStrategy.csx) | Fiyat ve dört ortalamanın dizilimini, ConfirmBars süresini ve iki yüzde eşiğini denetler. |

MaDamar ve SaatReferansi için pozitif TakeProfitTL, Strategy yönetiminde genel kâr hedefinin yerini alır. TakeProfit.Enabled, Signals.TakeProfitEnabled ve sıfır veya pozitif TakeProfitModeIndex gereklidir. Eşik hesabında iki tarafın komisyonu dikkate alınır. Sinyalin sonraki barda gerçekleşmesi durumunda net sonuç değişebilir. Pencere sonunda Flat için Signals.FlatEnabled açık olmalıdır.
