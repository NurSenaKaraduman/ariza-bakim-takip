# 3. Gün: Ölçüm ve bakım işlemleri

Çalışma tarihi: **20 Aralık 2026**. 19 Aralık için planlanan ilk aşama bu oturumda tamamlandı.

## Ne ekledik?

| Bölüm | Dosyalar | Görevi |
|---|---|---|
| Application | `OlcumServisi`, `IOlcumServisi`, `IOlcumDeposu` | Makineye ölçüm ekler; getirir, listeler ve analizi yoksa siler. |
| Application | `BakimServisi`, `IBakimServisi`, `IBakimDeposu` | Bakım ekler, listeler, günceller ve siler. |
| Domain | `BakimKaydi.BilgileriGuncelle` | Tarih, açıklama ve tamamlanma durumunu birlikte doğrular/değiştirir. |
| Infrastructure | `OlcumDeposu`, `BakimDeposu` | İşlemleri EF Core ile SQLite üzerinde gerçekleştirir. |
| Infrastructure | `VeritabaniYazimi` | Beklenen ilişki/kayıt hatalarını anlaşılır mesaja çevirir. |
| Kontrol aracı | `OlcumBakimKontrolu` | Ayrı deneme dosyasında 33 kontrol çalıştırır. |

Yeni proje, tablo veya paket eklenmedi. Beş proje ve dört tablo korunuyor.

## Ölçüm kaydı nasıl ilerliyor?

```mermaid
flowchart TD
    K[Kontrol programı; ileride form] --> S[Application: OlcumServisi]
    S --> M[IMakineDeposu: makine var mı?]
    S --> O[Domain: Olcum ve girdi kontrolleri]
    S -->|IOlcumDeposu üzerinden| D[Infrastructure: OlcumDeposu]
    D --> C[ArizaBakimDbContext]
    C --> SQL[(SQLite)]
```

```csharp
var olcum = await olcumServisi.EkleAsync(
    makine.Id, "M", 300, 310, 1500, 40, 20);
```

Sırasıyla makine kimliği, ürün tipi, hava sıcaklığı (K), işlem sıcaklığı (K), devir (rpm), tork (Nm), aşınma (dakika) verilir. Domain değerleri kontrol eder; servis makineyi doğrular; depo kaydı yazar. Dönen ölçümün `Id` alanı doludur.

`ListeleAsync(makine.Id)` yalnızca bu makinenin ölçümlerini getirir. Parametre verilmezse tüm ölçümler listelenir; en yeni kayıt önce gelir. Ölçümün mevcut değerlerini değiştirme metodu yoktur: yeni durum için yeni ölçüm eklenir. Analiz sonucu olan ölçüm hem servis hem yabancı anahtar korumasıyla silinemez.

## Bakımı tamamlandı yapmak

```csharp
var bakim = await bakimServisi.EkleAsync(
    makine.Id, DateTime.Today, "Yağ kontrolü");

await bakimServisi.GuncelleAsync(
    bakim.Id, DateTime.Today, "Yağ değiştirildi", tamamlandi: true);
```

İlk çağrı varsayılan olarak `Tamamlandi = false` ile kayıt oluşturur. İkinci çağrı mevcut bakımın tarihini, açıklamasını ve durumunu günceller. Kimlik ve bağlı makine değişmez. `false` verilerek tamamlanma durumu geri de alınabilir.

`BilgileriGuncelle` önce tüm alanları doğrular. Açıklama boşsa tarih veya durum kısmen değişmiş kalmaz. Bakım tarihi `default` olamaz; geçmiş tarihler genel olarak yasaklanmaz. Açıklama zorunludur ve en fazla 1000 karakterdir.

## Sen nasıl kontrol edeceksin?

Visual Studio'da **tools → ArizaBakimTakip.KurulumKontrolu** proje adına sağ tıkla → **Başlangıç Projesi Olarak Ayarla** → **Ctrl+F5**.

Önceki makine kontrollerinden sonra yeni ölçüm/bakım kontrolleri görünür. Son satır:

> SONUÇ: SQLite, makine, ölçüm ve bakım kontrolleri başarılı.

20 Aralık doğrulaması: **0 hata, 0 uyarı; 26 makine + 33 ölçüm/bakım kontrolü başarılı.**

Denemeler `artifacts/olcum-bakim-kontrol` altında her çalıştırmada farklı dosya kullanır; önceki dosyaları silmez. Analizli ölçümü silme koruması için yalnızca bu test dosyasında temsili bir analiz satırı oluşturulur. Bu, eğitilmiş model veya gerçek tahmin değildir. Asıl ilk bağlantı kontrolünde analiz sayısı hâlâ 0'dır.

Sıradaki aşama: veri kümesini inceleme, ML.NET modeli eğitme/değerlendirme ve ölçümden gerçek analiz sonucu üretme. Ekran bağlantısı bu aşamada henüz yapılmadı.
