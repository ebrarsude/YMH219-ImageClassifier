namespace YMH219_ImageClassifier.Modeller;

/// <summary>Eğitimin hangi aşamada olduğu ve aşamanın ne kadarının bittiği.</summary>
/// <param name="Asama">1'den başlayan aşama numarası.</param>
/// <param name="AsamaSayisi">Toplam aşama sayısı.</param>
/// <param name="Aciklama">Aşamanın kullanıcıya gösterilen adı.</param>
/// <param name="Tamamlanan">Aşamada işlenen öğe sayısı.</param>
/// <param name="Toplam">Aşamadaki öğe sayısı; bilinmiyorsa 0.</param>
public sealed record EgitimIlerlemesi(int Asama, int AsamaSayisi, string Aciklama, int Tamamlanan, int Toplam)
{
    /// <summary>Bütün eğitimin yaklaşık yüzdesi (0–100).</summary>
    public int Yuzde
    {
        get
        {
            double asamaIci = Toplam <= 0 ? 0 : Math.Min(1.0, Tamamlanan / (double)Toplam);
            return (int)Math.Round((Asama - 1 + asamaIci) * 100.0 / AsamaSayisi);
        }
    }

    public override string ToString() =>
        "Aşama " + Asama + "/" + AsamaSayisi + ": " + Aciklama + (Toplam > 0 ? " (" + Tamamlanan + " / " + Toplam + ")" : "");
}
