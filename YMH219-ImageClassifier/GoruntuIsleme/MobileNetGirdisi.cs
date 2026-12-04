using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace YMH219_ImageClassifier.GoruntuIsleme;

/// <summary>
/// Bir görüntüyü MobileNetV2'nin girdisine çevirir. Ağ ImageNet ile eğitilirken görüntüler bu biçimde
/// hazırlandığı için aynı adımlar uygulanır:
/// <list type="number">
/// <item>Ortadan kare kırpılır ve 224×224 piksele küçültülür.</item>
/// <item>Renk değerleri 0–1 aralığına ölçeklenir.</item>
/// <item>Her kanaldan ImageNet ortalaması çıkarılıp standart sapmaya bölünür.</item>
/// <item>Değerler kanal kanal sıralanır: önce bütün R, sonra G, sonra B (CHW düzeni).</item>
/// </list>
/// </summary>
public static class MobileNetGirdisi
{
    public const int Kenar = 224;
    public const int DegerSayisi = 3 * Kenar * Kenar;

    private static readonly float[] Ortalama = { 0.485f, 0.456f, 0.406f };
    private static readonly float[] StandartSapma = { 0.229f, 0.224f, 0.225f };

    /// <exception cref="Ortak.GecersizGoruntuHatasi">Dosya yoksa, okunamıyorsa ya da bir görüntü değilse.</exception>
    public static float[] Hazirla(string dosyaYolu)
    {
        using Bitmap resim = GoruntuDosyasi.Ac(dosyaYolu);
        return Hazirla(resim);
    }

    public static float[] Hazirla(Image resim)
    {
        using Bitmap kare = KareyeKucult(resim);
        return Normallestir(kare);
    }

    /// <summary>Ortadan kare kırpar ve 224×224'e küçültür; saydam bölgeler beyaz zemine oturtulur.</summary>
    private static Bitmap KareyeKucult(Image resim)
    {
        int kisaKenar = Math.Min(resim.Width, resim.Height);
        Rectangle kaynak = new((resim.Width - kisaKenar) / 2, (resim.Height - kisaKenar) / 2, kisaKenar, kisaKenar);

        Bitmap kare = new(Kenar, Kenar, PixelFormat.Format24bppRgb);
        using Graphics g = Graphics.FromImage(kare);
        g.Clear(Color.White);
        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(resim, new Rectangle(0, 0, Kenar, Kenar), kaynak, GraphicsUnit.Pixel);
        return kare;
    }

    private static float[] Normallestir(Bitmap kare)
    {
        float[] degerler = new float[DegerSayisi];
        const int Duzlem = Kenar * Kenar;

        BitmapData veri = kare.LockBits(new Rectangle(0, 0, Kenar, Kenar), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        try
        {
            byte[] satir = new byte[Math.Abs(veri.Stride)];
            for (int y = 0; y < Kenar; y++)
            {
                Marshal.Copy(IntPtr.Add(veri.Scan0, y * veri.Stride), satir, 0, satir.Length);
                for (int x = 0; x < Kenar; x++)
                {
                    // 24 bitlik bitmap'te her piksel mavi, yeşil, kırmızı sırasıyla saklanır.
                    int i = y * Kenar + x;
                    degerler[i] = (satir[x * 3 + 2] / 255f - Ortalama[0]) / StandartSapma[0];
                    degerler[Duzlem + i] = (satir[x * 3 + 1] / 255f - Ortalama[1]) / StandartSapma[1];
                    degerler[2 * Duzlem + i] = (satir[x * 3] / 255f - Ortalama[2]) / StandartSapma[2];
                }
            }
        }
        finally
        {
            kare.UnlockBits(veri);
        }
        return degerler;
    }
}
