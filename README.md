# Makine Öğrenmesi Destekli Arıza Analizi ve Bakım Takip Sistemi

Nesne Tabanlı Programlama dersi için geliştirilen bireysel Windows Forms dönem projesi.

## Amaç

Makine ve bakım kayıtlarını yönetmek, ölçümleri kaydetmek ve ML.NET ile eğitilen bir model üzerinden arıza durumunu sınıflandırmak.

## İlk günün kapsamı

- C# / .NET 10 Windows Forms uygulaması ve ayrı bir Domain projesi.
- DevExpress 26.1.5 GridControl, GridView, PanelControl, LabelControl ve SimpleButton kullanımı.
- İlk formda üç örnek makineyi listeleme, sütunlardan filtreleme ve örnekleri yenileme.
- Git sürüm kontrolü için başlangıç yapısı.

Bu aşamadaki kayıtlar yalnızca bellektedir. Veritabanı bağlantısı, gerçek kayıt işlemleri ve makine öğrenmesi henüz uygulanmamıştır. Örnek makine kayıtları eğitim verisi değildir.

9 Aralık 2026 kontrolünde çözüm derlenmiş ve ilk form çalıştırılmıştır. Bu bilgisayardaki DevExpress değerlendirme süresi 30 Ekim 2026'da dolmuştur; derleme DX1000 değerlendirme lisansı uyarısı verir. Güncel kontroller ve eksikler `docs/ILERLEME.md` dosyasındadır.

## Gereksinimler

- Visual Studio 2026 ve .NET masaüstü geliştirme iş yükü.
- .NET SDK 10.0.402 veya aynı özellik bandındaki daha yeni düzeltme sürümü.
- Kullanım hakkı geçerli DevExpress WinForms 26.1.5 kurulumu veya uygun değerlendirme lisansı.

## Çalıştırma

1. `ArizaBakimTakip.sln` dosyasını Visual Studio 2026 ile açın.
2. `ArizaBakimTakip.WinForms` projesini başlangıç projesi seçin.
3. NuGet paketlerinin geri yüklenmesini bekleyin ve F5'e basın.
4. Üç örnek makinenin tabloda göründüğünü kontrol edin.
5. Tasarım ekranı için `Forms/MainForm.cs` üzerinde **Tasarımcıyı Görüntüle** seçeneğini kullanın.

Komut satırından:

```powershell
dotnet restore ArizaBakimTakip.sln
dotnet build ArizaBakimTakip.sln --no-restore
dotnet run --project src/ArizaBakimTakip.WinForms --no-build
```

`NuGet.Config`, bu bilgisayardaki `C:\Program Files\DevExpress 26.1\Components\Offline Packages` klasörünü yerel paket yedeği olarak kullanır. Başka bilgisayarlarda klasör yolu kuruluma göre düzenlenmelidir. Lisanslı paketler ve lisans bilgileri GitHub'a eklenmez; yalnızca paket referansları paylaşılır. DevExpress tasarım desteği için resmi kurulum yaklaşımı: https://docs.devexpress.com/WindowsForms/405090/net-net-core-support/create-net-app-with-design-time-support

## Yapı

```text
src/
  ArizaBakimTakip.Domain/       Makine gibi temel sınıflar
  ArizaBakimTakip.WinForms/     Windows Forms ve DevExpress ekranları
docs/                          Kapsam, ilerleme ve kurulum kontrolü
```

İlerleyen aşamalarda iş mantığı ve veri erişimi ayrı projelere ayrılacaktır.

## Planlanan özellikler

- SQLite / Entity Framework Core ile ilişkili makine, ölçüm, bakım ve analiz tabloları.
- Kayıt ekleme, listeleme, güncelleme ve silme.
- ML.NET modeli eğitimi, ayrı test verisiyle değerlendirme ve uygulamadan tahmin.
- Girdi doğrulama, hata yönetimi, ilişkiler şeması ve OOP açıklamaları.
- Yazılı rapor ve canlı demo.

## Akademik çalışma notu

Yapay zekâ araçlarından taslak, kod yardımı ve hata incelemesinde yararlanılan kısımlar raporda açıklanacaktır. Kodun ve kullanılan yöntemlerin öğrenci tarafından anlaşılması, kaynakların belirtilmesi ve geliştirme sürecinin anlamlı commitlerle takip edilmesi esastır.
