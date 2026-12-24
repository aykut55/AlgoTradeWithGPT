# StrategyConfig.json ayarları

[AppConfig.json](AppConfig.json) içindeki `StrategyConfig.Id` ile [StrategyConfig.json](StrategyConfig.json) dosyasının `Strategies` listesinden bir strateji seç. `File` çalıştırılacak CSX dosyasını, `Args` başlangıç parametrelerini belirtir.

## Ortak değerler ve stratejiye özel ayarlar

Ayarlar şu sırayla okunur. Sonraki katman yalnızca yazılan alanları değiştirir.

1. StrategyConfig.json içindeki `Default.Args` iki stratejiye de uygulanır.
2. Seçilen stratejinin `Args` alanı kendi parametrelerini ekler.
3. Aynı stratejinin `Overrides` alanı ortak veya yerel değerleri değiştirir.
4. AppConfig.json içindeki `AppSettings.StrategyConfig.Args` tek koşum için son sözü söyler.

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
