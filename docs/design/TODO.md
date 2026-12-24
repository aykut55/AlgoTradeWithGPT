# Yapılacaklar

## Kaldığımız yer — 23.12.2026

24.12.2026 güncellemesi. Grafikten SingleTrader koşumu eklendi. Sabit lot yeterli. Pozisyon artırma (pyramiding) ve parçalı kapatma ileride değerlendirilebilir. Sermaye ve teminat kontrolü ile risk bazlı miktar için karar verilmedi.

## Grafikten stratejiyi yeniden çalıştırma

- [x] Strateji Göstergeleri başlığına Çalıştır düğmesi ekle. Tür ve periyot değişikliği önizleme olarak kalsın. Koşumu yalnızca düğme başlatsın.
- [x] Hızlı ve yavaş türleri FastMaType ve SlowMaType ile ayrı aktar.
- [x] IsValidParameterCombination ile doğrula. Geçersiz seçimde nedeni göster ve önceki sonuçları koru.
- [x] Bellekteki verilerle SingleTrader'ı yeniden başlat. Sinyalleri, istatistikleri, performansı, metrikleri ve grafik panellerini güncelle. Yakınlaştırmayı, görünür aralığı ve panel düzenini koru. Açıkça kaydetme istenmedikçe JSON dosyalarını değiştirme.
- [x] SimpleStrategy parametre menüsünü aynı çalıştırma akışına bağla. İki ortalama ve ilk sinyal barı destekleniyor.
- [ ] Farklı stratejiler eklendiğinde parametre alanlarını stratejinin kendi tanımından üret.
- [ ] İleride önceki koşumla yeni sonuçları yan yana karşılaştırmayı değerlendir.

## SingleTrader

Ertelendi. Mevcut SteppedExit koruma seviyesini ilerletir. Parçalı kapatma ve pozisyon artırma aktif kapsamda değil.
- [ ] SingleTrader kodunu ve işlem yaşam döngüsünü birlikte ayrıntılı incele.

FX ve kripto işleri [Piyasa desteği](#piyasa-desteği), log biçimi [Loglama](#loglama) bölümünde izlenir.

## MultipleTrader

Ortak portföy aşamasında sermaye ve VİOP teminat kontrolü değerlendirilebilir. Sentetik veri kullanılmayacak.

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

- [ ] SingleTrader liste raporlarının yazımını hızlandır. VIP-X030-T 01 verisinde (2.040.966 bar) özellikle `SingleTraderLists.txt` için yazım süresini ve dosya boyutunu ölç. İçeriği ve sütun hizalarını koruyarak sonraki periyotların rapor kuyruğunda bekleme süresini azalt. Önceki ve sonraki süreleri karşılaştır.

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
- [x] Gerçek KIYM GLD ve SLV 05 verilerinde FxMetal, 0,01 sabit lot ve sıfır komisyon ile tüm işlemler doğrulandı.
- [x] GLD için kullanıcı örneğine göre çarpan 100 olarak ayarlandı. 0,01 lot ve 10 USD fiyat artışı Long için +10 USD, Short için -10 USD olarak doğrulandı.
- [x] FxMetal XAGUSD ve SLV çarpanını iki kullanıcı örneğine göre 5000 olarak ayarla. 0,01 lot ve 0,026 USD düşüş masrafsız Short işlemde +1,30 USD verir.
- [ ] FX için spread ve swap maliyetlerini ekle.
- [ ] Kripto için fonlama (funding) maliyetlerini ekle.
- [ ] Para birimleri arasında kur dönüşümü ekle.
- [ ] ABD borsası desteği.
