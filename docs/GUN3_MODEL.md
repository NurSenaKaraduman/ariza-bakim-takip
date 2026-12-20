# 3. Gün: Model eğitimini birlikte başlatıyoruz

İlk eğitim 20 Aralık 2026’da kullanıcı tarafından başlatılıp tamamlandı. Model kaydedildi, yeniden yüklendi ve iki test ölçümünün analiz sonuçları SQLite’a yazılıp geri okundu. Doğruluk %98,40, precision %84,62, recall %64,71, F1 %73,33, ROC AUC 0.9670. Ayrıntılar: [Model sonuçları](MODEL_SONUCLARI.md).

## Nasıl çalıştıracağım?

1. Visual Studio çözüm değişti derse **Yeniden Yükle** seç.
2. Sağdaki Çözüm Gezgini'nde **tools → ArizaBakimTakip.ModelEgitimi** proje adına sağ tıkla.
3. **Başlangıç Projesi Olarak Ayarla** seç ve **Ctrl+F5** bas.
4. 10.000 kayıt, 8.000 eğitim ve 2.000 test satırı görmelisin. Eğitimde 271, testte 68 arızalı kayıt var.
5. **Enter** basınca eğitim başlar. Gerçek eğitim satırı `ModelEgiticisi.cs` içindeki `pipeline.Fit(egitimData)`.
6. F1, precision, recall, doğruluk, ROC AUC ve hata sayıları basılır. Sonra model kaydedilip iki ölçümün analiz sonucu SQLite'a yazılır ve geri okunur.

Beklenen son satır:

> SONUÇ: Model eğitimi, değerlendirme ve analiz kaydı başarılı.

## Ne öğretiyoruz?

Altı girdi: ürün tipi (L/M/H), hava sıcaklığı (K), işlem sıcaklığı (K), devir (rpm), tork (Nm), takım aşınması (dakika). Cevap/etiket: bu ölçümde arıza var mı?

UCI AI4I 2020 veri kümesi sentetiktir. Kimlikler ve TWF/HDF/PWF/OSF/RNF sütunları girdilere alınmaz. Machine failure hedef sütunudur, Features'a girmez. One-hot dönüşüm ve FastTree yalnızca eğitim verisinde öğrenilir; test satırları Fit'e verilmez. Aynı sabit ayarlar kullanılır; bu oturumda test başarısına bakarak ayar aranmaz.

Arızasız kayıtlar çoğunlukta olduğu için yalnızca doğruluk yanıltıcı olabilir. Recall, gerçek arızaların kaçını yakaladığımızı; precision, arıza dediğimiz kayıtların kaçının arızalı olduğunu; F1 ikisi arasındaki dengeyi gösterir. Program hep “arıza yok” cevabının doğruluğunu da karşılaştırma için basar.

## Hangi dosyalar çalışıyor?

`ModelEgitimi/Program.cs → Ai4iVeriOkuyucu → ModelEgiticisi → models/ariza-model.zip + ariza-model.json`

Tahmin yolu: `AnalizServisi → IOlcumDeposu ile ölçümü oku → IArizaTahmincisi/MlNetArizaTahmincisi → AnalizSonucu → AnalizDeposu → SQLite`.

Application ML.NET paketini tanımaz; sadece tahmin arayüzünü kullanır. Kaydedilmiş model her tahminde yeniden eğitilmez. Ham skor yüzde değildir. Model sürümü analiz kaydına yazılır. JSON ile ZIP eşleşmesi kontrol edilir.

Tahminin veritabanına yazılması, tahminin her zaman doğru olduğu anlamına gelmez. İki örnekte karar doğru/yanlış çıkabilir; genel başarı ayrı test kümesindeki metriklerle değerlendirilir. Rastgele ayrılmış sentetik veri testi, gelecekteki fabrika verisine genelleme veya arızaya kalan süre kanıtı değildir.

## Dosyalar

Veri: `data/ai4i2020.csv` (kaynak ve CC BY 4.0 notu aynı klasörde).
Model ve metrikler eğitimden sonra `models` altında oluşur. Analiz denemesi her çalıştırmada `artifacts/model-analiz-kontrol` altında ayrı bir SQLite dosyası kullanır.

Yalnız veri kontrolü: `dotnet run --project tools/ArizaBakimTakip.ModelEgitimi -- --kontrol`.
Yeniden eğitmeden kayıtlı modelle analiz kontrolü: aynı komutun sonunda `-- --analiz-kontrol`.
