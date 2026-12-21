# Sunum ve rapor teslim kontrolü

Sunum: **24 Aralık 2026**. Öğretmenin paylaştığı duyuruya göre rapor sunum tarihinden önce projenin GitHub deposuna yüklenmelidir. Bu notta ayrı bir rapor teslim günü uydurulmamıştır.

## Hazır olanlar

- C#, WinForms, DevExpress, dört katman, ilişkili SQLite veritabanı ve makine/ölçüm/bakım işlemleri.
- Eğitilmiş ML.NET modeli, sürümü ve test metrikleri.
- 26 makine ve 33 ölçüm/bakım kontrolünden oluşan 59 başarılı servis kontrolü (önceki çalıştırmalar).
- Ekranlar/Yardım menüsü, Ctrl+1/2/3, makine sağ tık menüsü ve dış alanı şeffaf Hakkında kartı.
- `Calisma_Rehberi.html`: internetsiz öğrenme rehberi, açıklamalı kod ve 17 sunum sorusu.
- `rapor/NTP_Proje_Raporu_Taslak.docx` ve PDF kopyası: öğretmenin örneğindeki yedi ana başlık, geliştirme takvimi, Class/Use-case/Activity/Sequence/Interaction şemaları, ER diyagramı, model sonuçları ve kaynaklar.

## Nihai rapor için eksikler

1. **Gerçek ekran görüntüleri:** makine yönetimi, makine ekle/düzenle, ölçüm/analiz, ölçüm ekle, bakım listesi, bakım ekle/düzenle, menü ve Hakkında. Çalışan uygulamadan alınmalı; şema veya yapay ekran gerçek görüntü gibi sunulmamalı.
2. **Uygulamadan PDF çıktısı:** öğretmenin örneğinde her projenin PDF üretmesi isteniyor. Uygulamaya gerçek veriden PDF dışa aktarma eklenmeli, dosya açılıp içerik/karakterler doğrulanmalı ve örnek çıktı teslim edilmeli. Raporun PDF olması bu şartın yerine geçmez.
3. **Setup (.exe):** kaynak koddan derlenen program exe'si ile kurulum exe'si farklıdır. Uygulama, bağımlılıklar ve model dosyalarını içeren bir kurulum paketi hazırlanmalı; kurulum, ilk açılış ve kaldırma denenmeli. Resimli kurulum adımları rapora eklenmeli. DevExpress kullanım hakkı ayrıca geçerli olmalıdır.
4. **Son arayüz kontrolleri:** Esc ile Hakkında kapanması; önce başka satır seçiliyken sağ tıklanan satırın düzenlenmesi; boş alanda Düzenle/Sil pasifliği; sekme kısayolları ve kayıtların yeniden açılışta korunması.

## Tamamlama sırası

Önce DevExpress'in çalıştığı geliştirme ortamında PDF özelliğini ekleyip doğrula. Kurulum paketini üret ve kurulumdan açılan uygulamayı dene. Bu son sürümden ekran görüntülerini al. Raporun 3.1, 3.5, 4 ve 5. bölümlerini sonuçlara göre güncelle; taslak uyarılarını ancak karşılıkları tamamlanınca kaldır. Son Word/PDF raporu GitHub'a yükle, bağlantıların açıldığını kontrol et.

Örnek rapor açıkça yazılı rapor, UML, form görüntüleri, uygulama PDF çıktısı ve setup istiyor. Bu örnek tek başına ayrıca bir PowerPoint dosyasını zorunlu kılan bir ifade içermiyor. Canlı sunum hazırlığı yine gerekli; hocanın ayrı slayt yönergesi varsa ona uyulmalı.

Yapay zekâ kullanım açıklaması raporda korunmalı. Eksik iş, denenmemiş kurulum veya gerçekleşmemiş test tamamlandı gibi gösterilmemeli.
