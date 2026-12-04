# Veri Seti Kaynağı

Bu klasördeki görüntüler **Fruits-360** veri setinden alınmıştır:

- Mihai Oltean, *Fruits-360 dataset*, 2017-. https://github.com/fruits-360 (100×100 piksel sürümü: https://github.com/fruits-360/fruits-360-100x100)
- Lisans: [Creative Commons Atıf-AynıLisanslaPaylaş 4.0 (CC BY-SA 4.0)](https://creativecommons.org/licenses/by-sa/4.0/), Copyright (c) 2017-, Mihai Oltean

## Yapılan Değişiklikler

Veri setinden 6 sınıf seçildi. Her sınıfın eğitim görüntülerinden 60, test görüntülerinden 20 tanesi eşit aralıklarla alındı; dosyalar yeniden adlandırıldı ve sınıf klasörlerine Türkçe adlar verildi. Görüntülerin kendisi değiştirilmedi (100×100 piksel, beyaz zemin).

| Klasör | Fruits-360 sınıfı | Eğitim | Test |
|---|---|---:|---:|
| Ananas | Pineapple 1 | 60 | 20 |
| Elma | Apple Red 1 | 60 | 20 |
| Kivi | Kiwi 1 | 60 | 20 |
| Limon | Lemon 1 | 60 | 20 |
| Muz | Banana 1 | 60 | 20 |
| Portakal | Orange 1 | 60 | 20 |

Bu klasördeki görüntüler de aynı CC BY-SA 4.0 lisansıyla paylaşılır.

## Klasör Yapısı

Uygulama sınıf adlarını klasör adlarından alır:

```
VeriSeti\
    Egitim\<Sınıf adı>\*.jpg   (modelin eğitildiği görüntüler)
    Test\<Sınıf adı>\*.jpg     (doğruluğun ölçüldüğü, eğitimde kullanılmayan görüntüler)
```
