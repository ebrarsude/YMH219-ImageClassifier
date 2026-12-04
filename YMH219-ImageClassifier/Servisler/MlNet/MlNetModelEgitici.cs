using System.Diagnostics;
using Microsoft.ML;
using Microsoft.ML.Data;
using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Servisler.MlNet;

/// <summary>
/// Modeli kodla eğitir (aktarımlı öğrenme). ImageNet ile önceden eğitilmiş MobileNetV2 ağı, ML.NET boru hattında
/// ONNX adımı olarak her görüntüden 1000 sayılık bir özellik vektörü çıkarır; bu özelliklerle ML.NET'in
/// L-BFGS maksimum entropi (çok sınıflı lojistik regresyon) sınıflandırıcısı eğitilir. Böylece az sayıda
/// görüntüyle ve yalnızca işlemciyle saniyeler içinde eğitim yapılabilir.
/// </summary>
public sealed class MlNetModelEgitici : IModelEgitici
{
    private const int AsamaSayisi = 3;
    private const string Yontem = "MobileNetV2 (ONNX, ImageNet) özellikleri + ML.NET L-BFGS maksimum entropi";

    private readonly string _onnxModeli;
    private readonly MlNetModelDeposu _depo;

    public MlNetModelEgitici(string onnxModeli, MlNetModelDeposu depo)
    {
        _onnxModeli = onnxModeli;
        _depo = depo;
    }

    public EgitimRaporu Egit(VeriSeti veriSeti, IProgress<EgitimIlerlemesi>? ilerleme = null)
    {
        if (!File.Exists(_onnxModeli))
            throw new ModelBulunamadiHatasi(_onnxModeli,
                "Özellik çıkarıcı model (MobileNetV2, ONNX) bulunamadı. Dosya projedeki Kaynaklar klasöründe olmalıdır:");

        Stopwatch sure = Stopwatch.StartNew();
        MLContext ml = new(seed: 1);

        IDataView egitimVerisi = ml.Data.LoadFromEnumerable(
            Satirlar(veriSeti.Egitim, 1, "Görüntüler hazırlanıyor ve özellikler çıkarılıyor", ilerleme));
        ITransformer model = BoruHatti(ml).Fit(egitimVerisi);
        try
        {
            KarisiklikMatrisi matris = new(veriSeti.Siniflar);
            MulticlassClassificationMetrics olcum = Degerlendir(ml, model, veriSeti, matris, ilerleme);

            ilerleme?.Report(new EgitimIlerlemesi(3, AsamaSayisi, "Model kaydediliyor", 0, 0));
            ModelOzeti ozet = new()
            {
                Siniflar = veriSeti.Siniflar.ToList(),
                EgitimGoruntuSayisi = veriSeti.Egitim.Count,
                TestGoruntuSayisi = veriSeti.Test.Count,
                TestDogrulugu = olcum.MicroAccuracy,
                MakroDogruluk = olcum.MacroAccuracy,
                LogKaybi = olcum.LogLoss,
                EgitimSuresiSaniye = Math.Round(sure.Elapsed.TotalSeconds, 1),
                EgitimTarihi = DateTime.Now,
                VeriSeti = veriSeti.Ad + " (" + veriSeti.Siniflar.Count + " sınıf" +
                           (veriSeti.TestEgitimdenAyrildi ? ", test görüntüleri eğitimden ayrıldı" : "") + ")",
                Yontem = Yontem,
                Ortam = CalismaOrtami.Aciklama(),
                MatrisSayilari = matris.Kopya()
            };
            _depo.Kaydet(ml, model, egitimVerisi.Schema, ozet);

            ilerleme?.Report(new EgitimIlerlemesi(AsamaSayisi, AsamaSayisi, "Tamamlandı", 1, 1));
            return new EgitimRaporu(ozet, matris, _depo.ModelDosyasi);
        }
        finally
        {
            // Eğitimde açılan ONNX oturumu bırakılır; kaydedilen model daha sonra ayrıca yüklenir.
            (model as IDisposable)?.Dispose();
        }
    }

