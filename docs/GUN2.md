# 2. Gün: Sınıflar ve SQLite bağlantısı

Bu dosya 2. günün ilk aşamasını anlatır: uygulama kapandığında da kalan bir kayıt oluşturup tekrar okumak. İkinci aşama notları: [Makine CRUD ve iş kuralları](GUN2_IS_MANTIGI.md).

## İlk günden farkı

İlk ekranda `BindingList<Makine>` ile üç nesne bellekte tutuluyordu. Yenileme düğmesi aynı örnek listeyi tekrar oluşturuyordu. Şimdi ayrı bir kontrol programında örnekler SQLite dosyasına yazılıyor. WinForms ekranı henüz bu dosyayı kullanmıyor.

## Dosyaları okuma sırası

1. `src/ArizaBakimTakip.Domain/Entities/Makine.cs`
2. Aynı klasördeki `Olcum.cs`, `BakimKaydi.cs` ve `AnalizSonucu.cs`
3. Aynı klasördeki `GirdiKontrolu.cs`
4. `src/ArizaBakimTakip.Infrastructure/Data/ArizaBakimDbContext.cs`
5. Aynı klasördeki `VeritabaniBaglantisi.cs`
6. `tools/ArizaBakimTakip.KurulumKontrolu/Program.cs`

## Domain: Uygulamadaki kavramlar

| Sınıf | Temsil ettiği kayıt |
|---|---|
| Makine | Kod, ad ve ekipman modeli |
| Olcum | Bir makinenin belirli zamandaki ölçüm değerleri |
| BakimKaydi | Makine için planlanan veya tamamlanan bakım |
| AnalizSonucu | Bir ölçüm için modelin ürettiği sonuç |

`Makine.Model` ekipmanın model adıdır. `AnalizSonucu.ModelSurumu` ise ileride eğitilecek makine öğrenmesi modelinin sürüm bilgisidir.

Ölçümler ürün tipi (L/M/H), hava ve işlem sıcaklığı (Kelvin), dönüş hızı (rpm), tork (Nm) ve takım aşınması (dakika) alanlarını içerir. Bunlar ileride veri kümesindeki girdilerle eşleştirilecektir.

`AnalizSonucu.Skor` bir ham model skorudur; yüzde veya olasılık olarak yorumlanmaz. Henüz bir model eğitilmediği için gerçek analiz kaydı oluşturulmuyor.

## Kapsülleme ve kurucular

`public string Kod { get; private set; }` dışarıdan okunabilir; dışarıdan doğrudan değiştirilemez. Başlangıç değerleri kurucuda kontrol edilir. `GirdiKontrolu`, ortak boş metin, uzunluk, kimlik ve sayısal değer kontrollerini tekrar etmemek için kullanılır.

Yeni makine oluştururken kimlik verilmez:

```csharp
var makine = new Makine("CNC-001", "CNC Freze", "Örnek Model");
```

Kimliği SQLite, kayıt sırasında üretir. Eski bellekteki demo listesinin kullandığı kimlik alan kurucu da korunmuştur.

Özel, parametresiz kurucular ve özel setter'lar, EF Core'un veritabanındaki kaydı nesneye dönüştürmesini sağlar. Domain projesi EF Core paketine bağımlı değildir.

## İlişkiler

```mermaid
erDiagram
    Makineler ||--o{ Olcumler : "sahiptir"
    Makineler ||--o{ BakimKayitlari : "sahiptir"
    Olcumler ||--o{ AnalizSonuclari : "sahiptir"
```

`Id`, kaydın kendi kimliğidir. `MakineId`, bir ölçüm veya bakım kaydının hangi makineye bağlı olduğunu belirtir. `OlcumId`, analiz sonucunun hangi ölçüme bağlı olduğunu belirtir. Bunlar yabancı anahtarlardır.

`Makine` özelliği ilgili nesneye, `Olcumler` ve `BakimKayitlari` koleksiyonları ilgili kayıt listelerine ulaşmak içindir. Bunlar gezinme özellikleridir; veritabanındaki bağlantıyı yabancı anahtarlar tutar.

## Infrastructure: Sınıflardan tablolara

`ArizaBakimDbContext`, dört `DbSet` ile tabloları temsil eder. `OnModelCreating` tablo adlarını, metin uzunluklarını, benzersiz makine kodunu ve ilişkileri tanımlar.

