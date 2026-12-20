# Makine Öğrenmesi Destekli Arıza Analizi ve Bakım Takip Sistemi

Nesne Tabanlı Programlama dersi için geliştirilen bireysel Windows Forms dönem projesi.

## Mevcut durum

2. gün çalışmasında SQLite bağlantısı ve dört ilişkili tablo eklendi. Ardından Application katmanı ve makine ekleme, listeleme, güncelleme, silme (CRUD) servisleri hazırlandı. 3. gün çalışmasında ölçüm ve bakım servisleri de eklendi. Kontrol programı kalıcılığı, 26 makine kontrolünü ve 33 ölçüm/bakım kontrolünü doğruluyor.

WinForms uygulamasında makine yönetimi, ölçüm ve analiz, bakım kayıtları olmak üzere üç sekme bulunur. Makine CRUD, ölçüm ekleme/listeleme/silme, kayıtlı modelle analiz ve analiz geçmişi ile bakım CRUD ve tamamlanma durumu servis katmanına bağlandı. Analizi bulunan ölçümler ve bağlı kaydı bulunan makineler korunur. İlk model eğitimi kullanıcı tarafından başlatılıp tamamlandı; model kaydetme/yükleme ve analiz sonuçlarının SQLite'a yazılması doğrulandı. 20 Aralık 2026'da kullanıcı temel ekleme, analiz ve bakım senaryosunu uygulama üzerinden çalıştırdı; kayıtlar yeniden açılışta korundu. Ayrıntılı iş kuralı kontrolleri konsol testleriyle doğrulandı.

## Gereksinimler

- .NET 10 SDK. `global.json`, kurulu .NET 10 SDK'larından uygun olanı seçer.
- Visual Studio 2026 ve .NET masaüstü geliştirme iş yükü: son masaüstü uygulaması için.
- DevExpress WinForms 26.1.5 ve uygun kullanım hakkı: DevExpress ekranları için.

Veritabanı kontrol projesi DevExpress'e bağlı değildir.

## Masaüstü uygulamasını çalıştırma

`ArizaBakimTakip.sln` dosyasını açın, `ArizaBakimTakip.WinForms` projesini başlangıç projesi olarak seçin ve Ctrl+F5 ile çalıştırın. Uygulama ilk açılışta `%LocalAppData%/ArizaBakimTakip/ariza-bakim.db` dosyasında şemayı oluşturur; örnek makineleri otomatik eklemez. Kullanıcı kayıtları aynı Windows hesabında uygulama yeniden açıldığında aynı dosyadan okunur. Bu dosya konsol kontrol veritabanlarından ayrıdır ve Git'e eklenmez.

Eğitilmiş model ve JSON raporu derleme çıktısındaki `models` klasörüne kopyalanır. Model ilk analizde yüklenir ve bütünlüğü denetlenir; tekrar eğitim gerekmez. DevExpress paketlerinin kullanımı için geçerli lisans/deneme koşulları uygulanır; lisans anahtarı veya derlenmiş DevExpress kitaplıkları paylaşılmaz.

### Temel demo senaryosu

1. Makine yönetiminde `CNC-001`, `CNC Freze`, `Model A` bilgileriyle makine ekleyin, düzenleyin ve yenileyin.
2. Ölçüm ve analiz sekmesinden makineyi seçin ve aşağıdaki AI4I 2020 test örneğini girin. Ardından kaydı seçerek **Modelle analiz et** düğmesini kullanın.
3. Analiz geçmişinde model kararını, ham skoru ve model sürümünü kontrol edin. Ham skor güven yüzdesi değildir.
4. Bakım kayıtlarında makineyi seçin, bakım ekleyin, güncelleyin ve tamamlanma durumunu değiştirin.
5. Uygulamayı kapatıp açın; kayıtları ve analiz geçmişini yeniden görün. Bağlı kaydı olan makinenin veya analizi bulunan ölçümün silinemediğini doğrulayın.

