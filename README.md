<div align="center">

# Makine Öğrenmesi Destekli<br>Arıza Analizi ve Bakım Takip Sistemi

**Makineyi tanımla · Ölçümü analiz et · Bakımı takip et**

C# · .NET 10 · Windows Forms · DevExpress · SQLite · ML.NET

</div>

Makine bilgilerini, çalışma ölçümlerini ve bakım geçmişini tek bir masaüstü uygulamada bir araya getirir. Kaydedilen ölçümler, yerel bir makine öğrenmesi modeliyle **arıza var / arıza yok** olarak sınıflandırılır; sonuçlar model sürümüyle birlikte saklanır.

Fırat Üniversitesi **Nesne Tabanlı Programlama** dersi kapsamında geliştirilen bireysel dönem projesidir.

[Özellikler](#özellikler) · [Kurulum](#kurulum-ve-çalıştırma) · [Mimari](#mimari-ve-oop) · [Model sonuçları](#makine-öğrenmesi) · [Belgeler](#belgeler)

## Özellikler

| Ekran | Yapılabilecek işlemler |
|---|---|
| **Makine yönetimi** | Makine ekleme, listeleme, düzenleme ve onayla silme; kod, ad ve model bilgilerini yönetme. |
| **Ölçüm ve analiz** | Seçilen makineye ölçüm ekleme, kayıtları filtreleme, kayıtlı modelle analiz ve analiz geçmişini görüntüleme. |
| **Bakım kayıtları** | Tarih ve açıklamayla bakım oluşturma, düzenleme, silme ve bekliyor/tamamlandı durumunu değiştirme. |

- Kayıtlar SQLite dosyasında tutulur; uygulama kapatılıp açıldığında korunur.
- Boş/geçersiz girdiler ve tekrarlanan makine kodları denetlenir; kullanıcıya açıklayıcı mesajlar gösterilir.
- Ölçümü veya bakımı olan makinelerin, analiz sonucu olan ölçümlerin silinmesi engellenir.
- Ölçümler geçmiş kayıt olarak korunur; yeni değerler için yeni ölçüm eklenir.
- Eğitilmiş model uygulamayla birlikte bulunur; analiz için yeniden eğitim veya bulut API çağrısı gerekmez.

### Form ve menü özellikleri

- **Ekranlar** menüsünden veya **Ctrl+1** (makine), **Ctrl+2** (ölçüm ve analiz), **Ctrl+3** (bakım) kısayollarından mevcut sekmeler seçilir. İşlem sırasında ekran geçişi engellenir.
- **Yardım → Hakkında** kenarlıksız pencereyi açar; `TransparencyKey` ile kartın dışı şeffaftır, kart opaktır. **Kapat** veya **Esc** ile kapanır.
- Makine tablosunda sağ tıkla **Düzenle**, **Sil** ve **Yenile** kullanılabilir. Boş alanda Düzenle/Sil pasiftir; silme onayı ve ilişkili kayıt koruması devam eder.

## Kurulum ve çalıştırma

### Gereksinimler

| Bileşen | Sürüm / açıklama |
|---|---|
| İşletim sistemi | Windows |
| Geliştirme ortamı | Visual Studio 2026 — **.NET masaüstü geliştirme** iş yükü |
| SDK | .NET 10 |
| Arayüz | DevExpress WinForms **26.1.5**, uygun lisans/deneme koşullarıyla |

EF Core ve ML.NET bağımlılıkları NuGet üzerinden geri yüklenir. SQLite için ayrı bir veritabanı sunucusu kurulmaz.

### Projeyi açma

```powershell
git clone --branch codex/initial-setup https://github.com/NurSenaKaraduman/ariza-bakim-takip.git
cd ariza-bakim-takip
dotnet restore ArizaBakimTakip.sln --configfile NuGet.Config
```

1. Visual Studio’da **ArizaBakimTakip.sln** dosyasını açın.
2. **ArizaBakimTakip.WinForms** projesine sağ tıklayıp **Başlangıç Projesi Olarak Ayarla** seçin.
3. **Ctrl+F5** ile uygulamayı çalıştırın.

Komut satırından çalıştırmak için:

```powershell
dotnet run --project src/ArizaBakimTakip.WinForms
```

**İlk açılış:** Liste boş başlar; örnek makineler otomatik eklenmez. Veritabanı aynı Windows kullanıcısı için aşağıdaki konumda oluşturulur:

```text
%LOCALAPPDATA%\ArizaBakimTakip\ariza-bakim.db
```

Modelin ZIP ve JSON dosyaları derleme çıktısındaki `models` klasörüne kopyalanır. İlk analizde yüklenir ve dosya eşleşmesi denetlenir. DevExpress deneme/lisans durumu kullanılan kurulumun koşullarına bağlıdır; EXE oluşturmak deneme kısıtlamalarını kaldırmaz.

## Kısa kullanım senaryosu

1. **Makine yönetimi** sekmesinden kod, ad ve model bilgileriyle bir makine oluşturun.
2. **Ölçüm ve analiz** sekmesinde bu makineyi seçin; ürün tipi, sıcaklıklar, devir, tork ve aşınma değerlerini kaydedin.
3. Ölçüm satırını seçip **Modelle analiz et** düğmesine basın. Karar, ham skor ve model sürümünü analiz geçmişinde inceleyin.
4. **Bakım kayıtları** sekmesinde aynı makineye bir bakım ekleyin; tamamlanma durumunu güncelleyin.
5. Uygulamayı yeniden açarak kayıtların korunduğunu kontrol edin.

<details>
<summary>Analizi denemek için örnek ölçüm</summary>

AI4I 2020 veri kümesindeki **UDI 4762** test kaydı:

| Ürün tipi | Hava (K) | İşlem (K) | Devir (rpm) | Tork (Nm) | Aşınma (dk) |
|---|---:|---:|---:|---:|---:|
| H | 303,7 | 311,9 | 1332 | 52,7 | 66 |

Depodaki model bu örnek için **Arıza var** kararı ve yaklaşık **7,5017** ham skor üretmiştir. Bu tek örnek, genel model başarısının yerine geçmez. Kaynak ve lisans: [veri kümesi notları](data/README.md).

</details>

## Mimari ve OOP

Arayüz, iş kuralları ve veri erişimi dört projeye ayrılmıştır:

| Katman | Sorumluluğu |
|---|---|
| **Domain** | `Makine`, `Olcum`, `BakimKaydi`, `AnalizSonucu` ve değer doğrulamaları. |
| **Application** | Servisler, iş kuralları ve depo/tahmin arayüzleri. |
| **Infrastructure** | EF Core eşlemeleri, SQLite işlemleri, model eğitimi ve ML.NET tahmin uygulaması. |
| **WinForms** | DevExpress ekranları, kullanıcı girdileri ve servislerin birleştirilmesi. |

Servisler veri erişimi ve tahmin işlemlerini arayüzler üzerinden çağırır. Domain, DevExpress veya EF Core paketine bağımlı değildir.

| OOP kavramı | Projedeki karşılığı |
|---|---|
| Kapsülleme | Domain özelliklerinde özel setter’lar; doğrulama yapan kurucular ve güncelleme metotları. |
| Soyut sınıf ve kalıtım | [`MakineKayitPaneli`](src/ArizaBakimTakip.WinForms/Forms/MakineKayitPaneli.cs), ölçüm ve bakım panellerinin ortak davranışlarını toplar. |
| Çok biçimlilik | `OlcumPaneli` ve `BakimPaneli`, `KayitlariYukleAsync` metodunu kendi kayıt türleri için `override` eder. |
| Arayüzler | `IMakineServisi`, `IMakineDeposu`, `IAnalizServisi` ve `IArizaTahmincisi` gibi sözleşmeler. |
| Generic yapılar | `List<T>`, `ICollection<T>`, `IReadOnlyList<T>` ve `BindingList<T>`. |
| İstisna yönetimi | `IsKuraliException` ve `try/catch` ile doğrulama, ilişki ve teknik hataların ele alınması. |

## Veritabanı

```mermaid
erDiagram
    Makineler ||--o{ Olcumler : sahiptir
    Makineler ||--o{ BakimKayitlari : sahiptir
    Olcumler ||--o{ AnalizSonuclari : sahiptir
```

Her alt kayıt tek bir üst kayda bağlıdır; bir üst kaydın hiç alt kaydı olmayabilir veya birden fazla alt kaydı olabilir. Makine kodu benzersizdir. Yabancı anahtarlar ve `Restrict` silme davranışı ilişkili kayıtları korur.

İlk şema `EnsureCreated` ile oluşturulur. Bu yöntem mevcut veritabanının şemasını yeni sınıf değişikliklerine göre otomatik güncellemez.

## Makine öğrenmesi

Model, **ML.NET FastTree** ile bir ölçümde arıza bulunup bulunmadığını sınıflandırır. Girdiler: ürün tipi, hava sıcaklığı, işlem sıcaklığı, dönüş hızı, tork ve takım aşınması.

**Veri:** UCI AI4I 2020 — 10.000 sentetik kayıt. Sınıfa göre tabakalı rastgele ayrımda **8.000 eğitim / 2.000 test** kaydı kullanılır; seed **42**’dir. Kimlikler ve arıza alt türleri özelliklere alınmaz; hedef sütunu girdilerden ayrı tutulur. Dönüşümler yalnız eğitim verisinde öğrenilir.

| Test ölçütü | Sonuç |
|---|---:|
| Doğruluk | %98,40 |
| Precision | %84,62 |
| Recall | %64,71 |
| F1 | %73,33 |
| ROC AUC | 0,9670 |

Model testteki **68 arızanın 44’ünü yakalamış, 24’ünü kaçırmıştır**. Arızasız kayıtlar çoğunlukta olduğundan yalnız doğruluk oranı yeterli değildir. Ham skor güven yüzdesi olarak yorumlanmaz. Bu sentetik veri testi, gerçek fabrika başarısını veya arızaya kalan süreyi kanıtlamaz.

Ayrıntılar: [test sonuçları](docs/MODEL_SONUCLARI.md) · [model ve metrik dosyası](models/ariza-model.json) · [veri kaynağı ve CC BY 4.0 lisansı](data/README.md).

<details>
<summary>Modeli yeniden eğitme ve kayıtlı modeli kontrol etme</summary>

```powershell
# Enter ile eğitimi başlatır; model ve metrik dosyalarını yeniden oluşturur.
dotnet run --project tools/ArizaBakimTakip.ModelEgitimi

# Yeniden eğitim yapmadan mevcut modelle analiz kaydını kontrol eder.
dotnet run --project tools/ArizaBakimTakip.ModelEgitimi -- --analiz-kontrol
```

Eğitim akışı: [model notları](docs/GUN3_MODEL.md).

</details>

## Doğrulama

```powershell
dotnet run --project tools/ArizaBakimTakip.KurulumKontrolu
```

Kontrol aracı, ayrı SQLite deneme dosyalarında **26 makine** ve **33 ölçüm/bakım** kontrolü çalıştırır. Kayıt/geri okuma, doğrulama hataları, güncelleme tutarlılığı ve bağlı kayıtları silme korumaları bu senaryolara dahildir. Deneme dosyaları uygulamanın kullanıcı veritabanından ayrıdır.

Kayıtlı model için ayrıca kaydet/yükle sonrası tahmin tutarlılığı ve analiz sonuçlarının SQLite’a yazılıp geri okunması kontrol edilmiştir. Temel arayüz senaryosu ve yeniden açılışta kalıcılık kullanıcı tarafından denenmiştir; bütün düğmelerin ayrı ayrı canlı arayüz testi tamamlanmış sayılmaz. Ayrıntılı kayıtlar [ilerleme notlarında](docs/ILERLEME.md) bulunur.

## Belgeler

- [Görsel çalışma rehberi](docs/Calisma_Rehberi.html) — indirip tarayıcıda açılabilen, internetsiz öğrenme notları.
- [Model sonuçları](docs/MODEL_SONUCLARI.md) — gerçek test metrikleri ve sınırlar.
- [Model eğitimi](docs/GUN3_MODEL.md) — eğitim ve analiz akışının açıklaması.
- [Geliştirme notları](docs/ILERLEME.md) — aşamalar ve doğrulama kayıtları.

Bu README proje tanıtımı ve çalıştırma rehberidir. Föyün istediği **yazılı rapor ve canlı sunum ayrı teslimlerdir**.

## Akademik çalışma ve kaynaklar

**Geliştiren:** Nursena Karaduman · Fırat Üniversitesi

Kod taslağı, açıklamalar ve hata incelemesinde yapay zekâ desteğinden yararlanılmıştır. Bu yardım ve kullanılan veri kaynakları yazılı raporda da belirtilecektir.

API anahtarları, parolalar, kişisel lisans dosyaları, yerel veritabanları ve derleme çıktıları sürüm kontrolüne dahil edilmez.

- [AI4I 2020 Predictive Maintenance Dataset — UCI](https://doi.org/10.24432/C5HS5C), CC BY 4.0.
- [ML.NET belgeleri](https://learn.microsoft.com/dotnet/machine-learning/)
- [EF Core SQLite](https://learn.microsoft.com/ef/core/providers/sqlite/)
- [DevExpress WinForms](https://docs.devexpress.com/WindowsForms/)

## Rapor ve teslim dosyaları

Sunum: **24 Aralık 2026**. [Word raporu](docs/rapor/NTP_Proje_Raporu.docx), [PDF raporu](docs/rapor/NTP_Proje_Raporu.pdf), [çalışma rehberi](docs/Calisma_Rehberi.html) ve [teslim kontrolü](docs/TESLIM_KONTROLU.md).

**PDF:** Raporlar → Makine envanteri (PDF). Servisten okunan tüm makineleri sayfalı PDF'e kaydeder. [40 temsili kayıtla üretilen örnek çıktı](docs/rapor/Ornek_Makine_Envanteri_Temsili.pdf). Türkçe karakter ve çok sayfa kontrolü geçti.

**Kurulum:** [Windows x64 setup.exe](docs/teslim/ArizaBakimTakip_Setup.exe). .NET çalışma ortamı ve kayıtlı model dosyaları dahildir. DevExpress kullanım hakkı ayrıca gereklidir. [Üretim scripti](installer/SetupHazirla.ps1) Inno Setup derleyici yolunu `-Iscc` parametresiyle alır.

26 makine ve 33 ölçüm/bakım kontrolü yeniden başarılı oldu. Kullanıcı diğer bilgisayarda yeni PDF menüsü ve setup ile kurup açmayı başarılı olarak bildirdi. Son sürüm sunum öncesi tekrar denenecektir. Kaldırma ve bütün arayüz ayrıntıları bu oturumda bizzat doğrulanmış değildir.
