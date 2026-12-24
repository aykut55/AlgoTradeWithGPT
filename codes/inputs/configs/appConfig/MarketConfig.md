# MarketConfig.json ayarları

[AppConfig.json](AppConfig.json) içinde `MarketConfig.Id` değeri `Auto` olduğunda program sembole göre piyasa profilini seçer. [MarketConfig.json](MarketConfig.json) içindeki gruplar `Viop`, `Bist`, `Fx`, `Crypto`, `Opsiyon` ve `Varant` olarak ayrılır.

## Default ve Overrides

Önce piyasanın `Default` değerleri alınır. Sembol bir `Overrides` kaydının `Symbols` listesinde yer alıyorsa yalnızca o kayıtta belirtilen alanlar değişir. Aynı değerleri paylaşan sembolleri tek listede toplayabilirsin.

Örneğin `Viop → ViopEndex` altında `VIP-X030-T` için `ContractCount` ve `ContractMultiplier` ayrı tanımlanır. `CommissionPerContract` yazılmadığı için varsayılan kontrat başı ücret korunur.

| İşlem birimi | Miktar | Komisyon |
|---|---|---|
| Kontrat | `ContractCount` | `CommissionPerContract` |
| Hisse | `ShareCount` | `CommissionPerShare` |
| Lot | `LotCount` | İlgili profilin lot başı ücreti |

Kontrat ve hisse adedini tam sayı gir. Lot miktarı piyasanın izin verdiği adımla kesirli olabilir. Koşum başındaki **Resolved Symbol** bölümünden seçilen piyasayı, miktarı, çarpanı ve ücreti kontrol et.
