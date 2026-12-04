using YMH219_ImageClassifier.Modeller;

namespace YMH219_ImageClassifier.Servisler;

/// <summary>Bir veri setiyle model eğitip kaydeden nesne.</summary>
public interface IModelEgitici
{
    /// <summary>Modeli eğitir, test görüntüleriyle değerlendirir ve model deposuna kaydeder.</summary>
    /// <param name="veriSeti">Eğitim ve test görüntüleri.</param>
    /// <param name="ilerleme">Eğitim ilerledikçe aşama bilgisi bildirilir (isteğe bağlı).</param>
    /// <exception cref="Ortak.ModelBulunamadiHatasi">Özellik çıkarıcı ONNX dosyası yoksa.</exception>
    EgitimRaporu Egit(VeriSeti veriSeti, IProgress<EgitimIlerlemesi>? ilerleme = null);
}
