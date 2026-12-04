using YMH219_ImageClassifier.Modeller;

namespace YMH219_ImageClassifier.Servisler;

/// <summary>Eğitilmiş modelin saklandığı yer: modelin olup olmadığını bilir, modeli ve özetini açar.</summary>
public interface IModelDeposu
{
    /// <summary>Eğitilmiş model dosyasının tam yolu.</summary>
    string ModelDosyasi { get; }

    bool ModelVar { get; }

    /// <summary>Modelin özetini okur; özet dosyası yoksa ya da okunamıyorsa null döner.</summary>
    ModelOzeti? OzetiOku();

    /// <summary>Modeli yükler ve tahmine hazır bir sınıflandırıcı döndürür.</summary>
    /// <exception cref="Ortak.ModelBulunamadiHatasi">Model dosyası yoksa.</exception>
    /// <exception cref="Ortak.ModelOkunamadiHatasi">Model dosyası bozuksa ya da uyumsuzsa.</exception>
    IGoruntuSiniflandirici Ac();
}
