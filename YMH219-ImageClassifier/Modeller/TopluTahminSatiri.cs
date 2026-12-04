namespace YMH219_ImageClassifier.Modeller;

/// <summary>Toplu tahminde bir dosyanın sonucu.</summary>
/// <param name="DosyaYolu">Dosyanın tam yolu.</param>
/// <param name="GoreliYol">Seçilen klasöre göre yol, ör. "Muz\muz_004.jpg".</param>
/// <param name="GercekEtiket">Dosyanın klasörünün adı modelin bir sınıfıysa o sınıf; değilse null.</param>
/// <param name="Sonuc">Tahmin; dosya okunamadıysa null.</param>
/// <param name="Hata">Dosya okunamadıysa nedeni.</param>
public sealed record TopluTahminSatiri(string DosyaYolu, string GoreliYol, string? GercekEtiket, TahminSonucu? Sonuc, string? Hata)
{
    /// <summary>Gerçek etiket biliniyorsa tahmin doğru mu; bilinmiyorsa null.</summary>
    public bool? Dogru => GercekEtiket == null || Sonuc == null ? null : Sonuc.Etiket == GercekEtiket;
}
