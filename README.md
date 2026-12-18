# Makine Öğrenmesi Destekli Arıza Analizi ve Bakım Takip Sistemi

Nesne Tabanlı Programlama dersi için geliştirilen bireysel Windows Forms dönem projesi.

## Mevcut durum

2. gün çalışmasında SQLite bağlantısı ve dört ilişkili tablo eklendi. Ardından Application katmanı ve makine ekleme, listeleme, güncelleme, silme (CRUD) servisleri hazırlandı. Kontrol programı hem kayıtların kalıcılığını hem de 26 CRUD/iş kuralı kontrolünü doğruluyor.

WinForms ekranı hâlâ ilk günün bellekteki üç örnek makinesini gösteriyor; henüz veritabanına bağlı değil. Makine CRUD işlemleri servis üzerinden çalışıyor. Ölçüm/bakım servisleri, model eğitimi ve ekran entegrasyonu sonraki adımlar.

## Gereksinimler

- .NET 10 SDK. `global.json`, kurulu .NET 10 SDK'larından uygun olanı seçer.
- Visual Studio 2026 ve .NET masaüstü geliştirme iş yükü: son masaüstü uygulaması için.
- DevExpress WinForms 26.1.5 ve uygun kullanım hakkı: DevExpress ekranları için.

Veritabanı kontrol projesi DevExpress'e bağlı değildir.

## 2. gün: Veritabanı kontrolünü çalıştırma

Proje klasöründe:

```powershell
dotnet restore tools/ArizaBakimTakip.KurulumKontrolu --configfile NuGet.Config
dotnet run --project tools/ArizaBakimTakip.KurulumKontrolu
```

Alternatif olarak `ArizaBakimTakip.sln` dosyasını Visual Studio'da açıp `ArizaBakimTakip.KurulumKontrolu` projesini başlangıç projesi seçin ve Ctrl+F5 ile çalıştırın.

Kontrol programı çalışma klasöründe `artifacts` altında bir SQLite dosyası kullanır; tam yolu ekrana yazar. İlk çalıştırmada örnek kayıt ekler, sonraki çalıştırmalarda aynı kaydı geri okur. Makine CRUD kontrolleri her çalıştırmada `artifacts/crud-kontrol` altında ayrı bir deneme dosyası oluşturur; önceki deneme kayıtlarını silmez.

İlk bağlantı kontrolünde farklı bir dosya kullanmak için:

```powershell
dotnet run --project tools/ArizaBakimTakip.KurulumKontrolu -- artifacts/deneme/baska-kontrol.db
```

## Proje yapısı

```text
src/
  ArizaBakimTakip.Domain/          Makine, Olcum, BakimKaydi, AnalizSonucu
  ArizaBakimTakip.Application/     Makine servisi, arayüzler ve iş kuralları
  ArizaBakimTakip.Infrastructure/  EF Core, SQLite ve MakineDeposu
  ArizaBakimTakip.WinForms/        İlk DevExpress ekranı
tools/
  ArizaBakimTakip.KurulumKontrolu/ Bağlantı ve makine CRUD kontrolleri
docs/
  GUN2.md                        İlk aşama: sınıflar ve ilişkiler
  GUN2_IS_MANTIGI.md              İkinci aşama: makine CRUD ve servisler
  Calisma_Rehberi.html            Tarayıcıda açılan kısa mimari rehber
  ILERLEME.md                     Tamamlanan işler ve doğrulamalar
```

Application, `IMakineDeposu` arayüzüne bağımlıdır. Infrastructure içindeki `MakineDeposu` bu arayüzü EF Core ile uygular. Kontrol programı bu parçaları birleştirir; WinForms bağlantısı henüz yapılmadı.

## Veritabanı

- Bir makinenin birden fazla ölçümü ve bakım kaydı olabilir.
- Bir ölçümün birden fazla analiz sonucu olabilir.
- Makine kodu benzersizdir. Baş/son boşluklar temizlenir; mevcut SQLite karşılaştırmasında büyük/küçük harf farklı kod sayılır.
- İlişkili kayıtları olan üst kayıt doğrudan silinemez.
- Bu ilk denemede şema `EnsureCreated` ile oluşturulur; mevcut dosyanın şema değişikliklerini otomatik uygulamaz.

`NuGet.Config` yalnızca NuGet.org kaynağını kullanır; makineye özel DevExpress kurulum yolu içermez. Paketler `.packages` altında tutulur. Paketler, veritabanları, kişisel ayarlar ve lisans dosyaları Git'e eklenmez.

## Akademik çalışma notu

Kod taslağı, açıklama ve hata incelemesinde yapay zekâ yardımından yararlanılmaktadır. Kullanılan yardım ve veri kaynakları raporda belirtilecektir. Her aşama çalıştırılıp anlaşıldıktan sonra gerçek ilerlemeyi yansıtan commitlerle kaydedilecektir.

## Kaynaklar

- EF Core SQLite: https://learn.microsoft.com/ef/core/providers/sqlite/
- İlk şema oluşturma: https://learn.microsoft.com/ef/core/managing-schemas/ensure-created
- DevExpress tasarım desteği: https://docs.devexpress.com/WindowsForms/405090/net-net-core-support/create-net-app-with-design-time-support
