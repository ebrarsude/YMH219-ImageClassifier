using System.Runtime.InteropServices;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.GoruntuIsleme;

/// <summary>Görüntü dosyalarını açar; desteklenen dosya türlerini bilir.</summary>
public static class GoruntuDosyasi
{
    /// <summary>EXIF "Orientation" etiketi: fotoğrafın çekildiği yönü saklar.</summary>
    private const int YonEtiketi = 0x0112;

    public const string AcmaFiltresi =
        "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar (*.*)|*.*";

    public static readonly IReadOnlyList<string> Uzantilar = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

    public static bool DesteklenirMi(string yol) => Uzantilar.Contains(Path.GetExtension(yol).ToLowerInvariant());

    /// <summary>
    /// Görüntüyü dosyayı kilitlemeden açar ve telefon fotoğraflarındaki döndürme bilgisini uygular.
    /// </summary>
    /// <exception cref="GecersizGoruntuHatasi">Dosya yoksa, okunamıyorsa ya da bir görüntü değilse.</exception>
    public static Bitmap Ac(string yol)
    {
        if (!File.Exists(yol))
            throw new GecersizGoruntuHatasi(yol, "Dosya bulunamadı.");

        try
        {
            // Image.FromFile dosyayı görüntü kullanıldığı sürece kilitler; bayt dizisinden açmak bunu önler.
            using MemoryStream akis = new(File.ReadAllBytes(yol));
            using Image resim = Image.FromStream(akis);
            YonuDuzelt(resim);
            return new Bitmap(resim);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GecersizGoruntuHatasi(yol, "Dosya okunamadı: " + ex.Message, ex);
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException or ExternalException)
        {
            // GDI+ görüntü olmayan ya da bozuk dosyalarda bu hatalardan birini verir.
            throw new GecersizGoruntuHatasi(yol, "Dosya bir görüntü değil ya da bozuk.", ex);
        }
    }

    private static void YonuDuzelt(Image resim)
    {
        if (!resim.PropertyIdList.Contains(YonEtiketi))
            return;

        byte[]? deger = resim.GetPropertyItem(YonEtiketi)?.Value;
        if (deger == null || deger.Length < 2)
            return;

        RotateFlipType? donus = BitConverter.ToUInt16(deger, 0) switch
        {
            2 => RotateFlipType.RotateNoneFlipX,
            3 => RotateFlipType.Rotate180FlipNone,
            4 => RotateFlipType.Rotate180FlipX,
            5 => RotateFlipType.Rotate90FlipX,
            6 => RotateFlipType.Rotate90FlipNone,
            7 => RotateFlipType.Rotate270FlipX,
            8 => RotateFlipType.Rotate270FlipNone,
            _ => null
        };
        if (donus.HasValue)
            resim.RotateFlip(donus.Value);
    }
}
