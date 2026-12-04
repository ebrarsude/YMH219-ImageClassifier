using YMH219_ImageClassifier.Modeller;

namespace YMH219_ImageClassifier.Servisler;

/// <summary>
/// Eğitilmiş bir modelle görüntü sınıflandıran nesne. Arayüz ve toplu tahmin servisi yalnızca bu arayüzü
/// tanır; ML.NET'e özgü ayrıntılar <see cref="MlNet.MlNetGoruntuSiniflandirici"/> sınıfındadır.
/// </summary>
public interface IGoruntuSiniflandirici : IDisposable
{
    /// <summary>Modelin tanıdığı sınıflar.</summary>
    IReadOnlyList<string> Siniflar { get; }

    /// <summary>Modelle birlikte kaydedilen özet; özet dosyası yoksa null.</summary>
    ModelOzeti? Ozet { get; }

    /// <summary>Görüntü dosyasını sınıflandırır.</summary>
    /// <exception cref="Ortak.GecersizGoruntuHatasi">Dosya yoksa, okunamıyorsa ya da bir görüntü değilse.</exception>
    TahminSonucu Siniflandir(string goruntuYolu);
}
