# 2. Gün, ikinci aşama: Makine CRUD ve iş kuralları

İlk aşamada SQLite'a örnek kayıt yazdık. Bu aşamada makine işlemlerini, daha sonra ekran düğmelerinden de çağırabileceğimiz servislere ayırdık. CRUD: ekleme, okuma/listeleme, güncelleme ve silme.

## 1. Yeni katman: Application

`ArizaBakimTakip.Application` yalnızca Domain projesine bağımlıdır. DevExpress ve EF Core paketi kullanmaz.

| Dosya | Görevi |
|---|---|
| `Interfaces/IMakineServisi.cs` | Çağıranın hangi makine işlemlerini kullanabileceğini söyler. |
| `Interfaces/IMakineDeposu.cs` | Servisin veriyi okumak/yazmak için ihtiyaç duyduğu işlemleri tanımlar. |
| `Services/MakineServisi.cs` | İşlemleri ve iş kurallarını yönetir. |
| `Exceptions/IsKuraliException.cs` | Beklenen iş kuralı hatalarını teknik hatalardan ayırır. |

Arayüz bir sözleşmedir. `IMakineDeposu`, “kod kullanılıyor mu?” işlemini ister; bu sorunun SQLite'ta nasıl sorgulanacağını söylemez. Infrastructure içindeki `MakineDeposu`, bu sözleşmeyi EF Core ile uygular. Böylece Application, somut veri erişim sınıfına bağımlı olmaz.

```mermaid
flowchart TD
    K[Kontrol programı] --> S[Application: MakineServisi]
    S --> I[IMakineDeposu arayüzü]
    D[Infrastructure: MakineDeposu] -. uygular .-> I
    D --> C[ArizaBakimDbContext]
    C --> SQL[(SQLite)]
    S --> E[Domain: Makine]
```

Bu bir çağrı/sözleşme şemasıdır. Proje bağımlılıkları: Application → Domain; Infrastructure → Application ve Domain. Kontrol programı somut parçaları birleştirir. WinForms henüz servisleri çağırmıyor.

## 2. Makine nasıl güncelleniyor?

`Makine.cs` içindeki setter'lar hâlâ private. Değiştirmek için `BilgileriGuncelle(kod, ad, model)` metodu eklendi. Bu metot önce üç girdiyi de geçici değişkenlerde doğrular, sonra alanlara atar. Son alan geçersizse ilk iki alan da değişmez.

Kurucu da aynı metodu kullanır; doğrulama kodunu kopyalamayız. Bu nesne içindeki tutarlılıktır; bütün program için ortak bir veritabanı transaction'ı anlamına gelmez.

## 3. Ekleme örneği

```csharp
IMakineDeposu depo = new MakineDeposu(secenekler);
IMakineServisi servis = new MakineServisi(depo);
var makine = await servis.EkleAsync("CNC-001", "CNC Freze", "Model A");
```

1. `MakineDeposu`, bağlantı seçeneklerini alır; her veri işlemi için kısa ömürlü bir context açar/kapatır.
2. `MakineServisi`, depoyu kurucusundan alır. Buna bağımlılığın dışarıdan verilmesi denir; servis kendi içinde somut depoyu oluşturmaz.
3. `EkleAsync`, Domain kurucusuyla girdileri doğrular ve boşlukları temizler.
4. Kod kullanılıyorsa `IsKuraliException` üretir.
5. Depo `Add` ve `SaveChangesAsync` ile makineyi yazar. Dönüşte `makine.Id` doludur.

Kod karşılaştırması mevcut SQLite ayarında büyük/küçük harfe duyarlıdır. Baş/son boşluklar temizlenir. Bu aşamada ek bir harf normalizasyonu yapılmadı.

## 4. Diğer işlemler

| İşlem | Davranış |
|---|---|
| `ListeleAsync()` | Kod sırasıyla kayıtları getirir. |
| `GetirAsync(id)` | Kimlikle tek makine getirir; yoksa açıklamalı hata verir. |
| `GuncelleAsync(id, kod, ad, model)` | Kendi kimliğini koruyarak alanları değiştirir; başka makinenin kodunu kullanamaz. |
| `SilAsync(id)` | Bağlı ölçüm/bakım yoksa siler; varsa açıklamalı hata verir. |

Listeleme ve getirme `AsNoTracking` kullanır. Değişiklikler kendiliğinden kaydedilmez; güncelleme açıkça depo metoduyla yapılır. Güncelleme yalnızca makine satırını değiştirir, ilişkili kayıtları değiştirmez.

İş kuralı ön kontrolünden sonra başka işlem veri ekleyebilir/silebilir. Bu nedenle veritabanındaki unique/FK korumaları da kalır; beklenen kayıt hataları depoda `try/catch` ile açıklamalı mesajlara çevrilir. Diğer teknik hatalar başarı gibi gizlenmez.

## 5. Kendin çalıştır

1. Visual Studio “çözüm dışarıda değişti” derse yeniden yüklemeyi seç. Çözümde Application ile birlikte artık beş proje var.
2. Sağdaki Çözüm Gezgini'nde **tools → ArizaBakimTakip.KurulumKontrolu** proje adına sağ tıkla.
3. **Başlangıç Projesi Olarak Ayarla** seç; ardından **Ctrl+F5** bas.
4. İlk bağlantı kontrolünden sonra 26 CRUD/iş kuralı kontrolü çalışır.
5. Son satır: **SONUÇ: SQLite, makine, ölçüm ve bakım kontrolleri başarılı.**

Kontroller her çalıştırmada `artifacts/crud-kontrol` altında yeni bir deneme dosyası kullanır. Önceki verileri silmez. Hata olması gereken denemeler, doğru hatayı aldığında `[BAŞARILI]` yazar.

18 Aralık 2026 doğrulaması: Domain, Application, Infrastructure ve kontrol programı **0 hata, 0 uyarı** ile derlendi; gerçek SQLite dosyasında **26 kontrol geçti**. Kontroller boş/uzun kodu, tekrar kodu, kimliği koruyan güncellemeyi, eksik kaydı, bağlı kaydı silme engelini, veritabanının son korumasını ve iptali içeriyor.

## 6. Nereden okumalıyım?

Önce `IMakineServisi.cs`, sonra `MakineServisi.cs`. Ardından `IMakineDeposu.cs` ile `MakineDeposu.cs` dosyalarını yan yana karşılaştır. En son `CrudKontrolu.cs` içindeki çağrılara bak.

Özetle: servis **işlemin uygunluğunu**, depo **veriyi nasıl okuyup yazacağını**, Domain **nesnenin geçerli değerlerini** yönetir.

Bu aşamada yalnızca makine CRUD işlemleri eklendi. Ölçüm/bakım servisleri daha sonra [3. gün aşamasında](GUN3_OLCUM_BAKIM.md) eklendi. Model eğitimi ve ekran bağlantıları sonraki adımlar. Kodu çalıştırıp anladıktan sonra değişiklikler gerçek ilerlemeyi yansıtan commitlerle kaydedilir.

Teknik kaynaklar: [EF Core kayıt işlemleri](https://learn.microsoft.com/en-us/ef/core/saving/basic), [SQLite hata kodları](https://www.sqlite.org/rescode.html).
