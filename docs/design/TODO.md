# Yapılacaklar

## Loglama

- [ ] Logları sabit genişlikli, hizalı sütunlar halinde göster.

Alanları `;` ile ayır. Sırasıyla zaman, log seviyesi, thread ID, satır numarası, `Sınıf::Metot` ve mesaj yer alsın. Satır numarasını soldan sıfırla doldurarak en az beş hane göster. Dosya adını gösterme. Mesajlar aynı sütundan başlasın.

```text
19:45:12.123; INFO ; 01; 00025; Program::Main       ; Program started.
19:45:12.125; INFO ; 03; 00048; AlgoTrader::Run     ; Trading started.
19:45:12.130; ERROR; 05; 00152; DataReader::Read    ; File not found.
```

Örnekteki sütun genişlikleri geçici. Kesin genişlikleri uygulama aşamasında belirleyeceğiz.

## İşlem zamanı

- [x] TradeParamsConfig.json içinde NextBarOpen seçildi. TraderValidator girişten önceki barın sinyalini, giriş ve çıkış fiyatlarını ve otomatik çıkışın zamanını kontrol eder.

## Piyasa desteği

- [x] Miktar, çarpan, birim komisyon, FX ve kripto para birimi ve oransal ücret piyasa profillerine taşındı.
- [ ] XAUUSD verisi ve sözleşme koşulları sağlandığında FX koşumunu doğrula.
- [ ] ABD borsası desteği.
