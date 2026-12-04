using Microsoft.ML.Data;
using YMH219_ImageClassifier.GoruntuIsleme;
using YMH219_ImageClassifier.Modeller;

namespace YMH219_ImageClassifier.Servisler.MlNet;

/// <summary>Tahmin için modele verilen satır: hazırlanmış pikseller. Tahminde etiket bilinmez, boş bırakılır.</summary>
internal sealed class GoruntuSatiri
{
    public string Etiket { get; set; } = "";

    [ColumnName(MlNetSutunlari.OnnxGirdisi)]
    [VectorType(MobileNetGirdisi.DegerSayisi)]
    public float[] Pikseller { get; set; } = Array.Empty<float>();
}

/// <summary>Modelin bir görüntü için ürettiği satır.</summary>
internal sealed class TahminSatiri
{
    [ColumnName(MlNetSutunlari.TahminEdilenEtiket)]
    public string Etiket { get; set; } = "";

    /// <summary>Her sınıfın olasılığı; sıra, modeldeki sınıf sırasıdır.</summary>
    [ColumnName(MlNetSutunlari.Puanlar)]
    public float[] Puanlar { get; set; } = Array.Empty<float>();
}

/// <summary>
/// Eğitimde veri setindeki bir görüntü. Pikseller ancak ML.NET bu sütunu okuduğunda hazırlanır; böylece
/// yalnızca etiketlerin okunduğu geçişlerde görüntüler boşuna açılmaz ve hepsi aynı anda bellekte durmaz.
/// </summary>
internal sealed class EgitimSatiri
{
    private readonly EtiketliGoruntu _goruntu;
    private readonly Action _okununca;

    public EgitimSatiri(EtiketliGoruntu goruntu, Action okununca)
    {
        _goruntu = goruntu;
        _okununca = okununca;
    }

    public string Etiket => _goruntu.Etiket;

    [ColumnName(MlNetSutunlari.OnnxGirdisi)]
    [VectorType(MobileNetGirdisi.DegerSayisi)]
    public float[] Pikseller
    {
        get
        {
            float[] pikseller = MobileNetGirdisi.Hazirla(_goruntu.Yol);
            _okununca();
            return pikseller;
        }
    }
}

/// <summary>Değerlendirmede tahmini gerçek etiketle karşılaştırmak için okunan satır.</summary>
internal sealed class DegerlendirmeSatiri
{
    public string Etiket { get; set; } = "";

    [ColumnName(MlNetSutunlari.TahminEdilenEtiket)]
    public string Tahmin { get; set; } = "";
}
