using System.Globalization;

namespace YMH219_ImageClassifier.Ortak;

/// <summary>Sayıların arayüzde ve dosyalarda Türkçe biçimde yazılması (ör. %97,4).</summary>
public static class TurkceBicim
{
    public static readonly CultureInfo Kultur = new("tr-TR");

    /// <summary>0–1 arası bir oranı tek ondalıkla yüzde olarak yazar: 0,974 → "%97,4".</summary>
    public static string Yuzde(double oran) => "%" + (oran * 100).ToString("0.0", Kultur);

    public static string Sayi(double deger, string bicim) => deger.ToString(bicim, Kultur);

    public static string Tarih(DateTime zaman) => zaman.ToString("dd.MM.yyyy HH:mm", Kultur);
}
