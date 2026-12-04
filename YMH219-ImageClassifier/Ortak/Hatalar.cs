namespace YMH219_ImageClassifier.Ortak;

/// <summary>
/// Uygulamanın kullanıcıya açıklayarak gösterdiği hataların temel sınıfı. Arayüz bu türü yakalayıp
/// mesajını gösterir; beklenmeyen hatalar ayrıca ele alınır.
/// </summary>
public class SiniflandiriciHatasi : Exception
{
    public SiniflandiriciHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
    }
}

/// <summary>Gereken bir model dosyası (eğitilmiş model ya da ONNX özellik çıkarıcı) bulunamadı.</summary>
public class ModelBulunamadiHatasi : SiniflandiriciHatasi
{
    public ModelBulunamadiHatasi(string dosyaYolu, string aciklama) : base(aciklama + "\n" + dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
    }

    public string DosyaYolu { get; }
}

/// <summary>Model dosyası var ama okunamadı: bozuk ya da bu uygulamanın modeli değil.</summary>
public class ModelOkunamadiHatasi : SiniflandiriciHatasi
{
    public ModelOkunamadiHatasi(string dosyaYolu, string ayrinti, Exception? icHata = null)
        : base("Model dosyası okunamadı; dosya bozuk ya da bu uygulamanın modeli değil. Modeli yeniden eğitebilirsiniz.\n" +
               dosyaYolu + "\n\nAyrıntı: " + ayrinti, icHata)
    {
        DosyaYolu = dosyaYolu;
    }

    public string DosyaYolu { get; }
}

/// <summary>Seçilen dosya yok, okunamıyor ya da bir görüntü değil.</summary>
public class GecersizGoruntuHatasi : SiniflandiriciHatasi
{
    public GecersizGoruntuHatasi(string dosyaYolu, string neden, Exception? icHata = null) : base(neden + "\n" + dosyaYolu, icHata)
    {
        DosyaYolu = dosyaYolu;
        Neden = neden;
    }

    public string DosyaYolu { get; }

    /// <summary>Dosya yolu olmadan kısa açıklama, ör. "Dosya bulunamadı."</summary>
    public string Neden { get; }
}

/// <summary>Seçilen klasör eğitim için uygun bir veri seti değil.</summary>
public class VeriSetiHatasi : SiniflandiriciHatasi
{
    public VeriSetiHatasi(string mesaj) : base(mesaj)
    {
    }
}
