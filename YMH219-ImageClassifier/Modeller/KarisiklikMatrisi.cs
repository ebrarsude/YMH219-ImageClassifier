using System.Text;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Modeller;

/// <summary>
/// Karışıklık matrisi: satırlar gerçek sınıf, sütunlar modelin tahmini. Köşegen doğru tahminleri,
/// köşegen dışı hücreler hangi sınıfların birbiriyle karıştırıldığını gösterir.
/// </summary>
public sealed class KarisiklikMatrisi
{
    private readonly int[][] _sayilar;

    public KarisiklikMatrisi(IReadOnlyList<string> siniflar, int[][]? sayilar = null)
    {
        Siniflar = siniflar;
        _sayilar = sayilar ?? siniflar.Select(_ => new int[siniflar.Count]).ToArray();
        if (_sayilar.Length != siniflar.Count || _sayilar.Any(satir => satir.Length != siniflar.Count))
            throw new ArgumentException("Matrisin boyutu sınıf sayısıyla uyuşmuyor.", nameof(sayilar));
    }

    public IReadOnlyList<string> Siniflar { get; }

    public void Ekle(string gercek, string tahmin)
    {
        int g = IndeksBul(gercek);
        int t = IndeksBul(tahmin);
        if (g >= 0 && t >= 0)
            _sayilar[g][t]++;
    }

    public int Sayi(int gercek, int tahmin) => _sayilar[gercek][tahmin];

    /// <summary>Dosyaya yazmak için sayıların kopyası.</summary>
    public int[][] Kopya() => _sayilar.Select(satir => (int[])satir.Clone()).ToArray();

    /// <summary>Sınıfın test görüntülerinden doğru tahmin edilenlerin oranı (0–1).</summary>
    public double SinifDogrulugu(int sinif)
    {
        int toplam = _sayilar[sinif].Sum();
        return toplam == 0 ? 0 : _sayilar[sinif][sinif] / (double)toplam;
    }

    /// <summary>Eşit aralıklı yazı tipiyle okunacak tablo.</summary>
    public string Tablo()
    {
        const string Kose = "Gerçek \\ Tahmin";
        int enUzunAd = Siniflar.Max(s => s.Length);
        int ilkSutun = Math.Max(Kose.Length, enUzunAd) + 2;
        int sutun = Math.Max(7, enUzunAd + 2);

        StringBuilder sb = new();
        sb.Append(Kose.PadRight(ilkSutun));
        foreach (string sinif in Siniflar)
            sb.Append(sinif.PadLeft(sutun));
        sb.AppendLine("Doğruluk".PadLeft(11));

        for (int g = 0; g < Siniflar.Count; g++)
        {
            sb.Append(Siniflar[g].PadRight(ilkSutun));
            for (int t = 0; t < Siniflar.Count; t++)
                sb.Append(_sayilar[g][t].ToString().PadLeft(sutun));
            sb.AppendLine(TurkceBicim.Yuzde(SinifDogrulugu(g)).PadLeft(11));
        }
        return sb.ToString();
    }

    private int IndeksBul(string sinif)
    {
        for (int i = 0; i < Siniflar.Count; i++)
        {
            if (Siniflar[i] == sinif)
                return i;
        }
        return -1;
    }
}
