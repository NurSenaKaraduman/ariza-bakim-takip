# İlerleme

## 1. Gün: Başlangıç ekranı

- Domain ve WinForms projeleri oluşturuldu.
- Makine sınıfı ve DevExpress tablosunda üç örnek kayıt hazırlandı.
- Örnekleri yenileme düğmesi çalıştırıldı.
- Veritabanı ve model bu aşamada yoktu.

## 2. Gün: Sınıflar ve SQLite

- Makine, Olcum, BakimKaydi ve AnalizSonucu sınıfları hazırlandı.
- Infrastructure projesi, EF Core SQLite bağlantısı ve tablo ilişkileri eklendi.
- Tekrarlanan makine kodu ve geçersiz yabancı anahtarlar veritabanında engellendi.
- NuGet ayarlarından bilgisayara özel kurulum yolu çıkarıldı.
- .NET SDK seçimi, .NET 10 özellik bantlarını destekleyecek şekilde düzenlendi.
- Bağlantı kontrolü için ayrı bir konsol projesi eklendi.

### Kontrol sonuçları: 18 Aralık 2026

- Domain, Infrastructure ve kontrol projesi derlendi: 0 hata, 0 uyarı.
- Dört tablo oluşturuldu.
- Bir örnek makine, bir ölçüm ve bir bakım kaydı kaydedilip yeni bağlantıyla okundu.
- Kontrol programı ikinci kez çalıştırıldı; kayıtlar yeniden eklenmeden okundu.
- Veritabanı bütünlük kontrolü başarılı.
- Üç yabancı anahtar, benzersiz makine kodu ve bağlı kayıtları olan makinenin silinememesi doğrulandı.
- Analiz tablosunun kayıt/okuma denemesi yalnızca bellekteki test kopyasında yapıldı. Asıl deneme dosyasında analiz sayısı 0; henüz model çalışmıyor.

### 2. Gün, ikinci aşama: Makine CRUD ve iş kuralları

- Application projesi eklendi; yalnızca Domain projesine bağımlı.
- IMakineServisi ve IMakineDeposu arayüzleri, MakineServisi ve MakineDeposu uygulamaları eklendi.
- Makine ekleme, kod sırasıyla listeleme, kimlikle getirme, güncelleme ve silme çalışıyor.
- BilgileriGuncelle metodu, bütün girdiler geçerliyse nesnenin alanlarını birlikte değiştiriyor.
- Tekrarlanan kod, bulunamayan kayıt ve bağlı kaydı olan makinenin silinmesi açıklamalı hatalarla karşılanıyor.
- Veritabanının unique/FK korumasından gelen beklenen hatalar da anlaşılır mesajlara çevriliyor.
- Domain, Application, Infrastructure ve kontrol projesi derlendi: 0 hata, 0 uyarı.
- Gerçek SQLite deneme dosyasında 26 CRUD/iş kuralı kontrolü geçti. Denemeler her çalıştırmada ayrı bir dosya kullanıyor.
- Kısa HTML rehber mevcut mimariye göre güncellendi.

## 3. Gün: Ölçüm ve bakım servisleri — 20 Aralık 2026

- OlcumServisi ve BakimServisi; depo/servis arayüzleri ve EF Core uygulamaları eklendi.
- Ölçüm ekleme, getirme, makineye göre listeleme ve analizi yoksa silme çalışıyor.
- Ölçümler tarihsel kayıt olarak korunuyor; değer değiştirme metodu eklenmedi.
- Bakım ekleme, listeleme, güncelleme, tamamlanma durumunu değiştirme ve silme çalışıyor.
- Olmayan makineye kayıt, geçersiz ölçüm girdileri ve eksik bakım alanları reddediliyor.
- Bakım alanları birlikte doğrulanıyor; hatalı girişte nesne yarım değişmiyor.
- İlişkiler ve şema değiştirilmedi; yeni tablo veya paket eklenmedi.
- Domain, Application, Infrastructure ve kontrol projesi 0 hata, 0 uyarıyla derlendi.
- Önceki 26 makine kontrolü ve yeni 33 ölçüm/bakım kontrolü geçti.
- Analiz silme koruması yalnızca ayrı test dosyasında temsili bir AnalizSonucu ile denendi; bu model eğitimi veya gerçek tahmin değildir.

### Sıradaki adım

Bu aşamayı izleyen model eğitimi ve analiz akışı aşağıdaki ikinci aşamada tamamlandı.

DevExpress ekranlarının veritabanına bağlanması henüz yapılmadı. Model eğitimi aşağıdaki ikinci aşamada tamamlandı. DevExpress kullanım koşulları ayrı olarak netleştirilecek. GitHub deposu şu anda herkese açık.

## 3. Gün, ikinci aşama: ML.NET modeli ve analiz akışı