AI4I 2020 veri kümesinden UDI 4762 test örneği (arıza etiketi 1): ürün tipi `H`, hava `303,7 K`, işlem `311,9 K`, devir `1332 rpm`, tork `52,7 Nm`, aşınma `66 dk`. İlk model kontrolünde karar arıza var, ham skor yaklaşık 7,5017 idi. Bu sentetik test örneği gerçek bir fabrikada performans garantisi değildir. Kaynak ve lisans: [data/README.md](data/README.md).

## Veritabanı ve servis kontrollerini çalıştırma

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
  ArizaBakimTakip.Application/     Makine, ölçüm, bakım ve analiz servisleri/arayüzleri
  ArizaBakimTakip.Infrastructure/  EF Core, SQLite ve veri erişim sınıfları
  ArizaBakimTakip.WinForms/        DevExpress makine, ölçüm/analiz ve bakım ekranları
tools/
  ArizaBakimTakip.KurulumKontrolu/ Bağlantı, makine, ölçüm ve bakım kontrolleri
  ArizaBakimTakip.ModelEgitimi/    Eğitim, değerlendirme ve analiz kaydı
docs/
  GUN2.md                        İlk aşama: sınıflar ve ilişkiler
  GUN2_IS_MANTIGI.md              İkinci aşama: makine CRUD ve servisler
  GUN3_OLCUM_BAKIM.md             Ölçüm ve bakım işlemleri
  Calisma_Rehberi.html            Tarayıcıda açılan kısa mimari rehber
  GUN3_MODEL.md                  Model eğitiminin nasıl başlatılacağı
  ILERLEME.md                     Tamamlanan işler ve doğrulamalar
```

Application, `IMakineDeposu` arayüzüne bağımlıdır. Infrastructure içindeki `MakineDeposu` bu arayüzü EF Core ile uygular. Kontrol programı ve WinForms giriş noktası bu parçaları birleştirir; `MainForm` makine işlemlerini doğrudan EF Core yerine `IMakineServisi` üzerinden çağırır.

Başarılı çalıştırmanın son satırı: **SONUÇ: SQLite, makine, ölçüm ve bakım kontrolleri başarılı.**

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

## ML.NET model eğitimi

Visual Studio'da **tools → ArizaBakimTakip.ModelEgitimi** projesini başlangıç projesi seçip **Ctrl+F5** ile açın. Veri sayısı ve eğitim/test ayrımı göründükten sonra **Enter** eğitim başlatır.

```powershell
dotnet run --project tools/ArizaBakimTakip.ModelEgitimi
```

Eğitim başarılı olursa `models/ariza-model.zip` ve `models/ariza-model.json` oluşur. JSON gerçek test metriklerini ve model sürümünü içerir. Aynı program daha sonra iki test ölçümünden analiz üretip ayrı SQLite dosyasına kaydeder. İlk eğitim 20 Aralık 2026’da tamamlandı. Doğruluk %98,40, precision %84,62, recall %64,71, F1 %73,33, ROC AUC 0.9670. 68 arızanın 44’ü yakalandı, 24’ü kaçırıldı. Ayrıntılar: [model sonuçları](docs/MODEL_SONUCLARI.md).

Yalnızca CSV ve veri ayrımını kontrol etmek için `-- --kontrol`; daha önce kaydedilmiş modelle analiz akışını yeniden denemek için `-- --analiz-kontrol` kullanılabilir. Bunlar yeniden eğitim yapmaz.

Veri kümesi: [AI4I 2020, UCI](https://doi.org/10.24432/C5HS5C), CC BY 4.0. 10.000 sentetik kayıt içerir; kaynak ve kullanım notu [data/README.md](data/README.md) içinde. Sadece altı ölçüm girdisi kullanılır; kimlikler, hedef ve arıza alt türleri Features'a alınmaz. Rastgele test sonucu gerçek fabrikanın gelecekteki arızalarını veya arızaya kalan süreyi doğrulamaz.
