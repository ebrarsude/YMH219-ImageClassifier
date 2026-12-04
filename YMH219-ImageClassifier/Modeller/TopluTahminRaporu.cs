using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Modeller;

/// <summary>Bir klasördeki görüntülerin toplu tahmin sonucu.</summary>
public sealed class TopluTahminRaporu
{
    public TopluTahminRaporu(string klasor, IReadOnlyList<TopluTahminSatiri> satirlar, bool iptalEdildi)
    {
        Klasor = klasor;
        Satirlar = satirlar;
        IptalEdildi = iptalEdildi;
    }

    public string Klasor { get; }

    public IReadOnlyList<TopluTahminSatiri> Satirlar { get; }

    /// <summary>Kullanıcı işlemi yarıda durdurdu mu?</summary>
    public bool IptalEdildi { get; }

    public int OkunamayanSayisi => Satirlar.Count(s => s.Hata != null);

    /// <summary>Gerçek etiketi bilinen (bir sınıf klasöründe bulunan) görüntü sayısı.</summary>
    public int EtiketliSayisi => Satirlar.Count(s => s.Dogru.HasValue);

    public int DogruSayisi => Satirlar.Count(s => s.Dogru == true);

    /// <summary>Kısa özet, ör. "120 görüntü · klasör adlarına göre doğruluk %100,0 (120/120)".</summary>
    public string Ozet()
    {
        string ozet = Satirlar.Count + " görüntü";
        if (EtiketliSayisi > 0)
            ozet += " · klasör adlarına göre doğruluk " + TurkceBicim.Yuzde(DogruSayisi / (double)EtiketliSayisi) +
                    " (" + DogruSayisi + "/" + EtiketliSayisi + ")";
        if (OkunamayanSayisi > 0)
            ozet += " · " + OkunamayanSayisi + " dosya okunamadı";
        if (IptalEdildi)
            ozet += " · durduruldu";
        return ozet;
    }
}