    /// <summary>
    /// 1) Sınıf adını anahtara çevir  2) MobileNetV2 ile özellik çıkar  3) Özellikleri belleğe al
    /// 4) Özellikleri ölçekle  5) Sınıflandırıcıyı eğit  6) Tahmin edilen anahtarı yeniden sınıf adına çevir.
    /// </summary>
    private IEstimator<ITransformer> BoruHatti(MLContext ml)
    {
        return ml.Transforms.Conversion.MapValueToKey(MlNetSutunlari.EtiketAnahtari, MlNetSutunlari.Etiket)
            .Append(ml.Transforms.ApplyOnnxModel(MlNetSutunlari.OnnxCiktisi, MlNetSutunlari.OnnxGirdisi, _onnxModeli))
            .AppendCacheCheckpoint(ml)
            .Append(ml.Transforms.NormalizeMeanVariance(MlNetSutunlari.Ozellikler, MlNetSutunlari.OnnxCiktisi))
            .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy(MlNetSutunlari.EtiketAnahtari, MlNetSutunlari.Ozellikler))
            .Append(ml.Transforms.Conversion.MapKeyToValue(MlNetSutunlari.TahminEdilenEtiket, MlNetSutunlari.TahminAnahtari));
    }

    /// <summary>
    /// Test görüntülerini bir kez işler: büyük piksel sütunu atılır ve ölçüm ile karışıklık matrisi için gereken
    /// sütunların hepsi aynı geçişte belleğe alınır (aksi hâlde görüntüler her sütun için yeniden işlenirdi).
    /// </summary>
    private static MulticlassClassificationMetrics Degerlendir(MLContext ml, ITransformer model, VeriSeti veriSeti,
        KarisiklikMatrisi matris, IProgress<EgitimIlerlemesi>? ilerleme)
    {
        IDataView test = ml.Data.LoadFromEnumerable(Satirlar(veriSeti.Test, 2, "Test görüntüleri değerlendiriliyor", ilerleme));
        IDataView tahminler = model.Transform(test);
        IDataView kucuk = ml.Transforms.DropColumns(MlNetSutunlari.OnnxGirdisi).Fit(tahminler).Transform(tahminler);
        IDataView onbellek = ml.Data.Cache(kucuk, MlNetSutunlari.Etiket, MlNetSutunlari.EtiketAnahtari, MlNetSutunlari.Puanlar,
            MlNetSutunlari.TahminAnahtari, MlNetSutunlari.TahminEdilenEtiket);

        MulticlassClassificationMetrics olcum = ml.MulticlassClassification.Evaluate(onbellek, MlNetSutunlari.EtiketAnahtari,
            MlNetSutunlari.Puanlar, MlNetSutunlari.TahminAnahtari);
        foreach (DegerlendirmeSatiri satir in ml.Data.CreateEnumerable<DegerlendirmeSatiri>(onbellek, reuseRowObject: false))
            matris.Ekle(satir.Etiket, satir.Tahmin);
        return olcum;
    }

    /// <summary>Görüntüleri ML.NET satırlarına çevirir; her görüntü hazırlandığında ilerleme bildirilir.</summary>
    private static IEnumerable<EgitimSatiri> Satirlar(IReadOnlyList<EtiketliGoruntu> goruntuler, int asama, string aciklama,
        IProgress<EgitimIlerlemesi>? ilerleme)
    {
        int hazirlanan = 0;
        void Bildir()
        {
            int sayi = Interlocked.Increment(ref hazirlanan);
            ilerleme?.Report(new EgitimIlerlemesi(asama, AsamaSayisi, aciklama, sayi, goruntuler.Count));
        }
        return goruntuler.Select(goruntu => new EgitimSatiri(goruntu, Bildir));
    }
}
