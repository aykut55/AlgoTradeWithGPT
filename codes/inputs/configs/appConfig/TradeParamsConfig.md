# TradeParamsConfig.json ayarları

## Genel mod

Signals.GeneralModeIndex kök profilde 0 değerindedir. Türetilen profiller bu ayarı devralır. AppConfig.json içindeki TradeParamsConfig.Args.Signals.GeneralModeIndex ile değiştirilebilir. CSX stratejisi generalModeIndex üzerinden okur. Sayının anlamını strateji belirler ve motor bu değere göre kendiliğinden işlem yapmaz. Optimizasyonda aynı alan FixedTradeParams veya TradeParams içinde Signals.GeneralModeIndex adıyla seçilebilir.

## Profil seçimi

AppConfig.json içinde AppSettings → TradeParamsConfig → Id değerini değiştir. Name açıklama içindir. BaseId üst profilin Id değeridir. 1 numaralı profil 0’dan, 2 ve 4 numaralı profiller 1’den, 3 numaralı profil 2’den türetilir.

- Ortak değerleri 0 numaralı profilin Params.Default bölümünde düzenle.
- Türetilmiş profilde yalnızca farklı değerleri Overrides içine yaz. Örneğin 2 numaralı profilin Overrides.TakeProfit.Value alanı sadece kâr al eşiğini değiştirir.
- Kök profilin Params.Overrides dizisi sembol gruplarını içerir. Türetilmiş profilde SymbolOverrides yazılmazsa bu liste üst profilden gelir. Yeni bir liste tamamını değiştirir. Boş liste [] sembol istisnalarını kaldırır. 1 numaralı profil bu nedenle boş liste kullanır.
- Önce ortak değerler ve profil farkları, sonra sembol ayarları, en son AppConfig.json içindeki TradeParamsConfig.Args uygulanır.

| Id | Name | Davranış |
|---|---|---|
| 0 | Default | Mevcut sembol izinleri ve strateji ayarları korunur. |
| 1 | OnlyBuySell | Yalnızca EMA kesişimiyle Al ve Sat. Ters sinyal pozisyonu değiştirir. |
| 2 | BuySellWithTP | Al ve Sat yanında brüt %5 kâr al. Zarar kes kapalı. |
| 3 | BuySellWithTP_SL | Al ve Sat yanında brüt %5 kâr al, %2 zarar kes. Kapanışta kontrol, sonraki açılışta işlem. |
| 4 | BuySellWithFilters | Hafta içi 09.30 dahil, 18.00 hariç. 18.00 seans kapanışı. Kâr al ve zarar kes kapalı. |

1–4 numaralı profillerde iki yön de açık, EMA kaynaklı Flat ve Skip kapalıdır. 4 numaralı profilde FlatModeIndex −1 EMA çıkışını kapatır. FlatEnabled açık kaldığı için filtreler pozisyon kapatabilir.

## Long işlemini nasıl kapatırım?

Yeni Long pozisyon açılmasını engellemek için **EnableLong = false** yap. Sadece stratejinin Al sinyalini elemek istiyorsan **Signals.BuyEnabled = false** yap.

| Ayar veya değişken | true ne demek? |
|---|---|
| EnableLong | Motor yeni Long pozisyona izin verir. |
| Signals.BuyEnabled | Strateji hesapladığı Al sinyalini kullanabilir. |
| Run içindeki longBlocked | Bu barda Al koşulu oluştu ve motor Long girişini yasaklıyor. |

EnableLong false ise motor Long girişini engeller. LongFilterModeIndex 0 ise strateji de Al adayını eler ve açık Short pozisyonu Flat iznine göre kapatabilir. Short için EnableShort ve ShortFilterModeIndex aynı şekilde çalışır. İndeks −1 olursa strateji kontrolü atlanır, motorun yön yasağı korunur.

## Sinyal ve filtre ayarları

TradeParams → SingleTrader → seçilen Id → Params → Default → Signals altında ortak ayarları bulabilirsin. Sembol gruplarını kök profilde Params → Overrides, türetilmiş profilde SymbolOverrides altında tanımla.

- **ModeIndex = 0** mevcut hesaplama yöntemini seçer. **−1** o strateji hesabını atlar.
- **Enabled = true** hesaplanan adayın veya filtre sonucunun kullanılmasına izin verir. **false** sonucu eler.
- **Buy / Sell** Al ve Sat adaylarını, **TakeProfit / StopLoss** kâr al ve zarar kes adaylarını, **Flat / Skip** pozisyon kapatma ve barı pas geçme adaylarını yönetir.
- **DayFilter / TimeFilter** sonuçlarının oluşması için TradeFilter bölümünde FilterDays / FilterTime açık olmalıdır.
- **SessionEndFilter** stratejinin seans sonu tepkisini yönetir. Motorun zorunlu kapanışını TradeFilter.CloseAtSessionEnd ve SessionEnd belirler.

Bu açıklamalar SimpleStrategy ve Strategy yönetim modu içindir. Merkezi çıkış ve filtre kuralları motor tarafından ayrıca uygulanır.
