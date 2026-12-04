using System.Diagnostics;
using Microsoft.ML;
using Microsoft.ML.Data;
using YMH219_ImageClassifier.GoruntuIsleme;
using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Servisler.MlNet;

/// <summary>
/// Kaydedilmiş ML.NET modeliyle tahmin yapar. ML.NET'in <c>PredictionEngine</c> nesnesi iş parçacığı güvenli
/// olmadığından tahminler bir kilitle sıraya konur.
/// </summary>
public sealed class MlNetGoruntuSiniflandirici : IGoruntuSiniflandirici
{
    private readonly object _kilit = new();
    private readonly ITransformer _model;
    private readonly PredictionEngine<GoruntuSatiri, TahminSatiri> _motor;
    private readonly string[] _siniflar;

    private MlNetGoruntuSiniflandirici(ITransformer model, PredictionEngine<GoruntuSatiri, TahminSatiri> motor, string[] siniflar, ModelOzeti? ozet)
    {
        _model = model;
        _motor = motor;
        _siniflar = siniflar;
        Ozet = ozet;
    }

    public IReadOnlyList<string> Siniflar => _siniflar;

    public ModelOzeti? Ozet { get; }

    /// <exception cref="ModelOkunamadiHatasi">Model dosyası bozuksa ya da bu uygulamanın modeli değilse.</exception>
    internal static MlNetGoruntuSiniflandirici Yukle(string modelDosyasi, ModelOzeti? ozet)
    {
        MLContext ml = new();
        ITransformer model;
        PredictionEngine<GoruntuSatiri, TahminSatiri> motor;
        try
        {
            model = ml.Model.Load(modelDosyasi, out DataViewSchema _);
            motor = ml.Model.CreatePredictionEngine<GoruntuSatiri, TahminSatiri>(model);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            // ML.NET bozuk ya da uyumsuz dosyalarda farklı türde hatalar verir; hepsi tek bir açıklamayla gösterilir.
            throw new ModelOkunamadiHatasi(modelDosyasi, ex.Message, ex);
        }

        string[] siniflar = SinifAdlariniOku(motor);
        if (siniflar.Length == 0)
        {
            motor.Dispose();
            (model as IDisposable)?.Dispose();
            throw new ModelOkunamadiHatasi(modelDosyasi, "Modelde sınıf adları bulunamadı.");
        }
        return new MlNetGoruntuSiniflandirici(model, motor, siniflar, ozet);
    }

    /// <summary>Sınıf adları, puan sütununun "SlotNames" bilgisinde puanlarla aynı sırada saklanır.</summary>
    private static string[] SinifAdlariniOku(PredictionEngine<GoruntuSatiri, TahminSatiri> motor)
    {
        VBuffer<ReadOnlyMemory<char>> adlar = default;
        motor.OutputSchema[MlNetSutunlari.Puanlar].Annotations.GetValue("SlotNames", ref adlar);
        return adlar.DenseValues().Select(ad => ad.ToString()).ToArray();
    }

    public TahminSonucu Siniflandir(string goruntuYolu)
    {
        Stopwatch sure = Stopwatch.StartNew();
        float[] pikseller = MobileNetGirdisi.Hazirla(goruntuYolu);

        TahminSatiri cikti;
        lock (_kilit)
            cikti = _motor.Predict(new GoruntuSatiri { Pikseller = pikseller });

        IEnumerable<SinifOlasiligi> olasiliklar = _siniflar.Zip(cikti.Puanlar, (sinif, puan) => new SinifOlasiligi(sinif, puan));
        return new TahminSonucu(olasiliklar, sure.Elapsed);
    }

    /// <summary>Tahmin motorunu ve modeli bırakır (ONNX oturumu ve modelin geçici kopyası da silinir).</summary>
    public void Dispose()
    {
        lock (_kilit)
        {
            _motor.Dispose();
            (_model as IDisposable)?.Dispose();
        }
    }
}
