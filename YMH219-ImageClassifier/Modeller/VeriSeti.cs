namespace YMH219_ImageClassifier.Modeller;

/// <summary>
/// Eğitim ve test görüntüleri. <see cref="Servisler.VeriSetiOkuyucu"/> tarafından klasör yapısından oluşturulur;
/// sınıf adları eğitim görüntülerinin etiketlerinden çıkarılır.
/// </summary>
public sealed class VeriSeti
{
    public VeriSeti(string kok, IReadOnlyList<EtiketliGoruntu> egitim, IReadOnlyList<EtiketliGoruntu> test, bool testEgitimdenAyrildi)
    {
        Kok = kok;
        Egitim = egitim;
        Test = test;
        TestEgitimdenAyrildi = testEgitimdenAyrildi;
        Siniflar = egitim.Select(g => g.Etiket).Distinct().OrderBy(s => s, StringComparer.CurrentCulture).ToList();
    }

    /// <summary>Veri seti klasörü.</summary>
    public string Kok { get; }

    /// <summary>Klasörün adı, ör. "VeriSeti".</summary>
    public string Ad => Path.GetFileName(Kok.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

    public IReadOnlyList<EtiketliGoruntu> Egitim { get; }

    /// <summary>Modelin eğitimde görmediği, doğruluğun ölçüldüğü görüntüler.</summary>
    public IReadOnlyList<EtiketliGoruntu> Test { get; }

    public IReadOnlyList<string> Siniflar { get; }

    /// <summary>Test klasörü olmadığı için test görüntüleri eğitim görüntülerinden mi ayrıldı?</summary>
    public bool TestEgitimdenAyrildi { get; }

    public IReadOnlyList<SinifOzeti> SinifOzetleri()
    {
        return Siniflar
            .Select(s => new SinifOzeti(s, Egitim.Count(g => g.Etiket == s), Test.Count(g => g.Etiket == s)))
            .ToList();
    }
}
