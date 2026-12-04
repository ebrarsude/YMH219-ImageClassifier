namespace YMH219_ImageClassifier.Modeller;

/// <summary>Bir görüntünün sınıflandırma sonucu: bütün sınıfların olasılıkları ve tahminin süresi.</summary>
public sealed class TahminSonucu
{
    /// <summary>
    /// En yüksek olasılık bu değerin altındaysa model "emin değil" sayılır. Örnek veri setinde test görüntülerinin
    /// en düşük güveni %90'ın üzerindeyken, modelin hiç görmediği bir meyve (çilek) %55–65 güvenle "Elma" tahmin
    /// edildi; sınır bu iki durumu ayıracak biçimde seçildi.
    /// </summary>
    public const float DusukGuvenSiniri = 0.75f;

    public TahminSonucu(IEnumerable<SinifOlasiligi> olasiliklar, TimeSpan sure)
    {
        Olasiliklar = olasiliklar.OrderByDescending(o => o.Olasilik).ToList();
        if (Olasiliklar.Count == 0)
            throw new ArgumentException("En az bir sınıfın olasılığı gerekir.", nameof(olasiliklar));
        Sure = sure;
    }

    /// <summary>Bütün sınıfların olasılıkları, büyükten küçüğe sıralı.</summary>
    public IReadOnlyList<SinifOlasiligi> Olasiliklar { get; }

    public TimeSpan Sure { get; }

    /// <summary>Tahmin edilen sınıf: olasılığı en yüksek olan.</summary>
    public string Etiket => Olasiliklar[0].Sinif;

    /// <summary>Tahmin edilen sınıfın olasılığı (0–1).</summary>
    public float Guven => Olasiliklar[0].Olasilik;

    /// <summary>Model emin değil: görüntü tanıdığı sınıflardan hiçbirine ait olmayabilir.</summary>
    public bool EminDegil => Guven < DusukGuvenSiniri;

    public SinifOlasiligi? IkinciTahmin => Olasiliklar.Count > 1 ? Olasiliklar[1] : null;
}
