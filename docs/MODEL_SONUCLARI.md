# İlk modelin gerçek test sonuçları

İlk eğitim: 20 Aralık 2026. Kullanıcı Visual Studio’dan ModelEgitimi projesini çalıştırıp Enter ile başlattı. Model sürümü: `ai4i-fasttree-20261220124947`.

## Veri ve yöntem

UCI AI4I 2020, CC BY 4.0; 10.000 sentetik kayıt. Altı ölçüm girdisi kullanıldı; kimlikler, hedef ve arıza alt türleri Features’a alınmadı. Kaynak: https://doi.org/10.24432/C5HS5C

ML.NET/FastTree 6.0.0; seed 42; 100 ağaç, en çok 20 yaprak/ağaç, yaprak başına en az 10 örnek, öğrenme hızı 0,2. Sınıfa göre tabakalı rastgele ayrım: eğitim 8.000 (271 arızalı), test 2.000 (68 arızalı). Dönüşümler yalnız eğitim verisinde öğrenildi. Test sonucuna göre ayar araması yapılmadı.

## Metrikler

| Ölçü | Sonuç |
|---|---|
| Doğruluk | %98,40 |
| Precision | %84,62 |
| Recall | %64,71 |
| F1 | %73,33 |
| ROC AUC | 0.9670 |
| Doğru arıza / kaçırılan arıza | 44 / 24 |
| Yanlış alarm / doğru arızasız | 8 / 1924 |

Model, testteki 68 arızanın 44’ünü yakaladı; 24’ünü kaçırdı. Hep “arıza yok” diyen bir modelin doğruluğu da %96,60 olurdu ama arıza recall ve F1 değeri 0 olurdu. Bu nedenle yalnız doğrulukla başarı iddiası kurmuyoruz.

Konsoldaki ilk eğitim süresi yaklaşık 0,7 saniyeydi; süre bilgisayara göre değişir.

## İşlev kontrolü

- Model ZIP’e kaydedilip yeniden yüklendi; 10 örnekte karar ve skor aynı kaldı.
- Bir arızalı ve bir arızasız etiketli test ölçümü için model çağrıldı; her iki analiz SQLite’a yazıldı ve yeni bağlantıyla aynı karar/skor/sürüm geri okundu.
- Ham skor güven yüzdesi değildir.
- Veri ve model dosyalarının özetleri `models/ariza-model.json` içinde; model/rapor eşleşmesi yükleme sırasında denetlenir.

Bu sonuç aynı sentetik dağılımdan rastgele ayrılmış teste aittir; gerçek fabrikanın gelecekteki başarısını veya arızaya kalan süreyi kanıtlamaz. Kayıtlı model ölçüm ve analiz ekranına bağlandı. 20 Aralık 2026'da kullanıcı UDI 4762 test ölçümünü canlı ekranda analiz etti; **Arıza var** kararı ve **7,5017 ham skor** kaydedildi ve analiz geçmişinde gösterildi.
