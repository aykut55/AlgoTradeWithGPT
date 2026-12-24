# StrategyConfig.json ayarları

[AppConfig.json](AppConfig.json) içindeki `StrategyConfig.Id` ile [StrategyConfig.json](StrategyConfig.json) dosyasının `Strategies` listesinden bir strateji seç. `File` çalıştırılacak CSX dosyasını, `Args` başlangıç parametrelerini belirtir.

## SimpleStrategy

| Alan | Kullanımı |
|---|---|
| `MaType` | Ortak ortalama türü. Seçenekler `EMA`, `SMA` ve `WMA`. |
| `FastMaType`, `SlowMaType` | İki ortalama için türü ayrı ayrı belirler. Yazılmazsa `MaType` kullanılır. |
| `FastEmaPeriod`, `SlowEmaPeriod` | Hızlı ve yavaş ortalama periyotları. |
| `FirstSignalBarIndex` | Sinyal değerlendirmesinin başlayabileceği ilk bar indeksi. |

## SuperTrendStrategy

`Period` gösterge periyodunu, `Multiplier` çarpanı belirler.

Tek koşum için parametre değiştirmek istersen `AppConfig.json` içindeki `StrategyConfig.Args` alanına yalnızca farklı değerleri yaz. İşlem izinleri ve çıkış kuralları için [TradeParamsConfig](TradeParamsConfig.md) rehberine bak.
