using YMH219_ImageClassifier.GoruntuIsleme;
using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Servisler;

/// <summary>
/// Bir klasördeki görüntüleri sırayla sınıflandırır. Görüntü bir sınıf adını taşıyan klasördeyse
/// (ör. Test\Muz\...) o ad gerçek etiket sayılır ve doğruluk hesaplanır.
/// </summary>
public sealed class TopluTahminServisi
{
    private readonly IGoruntuSiniflandirici _siniflandirici;

    public TopluTahminServisi(IGoruntuSiniflandirici siniflandirici)
    {
        _siniflandirici = siniflandirici;
    }

    /// <summary>Klasördeki görüntü dosyalarını bulur; erişim izni olmayan alt klasörler atlanır.</summary>
    public static IReadOnlyList<string> GoruntuleriBul(string klasor, bool altKlasorler)
    {
        EnumerationOptions secenekler = new() { RecurseSubdirectories = altKlasorler, IgnoreInaccessible = true };
        return Directory.EnumerateFiles(klasor, "*", secenekler)
            .Where(GoruntuDosyasi.DesteklenirMi)
            .OrderBy(d => d, StringComparer.CurrentCulture)
            .ToList();
    }

    /// <summary>
    /// Dosyaları sırayla sınıflandırır. Her sonuç hazır olduğunda <paramref name="ilerleme"/> ile bildirilir;
    /// okunamayan dosyalar işlemi durdurmaz, satırda hata olarak yer alır.
    /// </summary>
    public TopluTahminRaporu TahminEt(string klasor, IReadOnlyList<string> dosyalar, IProgress<TopluTahminSatiri>? ilerleme = null,
        CancellationToken iptal = default)
    {
        List<TopluTahminSatiri> satirlar = new();
        foreach (string dosya in dosyalar)
        {
            if (iptal.IsCancellationRequested)
                return new TopluTahminRaporu(klasor, satirlar, iptalEdildi: true);

            TopluTahminSatiri satir = SatirOlustur(klasor, dosya);
            satirlar.Add(satir);
            ilerleme?.Report(satir);
        }
        return new TopluTahminRaporu(klasor, satirlar, iptalEdildi: false);
    }

    private TopluTahminSatiri SatirOlustur(string klasor, string dosya)
    {
        string goreliYol = GoreliYol(klasor, dosya);
        string? gercek = GercekEtiket(dosya);
        try
        {
            return new TopluTahminSatiri(dosya, goreliYol, gercek, _siniflandirici.Siniflandir(dosya), null);
        }
        catch (GecersizGoruntuHatasi hata)
        {
            return new TopluTahminSatiri(dosya, goreliYol, gercek, null, hata.Neden);
        }
    }

    private string? GercekEtiket(string dosya)
    {
        string klasorAdi = Path.GetFileName(Path.GetDirectoryName(dosya) ?? "");
        return _siniflandirici.Siniflar.FirstOrDefault(s => string.Equals(s, klasorAdi, StringComparison.CurrentCultureIgnoreCase));
    }

    private static string GoreliYol(string kok, string dosya)
    {
        string tamKok = Path.GetFullPath(kok).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        string tamDosya = Path.GetFullPath(dosya);
        return tamDosya.StartsWith(tamKok, StringComparison.OrdinalIgnoreCase) ? tamDosya.Substring(tamKok.Length) : Path.GetFileName(dosya);
    }
}
