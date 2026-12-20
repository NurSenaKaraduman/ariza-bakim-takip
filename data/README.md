# AI4I 2020 veri kaynağı

- Veri: **AI4I 2020 Predictive Maintenance Dataset**, UCI Machine Learning Repository, 2020.
- Kaynak: https://archive.ics.uci.edu/dataset/601/ai4i+2020+predictive+maintenance+dataset
- DOI: https://doi.org/10.24432/C5HS5C
- Lisans: **Creative Commons Attribution 4.0 International (CC BY 4.0)**, https://creativecommons.org/licenses/by/4.0/
- Özgün CSV değiştirilmeden saklandı. 10.000 sentetik kayıt, 339 arızalı / 9.661 arızasız etiket içerir. Gerçek şirket verisi değildir.
- CSV SHA-256: `dc6630cd9b1f0f853922fad78a1b6436570d3f1ec863f1dd5c4340ac56bc8a8e`

Projede kullanılan altı girdi: Type, Air temperature [K], Process temperature [K], Rotational speed [rpm], Torque [Nm], Tool wear [min]. Hedef Machine failure sütunudur. UDI, Product ID ve TWF/HDF/PWF/OSF/RNF özelliklere alınmaz.

Eğitim için hedef boolean'a çevrilir, ürün tipi one-hot kodlanır ve kayıtlar sınıfa göre tabakalı/rastgele %80–%20 ayrılır (seed 42). Bu dönüşümler özgün CSV'yi değiştirmez. Dönüşüm ve model yalnızca eğitim bölümünde öğrenilir. Rastgele test sonucu gerçek fabrika/gelecek zaman başarısı veya arızaya kalan süre iddiası değildir.
