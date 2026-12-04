namespace YMH219_ImageClassifier.Ortak;

/// <summary>
/// Uygulamanın kullandığı dosya ve klasör yolları. <c>Program.Main</c> içinde bir kez oluşturulur ve
/// ihtiyaç duyan sınıflara verilir; böylece yollar tek bir yerde tanımlanır.
/// </summary>
public sealed class UygulamaAyarlari
{
    public const string ModelDosyaAdi = "meyve-modeli.zip";
    public const string ModelOzetiDosyaAdi = "meyve-modeli.json";

    /// <param name="uygulamaKlasoru">Programın çalıştığı klasör (Kaynaklar ve VeriSeti burada bulunur).</param>
    /// <param name="veriKlasoru">Eğitilen modelin kaydedildiği klasör.</param>
    public UygulamaAyarlari(string uygulamaKlasoru, string veriKlasoru)
    {
        OnnxModeli = Path.Combine(uygulamaKlasoru, "Kaynaklar", "mobilenetv2-7.onnx");
        VarsayilanVeriSeti = Path.Combine(uygulamaKlasoru, "VeriSeti");
        VeriKlasoru = veriKlasoru;
        ModelDosyasi = Path.Combine(veriKlasoru, ModelDosyaAdi);
        ModelOzetiDosyasi = Path.Combine(veriKlasoru, ModelOzetiDosyaAdi);
    }

    /// <summary>Çıktı klasöründeki dosyalar ve model için %LocalAppData%\YMH219-ImageClassifier.</summary>
    public static UygulamaAyarlari Varsayilan()
    {
        string yerelVeri = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return new UygulamaAyarlari(AppContext.BaseDirectory, Path.Combine(yerelVeri, "YMH219-ImageClassifier"));
    }

    /// <summary>ImageNet ile önceden eğitilmiş MobileNetV2 (özellik çıkarıcı).</summary>
    public string OnnxModeli { get; }

    /// <summary>Projeyle gelen örnek veri seti (6 meyve sınıfı).</summary>
    public string VarsayilanVeriSeti { get; }

    /// <summary>Örnek veri setinin test görüntüleri; dosya açma pencereleri burada açılır.</summary>
    public string OrnekGoruntuKlasoru => Path.Combine(VarsayilanVeriSeti, "Test");

    public string VeriKlasoru { get; }

    public string ModelDosyasi { get; }

    public string ModelOzetiDosyasi { get; }
}
