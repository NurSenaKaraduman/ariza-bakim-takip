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

ML.NET model eğitimi, değerlendirme ve ölçümden analiz sonucu üretme akışı.

DevExpress ekranlarının veritabanına bağlanması ve model eğitimi henüz yapılmadı. DevExpress kullanım koşulları ayrı olarak netleştirilecek. GitHub deposu şu anda herkese açık.
