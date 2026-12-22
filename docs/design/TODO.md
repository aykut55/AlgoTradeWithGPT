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

- [ ] Mimari, grafik ve hesaplama kontrolleri tamamlandığında [AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içindeki `AppSettings.TradeParams.ExecutionMode` değerini `CurrentBarClose` yerine yeniden `NextBarOpen` olarak ayarla. Sinyalin üretildiği barı ve işlemin sonraki barın açılışında gerçekleştiğini doğrula.

## Piyasa desteği

- [ ] BIST, VİOP, Forex ve Crypto için miktar birimini, çarpanı ve komisyon hesabını piyasa ve enstrümana göre ayır. ABD borsası daha sonra eklenecek. Para birimini ve masrafları profil bazında tanımla.
