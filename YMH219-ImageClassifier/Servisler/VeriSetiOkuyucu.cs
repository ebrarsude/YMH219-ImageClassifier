using YMH219_ImageClassifier.GoruntuIsleme;
using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Servisler;

/// <summary>
/// Klasör yapısından etiketli veri seti okur. Her alt klasörün adı bir sınıftır:
/// <code>
/// VeriSeti\
///     Egitim\Elma\*.jpg   Egitim\Muz\*.jpg   ...
///     Test\Elma\*.jpg     Test\Muz\*.jpg     ...
/// </code>
/// Test klasörü yoksa her sınıfın görüntülerinin beşte biri teste ayrılır; Egitim klasörü de yoksa sınıf
/// klasörlerinin doğrudan seçilen klasörde olduğu kabul edilir.
/// </summary>
public sealed class VeriSetiOkuyucu
{
    public const string EgitimKlasoru = "Egitim";
    public const string TestKlasoru = "Test";

    public VeriSetiOkuyucu(int sinifBasinaEnAzGoruntu = 5)
    {
        SinifBasinaEnAzGoruntu = sinifBasinaEnAzGoruntu;
    }

    public int SinifBasinaEnAzGoruntu { get; }

    /// <exception cref="VeriSetiHatasi">Klasör yoksa ya da eğitim için yeterli sınıf/görüntü yoksa.</exception>
    public VeriSeti Oku(string kok)
    {
        if (!Directory.Exists(kok))
            throw new VeriSetiHatasi("Veri seti klasörü bulunamadı:\n" + kok);

        string egitimKoku = Path.Combine(kok, EgitimKlasoru);
        string? testKoku = Path.Combine(kok, TestKlasoru);
        if (!Directory.Exists(egitimKoku))
        {
            egitimKoku = kok;
            testKoku = null;
        }

        List<EtiketliGoruntu> egitim = KlasoruTara(egitimKoku);
        List<string> siniflar = egitim.Select(g => g.Etiket).Distinct().ToList();
        if (siniflar.Count < 2)
            throw new VeriSetiHatasi("Eğitim için görüntü içeren en az iki sınıf klasörü gerekir. Bulunan: " + siniflar.Count +
                                     "\nHer sınıfın görüntülerini (.jpg, .png, .bmp, .gif) o sınıfın adını taşıyan bir klasöre koyun.");

        List<string> azOlanlar = siniflar.Where(s => egitim.Count(g => g.Etiket == s) < SinifBasinaEnAzGoruntu).ToList();
        if (azOlanlar.Count > 0)
            throw new VeriSetiHatasi("Her sınıf için en az " + SinifBasinaEnAzGoruntu + " eğitim görüntüsü gerekir. Yetersiz sınıflar: " +
                                     string.Join(", ", azOlanlar));

        // Eğitimde olmayan bir sınıfın test görüntüleri değerlendirilemez.
        List<EtiketliGoruntu> test = testKoku != null && Directory.Exists(testKoku)
            ? KlasoruTara(testKoku).Where(g => siniflar.Contains(g.Etiket)).ToList()
            : new List<EtiketliGoruntu>();

        if (test.Count > 0)
            return new VeriSeti(kok, egitim, test, testEgitimdenAyrildi: false);

        // Test klasörü yok: her sınıfın her beşinci görüntüsü teste ayrılır.
        List<EtiketliGoruntu> kalanlar = new();
        foreach (IGrouping<string, EtiketliGoruntu> sinif in egitim.GroupBy(g => g.Etiket))
        {
            int sira = 0;
            foreach (EtiketliGoruntu goruntu in sinif)
                (sira++ % 5 == 4 ? test : kalanlar).Add(goruntu);
        }
        return new VeriSeti(kok, kalanlar, test, testEgitimdenAyrildi: true);
    }

    private static List<EtiketliGoruntu> KlasoruTara(string klasor)
    {
        return Directory.GetDirectories(klasor)
            .OrderBy(d => d, StringComparer.Ordinal)
            .SelectMany(sinifKlasoru => Directory.GetFiles(sinifKlasoru)
                .Where(GoruntuDosyasi.DesteklenirMi)
                .OrderBy(d => d, StringComparer.Ordinal)
                .Select(dosya => new EtiketliGoruntu(dosya, Path.GetFileName(sinifKlasoru))))
            .ToList();
    }
}
