using System.Text;
using System.Text.Json;
using Microsoft.ML;
using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Servisler.MlNet;

/// <summary>
/// Eğitilmiş ML.NET modelini (.zip) ve özetini (.json) diskte saklar. Model dosyasının içinde MobileNetV2
/// ağı da bulunur; model açılırken ONNX dosyasına ayrıca gerek kalmaz.
/// </summary>
public sealed class MlNetModelDeposu : IModelDeposu
{
    private static readonly JsonSerializerOptions JsonSecenekleri = new() { WriteIndented = true };

    public MlNetModelDeposu(string modelDosyasi, string ozetDosyasi)
    {
        ModelDosyasi = modelDosyasi;
        OzetDosyasi = ozetDosyasi;
    }

    public string ModelDosyasi { get; }

    public string OzetDosyasi { get; }

    public bool ModelVar => File.Exists(ModelDosyasi);

    public ModelOzeti? OzetiOku()
    {
        if (!File.Exists(OzetDosyasi))
            return null;
        try
        {
            return JsonSerializer.Deserialize<ModelOzeti>(File.ReadAllText(OzetDosyasi));
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            // Özet isteğe bağlıdır; okunamazsa model yine kullanılabilir.
            return null;
        }
    }

    public IGoruntuSiniflandirici Ac()
    {
        if (!ModelVar)
            throw new ModelBulunamadiHatasi(ModelDosyasi, "Eğitilmiş model bulunamadı:");
        return MlNetGoruntuSiniflandirici.Yukle(ModelDosyasi, OzetiOku());
    }

    /// <summary>
    /// Eğitilen modeli ve özetini kaydeder. Model önce geçici bir dosyaya yazılıp sonra asıl dosyanın yerine
    /// taşınır; kayıt yarıda kalırsa eski model bozulmaz.
    /// </summary>
    internal void Kaydet(MLContext ml, ITransformer model, DataViewSchema girdiSemasi, ModelOzeti ozet)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ModelDosyasi))!);
        string gecici = ModelDosyasi + ".yeni";
        ml.Model.Save(model, girdiSemasi, gecici);
        if (File.Exists(ModelDosyasi))
            File.Delete(ModelDosyasi);
        File.Move(gecici, ModelDosyasi);
        File.WriteAllText(OzetDosyasi, JsonSerializer.Serialize(ozet, JsonSecenekleri), new UTF8Encoding(false));
    }
}
