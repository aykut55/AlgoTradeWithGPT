# Yapılacaklar

## Kaldığımız yer — 23.12.2026

Sonraki görüşmede ilk gündem SingleTrader içinde aynı yönde pozisyon artırma (pyramiding). Önce giriş kurallarını, miktar sınırlarını ve ortalama maliyet hesabını birlikte netleştir.

### Önerilen çalışma sırası

1. Pozisyon artırma
2. Parçalı çıkış
3. Sermaye ve teminat kontrolü
4. Risk bazlı pozisyon büyüklüğü
5. SingleTrader genel incelemesi
6. MultipleTrader

Bu sıra bir öneridir. Özellikle parçalı çıkış, teminat yönetimi ve Walk-Forward testlerinin kapsamı henüz kararlaştırılmadı. Ons altın verisi geldiğinde FX testi araya alınabilir. Sentetik veri kullanılmayacak.

## SingleTrader

- [ ] Aynı yönde pozisyon artırmayı (pyramiding) uygula.
- [ ] Kademeli pozisyon azaltma ve parçalı çıkışı değerlendir. Mevcut SteppedExit koruma seviyesini ilerletir.
- [ ] Sermaye yeterliliği ve VİOP teminat kontrolünü değerlendir.
- [ ] StopLoss mesafesine ve işlem başına risk bütçesine göre pozisyon büyüklüğü hesapla.
- [ ] SingleTrader kodunu ve işlem yaşam döngüsünü birlikte ayrıntılı incele.

FX ve kripto işleri [Piyasa desteği](#piyasa-desteği), log biçimi [Loglama](#loglama) bölümünde izlenir.

## MultipleTrader

- [ ] Mevcut sınıf iskeletini tamamla.
- [ ] Birden çok sembol ve periyotta trader çalıştır.
- [ ] Her trader için bağımsız strateji ve parametre seçimini destekle.
- [ ] Ortak portföy ve sermaye yönetimini ekle.
- [ ] Paralel çalışma desteği ekle.
- [ ] Portföy düzeyinde performans ve risk metriklerini hesapla.
- [ ] Sonuçları grafikle bütünleştir.

## Optimizasyon

- [ ] SingleTraderOptimizer geliştir.
- [ ] MultipleTraderOptimizer geliştir.
- [ ] Parametre kombinasyonlarını yönet.
- [ ] Paralel optimizasyon desteği ekle.
- [ ] Sonuçları sırala ve raporla.
- [ ] Walk-Forward ve örneklem dışı (Out-of-Sample) testleri değerlendir.

## Yapay zekâ entegrasyonu

- [ ] Strateji üretimi
- [ ] Konfigürasyon yönetimi
- [ ] Otomatik backtest ve optimizasyon
- [ ] Sonuçların değerlendirilmesi
- [ ] Yapay zekâ ajanlarıyla çalışma akışı

## Teknik takip

- [x] Önceki değişiklikler `616f65e` commit’iyle kaydedildi.
- [ ] Gerçek verilerle yapılan regresyon testlerini kalıcı ve tekrarlanabilir hale getir.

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
- [x] EURUSD / 05 gerçek CSV’siyle 0,01 lot, sıfır komisyon ve NextBarOpen koşumu doğrulandı. Geçici kopyada 1 ve 100.000 çarpan denendi. İki koşumda da 537.548 bar işlendi ve 3.819 işlem kapandı.
- [ ] EURUSD CSV dışa aktarımında fiyat hassasiyetini kontrol et. Mevcut 05 dosyasında fiyatlar iki ondalık basamakla sınırlı. Kaynak hassasiyetini koruyan veriyle testi tekrarla ve sözleşme çarpanını doğrula.
- [ ] XAUUSD verisi ve sözleşme koşulları sağlandığında FX koşumunu doğrula.
- [ ] FX için spread ve swap maliyetlerini ekle.
- [ ] Kripto için fonlama (funding) maliyetlerini ekle.
- [ ] Para birimleri arasında kur dönüşümü ekle.
- [ ] ABD borsası desteği.