Silme davranışı `Restrict` olarak seçilmiştir. Ölçümü veya bakımı bulunan bir makineyi doğrudan silmek engellenir. Bu ilk aşamayı izleyen makine CRUD servisinde açıklayıcı iş kuralı mesajları eklendi; bunların ekranlarda gösterilmesi henüz yapılmadı.

`VeritabaniBaglantisi`, verilen dosya yolundan SQLite bağlantı ayarlarını oluşturur. Yabancı anahtar denetimini açıkça etkinleştirir. Bilgisayara özel kullanıcı adı, parola veya sabit kurulum yolu içermez.

## Kayıt ve geri okuma

```csharp
var makine = new Makine("CNC-001", "CNC Freze", "Örnek Model");
context.Makineler.Add(makine);
await context.SaveChangesAsync();
```

`Add`, nesneyi kaydedilecek olarak işaretler. `SaveChangesAsync`, işlemi SQLite'a yazar. Bu çağrıdan sonra üretilen `makine.Id`, ölçüm ve bakım kayıtlarında kullanılabilir.

Kontrol programı önce yazma context'ini kapatır, sonra yeni context ile dosyadan okur. İkinci çalıştırmada aynı kontrol kodunu görüp tekrar eklemez. Böylece yalnızca bellekteki listeden okuma yapılmadığı anlaşılır.

## Kontrolü kendi bilgisayarında çalıştırma

Bir çözüm, uzantısı `.sln` olan ve projeleri bir arada açan Visual Studio dosyasıdır.

1. Proje klasöründeki `ArizaBakimTakip.sln` dosyasına çift tıkla. Visual Studio açılır. Sağda çözüm adı ve dört proje görünüyorsa çözüm zaten açıktır.
2. Sağdaki **Çözüm Gezgini** panelinde **tools** klasörünü aç.
3. Altındaki C# simgeli **ArizaBakimTakip.KurulumKontrolu** proje adına sağ tıkla. `Program.cs` dosyasını değil, proje adını seç.
4. Menüden **Başlangıç Projesi Olarak Ayarla** seçeneğine bas.
5. Üstteki yeşil çalıştırma okunun yanında kontrol projesinin adı görünmeli. `ArizaBakimTakip.Domain` seçili kalmamalı; Domain çalıştırılabilir uygulama değildir.
6. **Ctrl+F5** tuşlarına bas: Ctrl tuşunu basılı tutarken F5'e bir kez bas, sonra bırak.
7. Açılan konsol penceresinde çıktıların görünmesini bekle. İkinci aşama da eklendiğinden son satır artık **SONUÇ: SQLite, makine, ölçüm ve bakım kontrolleri başarılı.** olur.

Alternatif olarak proje klasöründe komut satırından:

```powershell
dotnet run --project tools/ArizaBakimTakip.KurulumKontrolu
```

Çıktıda SQLite bağlantısı, kayıt ve geri okumanın başarılı olduğu, ardından makine CRUD kontrollerinin geçtiği yazmalıdır. Aynı işlemi ikinci kez yaptığında örneğin tekrar eklenmediği mesajı görünmelidir.

İlk deneme şeması `EnsureCreated` ile oluşturulur. Bu yöntem mevcut şemayı güncellemez; ileride model değişirse şema değişiklikleri ayrıca yönetilmelidir. Kendi gerçek verilerini tutan bir veritabanını bu nedenle silme.

## Commit öncesi kontrol

Kontrol programını kendin çalıştırdıktan ve dosyaları inceledikten sonra Visual Studio'nun Git Değişiklikleri ekranında değişen dosyalara bak. `artifacts`, `.db`, `.packages`, `bin` ve `obj` içerikleri eklenmemelidir. Bu oturum için anlamlı bir mesaj:

```text
Temel sınıflar ve SQLite veri modeli eklendi
```

## Bu oturumun sınırı

Veritabanı bağlantısı ve ilk kalıcı örnek kayıtlar hazırdır. Bu ilk aşamadan sonra makine CRUD servisi eklendi; ayrıntısı ikinci aşama notlarında. Ölçüm/bakım servisleri daha sonra 3. gün aşamasında eklendi; bkz. [3. gün notları](GUN3_OLCUM_BAKIM.md). Ekran bağlantıları ve model eğitimi henüz yapılmadı.
