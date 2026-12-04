# YMH219-ImageClassifier

**Görüntü Sınıflandırıcı**: ML.NET ile yazılmış bir Windows Forms uygulaması. Klasörlere ayrılmış etiketli görüntülerle bir sınıflandırma modeli eğitir; seçilen görüntünün hangi kategoriye ait olduğunu, güven yüzdesini ve bütün sınıfların olasılıklarını gösterir. Bir klasördeki bütün görüntüleri tek seferde sınıflandırıp sonuçları CSV dosyasına kaydedebilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 10, Windows Forms (menü çubuğu, araç çubuğu, durum çubuğu ve bölmelerden oluşan klasik Windows arayüzü)
- [Microsoft.ML](https://www.nuget.org/packages/Microsoft.ML/) 6.0.0: ML.NET; veri işleme, sınıflandırıcı eğitimi, değerlendirme, modeli kaydetme ve yükleme
- [Microsoft.ML.OnnxTransformer](https://www.nuget.org/packages/Microsoft.ML.OnnxTransformer/) 6.0.0: ONNX modelini ML.NET boru hattının bir adımı olarak çalıştırır (`ApplyOnnxModel`)
- [Microsoft.ML.OnnxRuntime](https://www.nuget.org/packages/Microsoft.ML.OnnxRuntime/) 1.23.2: ONNX Runtime'ın CPU için yerel kitaplıkları (ML.NET 6.0'ın derlendiği sürüm)
- Özellik çıkarıcı: `Kaynaklar/mobilenetv2-7.onnx`, ImageNet ile önceden eğitilmiş MobileNetV2 ([ONNX Model Zoo](https://github.com/onnx/models), Apache 2.0 lisansı; lisans metni aynı klasörde)
- Görüntü okuma ve hazırlama: System.Drawing (GDI+), model özeti için System.Text.Json

## Veri Seti ve Eğitim Ortamı

| | |
|---|---|
| Veri seti | [Fruits-360](https://github.com/fruits-360) (Mihai Oltean, CC BY-SA 4.0) veri setinden seçilmiş alt küme. Projedeki `VeriSeti/` klasöründedir; kaynak ve yapılan değişiklikler `VeriSeti/KAYNAK.md` dosyasında yazılıdır. |
| Kategori sayısı | **6**: Ananas, Elma, Kivi, Limon, Muz, Portakal |
| Görüntü sayısı | Her sınıf için 60 eğitim + 20 test; toplam 360 eğitim ve 120 test görüntüsü (100×100 piksel JPEG, beyaz zemin) |
| Eğitim yolu | **Kod ile** (Model Builder kullanılmadı): `MlNetModelEgitici` sınıfı, uygulamadaki **Model > Modeli Eğit** penceresinden çalıştırılır |
| Yöntem | Aktarımlı öğrenme: MobileNetV2 (ONNX) özellikleri + ML.NET `LbfgsMaximumEntropy` (çok sınıflı lojistik regresyon) |
| Donanım | **Yalnızca CPU**; GPU kullanılmaz ve gerekmez. Eğitimin yapıldığı bilgisayarın ayrıntısı (işletim sistemi, mimari, çekirdek sayısı, .NET sürümü) eğitim penceresinde gösterilir ve **Model > Model Bilgileri** penceresinde saklanır. |
| Sonuç | Geliştirme sırasındaki denemede (2 çekirdekli x64 CPU) eğitim yaklaşık 7 saniye sürdü; test doğruluğu **%100 (120/120)**, log kaybı 0,017. Kendi bilgisayarınızdaki sonucu eğitim penceresinde görebilirsiniz. |

## Proje Yapısı

Kod, sorumluluklarına göre katmanlara ayrılmıştır. Arayüz ML.NET'i tanımaz; servislere arayüzler (`interface`) üzerinden erişir. ML.NET'e özgü bütün kod `Servisler/MlNet` klasöründedir.

```
YMH219-ImageClassifier/
├── Program.cs                  Nesneleri oluşturup birbirine bağlar (bağımlılıkları dışarıdan verir)
├── Ortak/                      Bütün katmanların kullandığı parçalar
│   ├── Hatalar.cs              Kullanıcıya gösterilen hata sınıfları (SiniflandiriciHatasi ve alt sınıfları)
│   ├── UygulamaAyarlari.cs     Dosya ve klasör yolları
│   ├── TurkceBicim.cs          Türkçe sayı biçimi (%97,4)
│   └── CalismaOrtami.cs        Eğitim ortamının açıklaması (CPU, işletim sistemi)
├── GoruntuIsleme/
│   ├── GoruntuDosyasi.cs       Görüntüyü güvenli açma, desteklenen dosya türleri
│   └── MobileNetGirdisi.cs     Görüntüyü 224×224 normalleştirilmiş girdiye çevirme
├── Modeller/                   Veri ve sonuç sınıfları (ML.NET'ten bağımsız)
│   ├── VeriSeti.cs, EtiketliGoruntu.cs, SinifOzeti.cs
│   ├── TahminSonucu.cs, SinifOlasiligi.cs
│   ├── TopluTahminSatiri.cs, TopluTahminRaporu.cs
│   └── EgitimIlerlemesi.cs, EgitimRaporu.cs, KarisiklikMatrisi.cs, ModelOzeti.cs
├── Servisler/
│   ├── IGoruntuSiniflandirici.cs   ┐
│   ├── IModelEgitici.cs            ├ arayüzler: arayüz katmanı yalnızca bunları tanır
│   ├── IModelDeposu.cs             ┘
│   ├── VeriSetiOkuyucu.cs      Klasör yapısından veri seti okuma ve denetleme
│   ├── TopluTahminServisi.cs   Klasördeki görüntüleri sınıflandırma (iptal edilebilir)
│   ├── CsvSonucYazici.cs       Sonuçları Excel uyumlu CSV olarak yazma
│   └── MlNet/                  ML.NET uygulamaları
│       ├── MlNetModelEgitici.cs        Boru hattı, eğitim ve değerlendirme
│       ├── MlNetGoruntuSiniflandirici.cs   PredictionEngine ile tahmin
│       ├── MlNetModelDeposu.cs         Modeli ve özetini kaydetme/açma
│       ├── MlNetSatirlari.cs           ML.NET'e verilen ve okunan satır sınıfları
│       └── MlNetSutunlari.cs           Boru hattındaki sütun adları
├── Arayuz/
│   ├── AnaForm.cs              Ana pencere (menü, araç çubuğu, görüntü, sonuç, toplu tahmin listesi)
│   ├── EgitimFormu.cs          Modeli eğitme penceresi
│   ├── ModelBilgisiFormu.cs    Model bilgileri ve karışıklık matrisi
│   └── Denetimler/
│       ├── GoruntuKutusu.cs    PictureBox'tan türetilmiş, boşken yönerge çizen görüntü kutusu
│       └── OlasilikListesi.cs  Sınıf olasılıklarını çubuklarla çizen liste
├── Kaynaklar/                  mobilenetv2-7.onnx ve lisansı
└── VeriSeti/                   Egitim\<Sınıf>\*.jpg, Test\<Sınıf>\*.jpg
```

Kullanılan nesne yönelimli kavramlar:

- **Arayüz ve çok biçimlilik:** `AnaForm` ve `TopluTahminServisi`, `IGoruntuSiniflandirici` arayüzüyle çalışır; ML.NET yerine başka bir kütüphane kullanılsa yalnızca `Servisler/MlNet` değişir.
- **Bağımlılıkların dışarıdan verilmesi:** Servisler `Program.Main` içinde oluşturulup `AnaForm`'un kurucusuna verilir; pencere kendi servisini oluşturmaz.
- **Kalıtım:** `GoruntuKutusu : PictureBox`, `OlasilikListesi : Control`, hata sınıfları `SiniflandiriciHatasi : Exception` sınıfından türer.
- **Kapsülleme:** ML.NET satır ve sütun sınıfları `internal`; dışarıdan yalnızca arayüzler ve modeller görünür. `TahminSonucu` olasılıkları sıralı ve değiştirilemez biçimde tutar.
- **Kayıtlar (record):** Küçük değişmez veri türleri (`SinifOlasiligi`, `EtiketliGoruntu`, `TopluTahminSatiri`, `EgitimIlerlemesi`) `record` olarak yazılmıştır.

## Nasıl Çalışır?

1. **Ön işleme** (`MobileNetGirdisi`): Görüntü dosyayı kilitlemeden açılır, telefon fotoğraflarının döndürme bilgisi uygulanır. Ortadan kare kırpılıp 224×224 piksele getirilir, saydam bölgeler beyaz zemine oturtulur. Renkler 0–1 aralığına ölçeklenip ImageNet ortalaması ve standart sapmasıyla normalleştirilir; değerler kanal kanal (önce R, sonra G, sonra B) sıralanır. MobileNetV2 eğitilirken görüntüler bu biçimde hazırlanmıştır.
2. **Özellik çıkarma:** Boru hattındaki `ApplyOnnxModel` adımı MobileNetV2'yi çalıştırır ve her görüntüyü 1000 sayılık bir vektöre çevirir. Ağ, ImageNet'teki 1,2 milyon görüntüyle önceden eğitildiği için renk, doku ve şekil bilgisini bu vektöre zaten yansıtır; bu yüzden sınıf başına birkaç düzine görüntü yeterli olur.
3. **Sınıflandırıcı:** Özellikler `NormalizeMeanVariance` ile ölçeklenir ve `LbfgsMaximumEntropy` eğitilir. MobileNetV2'nin ağırlıkları değişmez; yalnızca son sınıflandırıcı öğrenilir.
4. **Değerlendirme:** Test klasöründeki, eğitimde hiç görülmemiş görüntülerle doğruluk (mikro ve sınıf ortalaması), log kaybı ve karışıklık matrisi hesaplanır.
5. **Kaydetme:** Model, ONNX ağı da içinde olacak biçimde tek bir `.zip` dosyasına, özeti (karışıklık matrisi dahil) `.json` dosyasına yazılır. Yarıda kalan bir kayıt eski modeli bozmasın diye model önce geçici dosyaya yazılıp sonra yerine taşınır.

```csharp
ml.Transforms.Conversion.MapValueToKey("EtiketAnahtari", "Etiket")
    .Append(ml.Transforms.ApplyOnnxModel("mobilenetv20_output_flatten0_reshape0", "data", onnxModeli))
    .AppendCacheCheckpoint(ml)
    .Append(ml.Transforms.NormalizeMeanVariance("Ozellikler", "mobilenetv20_output_flatten0_reshape0"))
    .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy("EtiketAnahtari", "Ozellikler"))
    .Append(ml.Transforms.Conversion.MapKeyToValue("TahminEdilenEtiket", "PredictedLabel"));
```

Tahminde `PredictionEngine` bütün sınıfların olasılıklarını verir; en yüksek olasılık **güven** olarak gösterilir. Güven %75'in altındaysa görüntünün modelin tanıdığı sınıflardan hiçbirine ait olmayabileceği uyarısı çıkar (örnek veri setinde test görüntülerinin en düşük güveni %90'ın üzerindeyken, modelin hiç görmediği çilek görüntüleri %55–65 güvenle "Elma" tahmin edildi).

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-ImageClassifier.git
   ```
2. `YMH219-ImageClassifier.sln` dosyasını Visual Studio ile açın.
3. NuGet paketleri ilk derlemede kendiliğinden geri yüklenir. Yüklenmezse çözüme sağ tıklayıp **NuGet Paketlerini Geri Yükle** (*Restore NuGet Packages*) seçin.
4. **F5** ile çalıştırın. `Kaynaklar` ve `VeriSeti` klasörleri derlemede çıktı klasörüne (`bin\...\`) kendiliğinden kopyalanır.
5. İlk açılışta eğitilmiş model olmadığı için uygulama modeli eğitmek isteyip istemediğinizi sorar. **Evet** deyip açılan pencerede **Eğitimi Başlat**'a basın; eğitim bitince **Modeli Kullan** ile pencereyi kapatın. Model bir kez eğitildikten sonra sonraki açılışlarda doğrudan yüklenir.

Gereksinimler: 64 bit Windows 10/11, Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü; .NET 10 SDK'yı içerir). GPU gerekmez.

## Kullanım

| Komut | Kısayol | İşlev |
|---|---|---|
| Dosya > Görüntü Aç… | Ctrl+O | Bir görüntü seçer; görüntü solda, tahmin, güven çubuğu ve bütün sınıfların olasılıkları sağda gösterilir |
| Dosya > Klasörü Tahmin Et… | Ctrl+Shift+O | Klasördeki bütün görüntüleri arka planda sınıflandırır; sonuçlar geldikçe alttaki listeye eklenir |
| Dosya > Alt Klasörleri de Tara | | İşaretliyse alt klasörlerdeki görüntüler de toplu tahmine katılır |
| Dosya > Sonuçları Kaydet… | Ctrl+S | Toplu tahmin sonuçlarını CSV olarak kaydeder (Excel'de açılır) |
| Dosya > Toplu Tahmini Durdur | | Süren toplu tahmini durdurur; o ana kadarki sonuçlar kalır |
| Model > Modeli Eğit… | Ctrl+E | Eğitim penceresini açar |
| Model > Model Bilgileri… | Ctrl+I | Modelin başarımını, eğitim ortamını ve karışıklık matrisini gösterir |
| Model > Model Klasörünü Aç | | Modelin kaydedildiği klasörü Dosya Gezgini'nde açar |
| Yardım > Hakkında… | F1 | Uygulama, veri seti ve model lisansları |

- Görüntüyü ya da bir klasörü pencereye sürükleyip bırakmak da yeterlidir: görüntü sınıflandırılır, klasör toplu tahmin edilir. Deneme için `VeriSeti\Test` klasöründeki görüntüleri kullanabilirsiniz (dosya açma penceresi bu klasörde açılır).
- Toplu tahminde görüntü bir sınıf adını taşıyan klasördeyse (ör. `Test\Muz\…`) o ad gerçek sınıf sayılır; satırda *Doğru* / *Yanlış* yazar ve altta klasör adlarına göre doğruluk hesaplanır. Yanlış tahminler kırmızı, güveni düşük tahminler turuncu, okunamayan dosyalar gri gösterilir.
- Listeden bir satır seçilince o görüntü ve bütün sınıfların olasılıkları üstteki bölmelerde gösterilir.

### Kendi veri setinizle eğitme

Eğitim penceresindeki **Gözat…** ile başka bir klasör seçebilirsiniz. Her sınıfın görüntüleri, sınıfın adını taşıyan ayrı bir klasörde olmalıdır:

```
Hayvanlar\
    Egitim\Kedi\*.jpg   Egitim\Kopek\*.jpg   Egitim\Kus\*.jpg
    Test\Kedi\*.jpg     Test\Kopek\*.jpg     Test\Kus\*.jpg
```

`Test` klasörü yoksa her sınıfın görüntülerinin beşte biri teste ayrılır; `Egitim` klasörü de yoksa sınıf klasörlerinin doğrudan seçilen klasörde olduğu kabul edilir. En az 2 sınıf ve sınıf başına en az 5 görüntü gerekir. Desteklenen biçimler: `.jpg`, `.jpeg`, `.png`, `.bmp`, `.gif`.

## Özellikler

**Asgari gereksinimler**

- En az 2 kategorili etiketli görüntü veri setiyle kod üzerinden model eğitimi (örnek veri setinde 6 kategori).
- Kullanıcının seçtiği görüntünün PictureBox'ta (`GoruntuKutusu`) gösterilmesi ve tahmin edilen kategorinin gösterilmesi.
- Tahmin edilen etiketle birlikte güven skorunun (yüzde ve ilerleme çubuğu) gösterilmesi.
- Geçersiz/eksik dosya ve eksik model durumlarında anlaşılır hata mesajları (bkz. *Hata Yönetimi*).

**İsteğe bağlı geliştirmeler**

- 3'ten fazla kategori: örnek veri setinde 6 kategori; kendi veri setinizle istediğiniz kadar.
- Bütün sınıfların olasılıklarının büyükten küçüğe çubuklu listeyle gösterilmesi.
- Bir klasördeki bütün görüntülerin toplu tahmini (ilerleme çubuğu, durdurma, klasör adlarına göre doğruluk).
- Toplu tahmin sonuçlarının CSV dosyasına kaydedilmesi.

**Ek ayrıntılar**

- Uygulama içinden model eğitimi: veri seti özeti, ilerleme, test doğruluğu, log kaybı ve karışıklık matrisi.
- Model Bilgileri penceresi: kaydedilen modelin başarımı, eğitim ortamı ve karışıklık matrisi.
- Düşük güven uyarısı: model emin değilse görüntünün tanıdığı sınıflardan biri olmayabileceği söylenir.
- Görüntü ve klasörler için sürükle-bırak; menü kısayolları.
- Model yükleme, tahmin ve toplu tahmin arka planda çalışır; arayüz donmaz. İş sürerken pencere kapatılırsa iş durdurulur ve pencere iş bittikten sonra kapanır.
- Kalıcı model: eğitilen model bilgisayarda saklanır, uygulama her açılışta yeniden eğitmez.

## Verilerin Saklandığı Yer

Eğitilen model depoya değil, bilgisayardaki kullanıcı klasörüne yazılır (**Model > Model Klasörünü Aç** ile açılabilir):

```
%LocalAppData%\YMH219-ImageClassifier\
    meyve-modeli.zip    (ML.NET modeli; MobileNetV2 ağı da içindedir)
    meyve-modeli.json   (sınıflar, görüntü sayıları, test doğruluğu, karışıklık matrisi, eğitim tarihi ve ortamı)
```

Modeli silmek için bu klasörü silmeniz yeterlidir; uygulama bir sonraki açılışta yeniden eğitmeyi önerir.

## Hata Yönetimi

| Durum | Uygulamanın davranışı |
|---|---|
| Eğitilmiş model yok (ilk açılış) | "Model bulunamadı" sorusu (Evet → eğitim penceresi); Sonuç bölmesinde ve durum çubuğunda model gerektiği yazar. Görüntü açılırsa gösterilir, tahmin yerine modeli eğitmek isteyip istemediğiniz sorulur. |
| Model dosyası bozuk ya da uyumsuz | "Model okunamadı" mesajı (dosya yolu ve ayrıntıyla); uygulama kapanmaz, yeniden eğitim önerilir |
| MobileNetV2 ONNX dosyası yok | Eğitim başlamaz; "Eğitim başarısız" mesajında dosyanın beklendiği yol yazar |
| Seçilen dosya yok | "Görüntü açılamadı: Dosya bulunamadı." |
| Dosya görüntü değil ya da bozuk | "Görüntü açılamadı: Dosya bir görüntü değil ya da bozuk." Önceki görüntü ve tahmin ekranda kalır. |
| Desteklenmeyen dosya sürüklendi | Bırakma kabul edilmez (imleç yasak işaretine döner) |
| Toplu tahminde okunamayan dosya | İşlem durmaz; dosya gri *Hata* satırı olarak listelenir ve özette sayılır |
| Klasörde görüntü yok ya da klasör okunamıyor | Açıklayıcı mesaj; erişim izni olmayan alt klasörler atlanır |
| Veri setinde 2'den az sınıf ya da sınıf başına 5'ten az görüntü | Eğitim penceresinde açıklama; **Eğitimi Başlat** kapalı kalır |
| Veri setinde okunamayan görüntü | Eğitim durur, hangi dosyanın okunamadığı gösterilir; önceki model korunur |
| Eğitim sürerken pencere kapatılmak istendi | Bilgi mesajı; eğitim bitene kadar pencere açık kalır (yarım model kaydedilmez) |
| CSV kaydedilemedi (izin, kilitli dosya) | Hata mesajı |
| Düşük güven (< %75) | Uyarı simgesiyle "Model emin değil" açıklaması; tahmin turuncu yazılır |

## Ekran Görüntüleri

![Tek görüntü sınıflandırma: tahmin, güven çubuğu ve bütün sınıfların olasılıkları](screenshots/tek-tahmin.png)

![Test klasörünün toplu tahmini: 120 görüntü, seçili satır üstte gösteriliyor](screenshots/toplu-tahmin.png)

![Model eğitme penceresi: veri seti, ilerleme, test doğruluğu ve karışıklık matrisi](screenshots/egitim.png)

![Modelin tanımadığı bir meyve (çilek): düşük güven uyarısı](screenshots/dusuk-guven.png)

![Karışık klasör: bilinmeyen sınıf, düşük güven ve okunamayan dosya](screenshots/toplu-karisik.png)

![Model Bilgileri penceresi](screenshots/model-bilgileri.png)

![İlk açılış: eğitilmiş model bulunamadı](screenshots/model-yok.png)

![Görüntü olmayan bir dosya seçildiğinde gösterilen hata](screenshots/hata.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Örnek veri seti beyaz zemin üzerinde çekilmiş meyve görüntülerinden oluşur. Karmaşık arka planlı gerçek fotoğraflarda doğruluk düşebilir; bu durumda modeli kendi fotoğraflarınızla eğitmek gerekir.
- Model yalnızca eğitildiği sınıfları bilir; başka bir nesnenin görüntüsünü de bu sınıflardan birine koyar. Düşük güven uyarısı bunu çoğu zaman yakalar ama her zaman değil.
- MobileNetV2 dondurulmuş bir özellik çıkarıcı olarak kullanılır; ağın kendisi ince ayarla eğitilmez.
- Yalnızca CPU kullanılır; GPU desteği eklenmedi (bu boyuttaki bir veri seti için gerekmez).
- ONNX Runtime'ın yerel kitaplıkları nedeniyle proje x64 olarak derlenir.
- ML.NET eğitimi yarıda iptal etme imkânı vermediği için eğitim penceresinde durdurma düğmesi yoktur; örnek veri setiyle eğitim birkaç saniye sürer.
- Güven, modelin sınıflar arasında dağıttığı olasılıktır; modelin bilmediği bir nesne için de yüksek çıkabilir.

## Lisanslar

- `Kaynaklar/mobilenetv2-7.onnx`: ONNX Model Zoo, Apache License 2.0 (`Kaynaklar/LICENSE-mobilenetv2.txt`)
- `VeriSeti/`: Fruits-360, Mihai Oltean, CC BY-SA 4.0 (`VeriSeti/KAYNAK.md`)

## Öğrenci

Ad Soyad - Öğrenci No