- Kullanıcının önceki ölçüm/bakım commit ve push işlemi doğrulandı: 0d09936.
- UCI AI4I 2020 CSV indirildi; 10.000 kayıt, 339 arızalı / 9.661 arızasız etiket doğrulandı. Kaynak/lisans notu eklendi.
- ML.NET ve FastTree 6.0.0 paketleri seçildi. Altı girdi, tabakalı %80/%20 ayrım ve seed 42 eğitim akışı yazıldı.
- ModelEgitimi konsol projesi tools bölümüne eklendi. Kullanıcı Ctrl+F5 ile çalıştırıp Enter’a basarak ilk eğitimi başlattı.
- AnalizServisi, IArizaTahmincisi ve AnalizDeposu ile ölçüm → model → SQLite yolu hazırlandı.
- İlk eğitim tamamlandı; model ZIP’i, JSON sürüm/sonuç raporu ve analiz kayıtlarının geri okunması doğrulandı.
- Doğruluk %98,40, precision %84,62, recall %64,71, F1 %73,33, ROC AUC 0.9670.
- Testte 44 doğru arıza, 24 kaçırılan arıza, 8 yanlış alarm ve 1924 doğru arızasız karar var.
- 10 örnekte kaydet/yükle sonrası karar ve skor aynı; iki ölçümde gerçek model → analiz → SQLite akışı başarılı.

### Kalan aşamalar

1. DevExpress ekranlarını servisler, SQLite ve eğitilmiş modele bağlamak.
2. Son kontroller, rapor/sunum hazırlığı ve teslim paketi.

## 20 Aralık 2026 — Makine ekranı entegrasyonu

- Yeni bilgisayarda .NET 10, Visual Studio 2026 ve DevExpress 26.1.5 ile önceki 26 + 33 servis kontrolü ve kayıtlı model analizi tekrar başarılı oldu. Model yeniden eğitilmedi.
- WinForms giriş noktası kalıcı kullanıcı veritabanını hazırlar ve mevcut `MakineServisi` ile `MakineDeposu` örneklerini birleştirir.
- Bellekteki örnek liste yerine servis üzerinden listeleme; ekleme, düzenleme, silme onayı ve yenileme eklendi. Ekleme ve düzenleme aynı `MakineDuzenlemeForm` sınıfını kullanır.
- Uygulama veritabanı `%LocalAppData%/ArizaBakimTakip/ariza-bakim.db`; konsol kontrol dosyaları ayrıdır.
- Canlı arayüzde CRUD, kalıcılık ve uyarı mesajlarının kullanıcı tarafından doğrulanması gerekiyor. Ölçüm, bakım ve tahmin ekranları henüz eklenmedi.
- DevExpress deneme anahtarı algılandı; DX1000 değerlendirme uyarısı sürüyor. Lisans anahtarı ve DevExpress derlenmiş paketleri repoya eklenmez.

### Ölçüm, analiz ve bakım ekranları

- `MainForm` üç DevExpress sekmesini birleştirir. `MakineKayitPaneli` ortak makine seçimi, tablo, yenileme ve hata yönetimini `OlcumPaneli` ile `BakimPaneli` için sağlar.
- Ölçüm ekleme, makineye göre listeleme ve analizi yoksa silme; seçilen ölçüm için kayıtlı modelle analiz ve geçmişin gösterilmesi eklendi. Ham skor yüzde olarak sunulmaz.
- Bakım ekleme, düzenleme, silme ve durum değiştirme arayüzden mevcut bakım servisini çağırır. Ortak `KayitGirisFormu` kayıt sırasında hata olursa formu kapatmaz.
- Model ZIP ve JSON dosyaları derleme çıktısına kopyalanır, ilk kullanımda yüklenir ve hash/sürüm denetimi yapılır. Eğitim işlemi yeniden çalışmadı.
- Tam çözüm derlendi: 0 hata, 1 DevExpress değerlendirme uyarısı. Model çıktı dosyasının SHA-256 değeri raporla aynı. 26 makine ve 33 ölçüm/bakım kontrolü ile kayıtlı modelden iki analiz yazma/okuma testi tekrar başarılı.
- Canlı temel senaryo kullanıcı tarafından çalıştırıldı: `CNC-001` makinesi, AI4I UDI 4762 ölçümü ve periyodik bakım kaydı eklendi. Model kararı **Arıza var**, ham skor **7,5017**, model sürümü `ai4i-fasttree-20261220124947`. Bakım tamamlandı durumu elle seçildi. Kullanıcı uygulamayı kapatıp yeniden açtığında kayıtların korunduğunu doğruladı; analiz ve bakım ekran görüntüleri incelendi.
- Durumu değiştir düğmesi ile tüm düzenleme/silme düğmelerinin canlı arayüz testi ayrı ayrı yapılmadı; ilgili servis kontrolleri başarılı. Rapor ve sunum daha sonra kullanıcının kendi bilgisayarında hazırlanacak.
