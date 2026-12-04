using System.Globalization;
using System.Text;
using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Servisler;

/// <summary>
/// Toplu tahmin sonuçlarını CSV dosyasına yazar. Türkçe Excel'de virgül ondalık ayırıcı olduğundan alanlar
/// noktalı virgülle ayrılır; Türkçe karakterler doğru görünsün diye dosya UTF-8 imzasıyla (BOM) yazılır.
/// </summary>
public sealed class CsvSonucYazici
{
    private const char Ayirici = ';';

    public static string DosyaAdiOner(DateTime zaman) => "tahminler_" + zaman.ToString("yyyy-MM-dd_HHmm", CultureInfo.InvariantCulture) + ".csv";

    public void Yaz(string dosyaYolu, TopluTahminRaporu rapor)
    {
        File.WriteAllText(dosyaYolu, Metin(rapor), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public string Metin(TopluTahminRaporu rapor)
    {
        StringBuilder sb = new();
        SatirEkle(sb, "Dosya", "Gerçek sınıf", "Tahmin", "Güven (%)", "Sonuç", "İkinci tahmin", "Hata");
        foreach (TopluTahminSatiri satir in rapor.Satirlar)
        {
            TahminSonucu? sonuc = satir.Sonuc;
            SinifOlasiligi? ikinci = sonuc?.IkinciTahmin;
            SatirEkle(sb,
                satir.GoreliYol,
                satir.GercekEtiket ?? "",
                sonuc?.Etiket ?? "",
                sonuc == null ? "" : TurkceBicim.Sayi(sonuc.Guven * 100, "0.0"),
                satir.Dogru switch { true => "Doğru", false => "Yanlış", null => "" },
                ikinci == null ? "" : ikinci.Sinif + " (" + TurkceBicim.Yuzde(ikinci.Olasilik) + ")",
                satir.Hata ?? "");
        }
        return sb.ToString();
    }

    private static void SatirEkle(StringBuilder sb, params string[] alanlar)
    {
        sb.Append(string.Join(Ayirici.ToString(), alanlar.Select(Kacisla))).Append("\r\n");
    }

    /// <summary>Ayırıcı, tırnak ya da satır sonu içeren alanları tırnak içine alır.</summary>
    private static string Kacisla(string alan)
    {
        if (alan.IndexOfAny(new[] { Ayirici, '"', '\n', '\r' }) < 0)
            return alan;
        return "\"" + alan.Replace("\"", "\"\"") + "\"";
    }
}
