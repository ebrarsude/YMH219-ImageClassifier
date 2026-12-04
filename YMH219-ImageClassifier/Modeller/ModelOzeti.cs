namespace YMH219_ImageClassifier.Modeller;

/// <summary>
/// Eğitilen modelle birlikte saklanan özet: sınıflar, görüntü sayıları, test başarımı, karışıklık matrisi ve
/// eğitim ortamı. Model dosyasının yanına JSON olarak yazılır; "Model Bilgileri" penceresi buradan okur.
/// </summary>
public sealed class ModelOzeti
{
    public List<string> Siniflar { get; set; } = new();

    public int EgitimGoruntuSayisi { get; set; }

    public int TestGoruntuSayisi { get; set; }

    /// <summary>Test görüntülerinde doğru tahmin oranı (0–1).</summary>
    public double TestDogrulugu { get; set; }

    /// <summary>Sınıf başına doğruluğun ortalaması (0–1).</summary>
    public double MakroDogruluk { get; set; }

    public double LogKaybi { get; set; }

    public double EgitimSuresiSaniye { get; set; }

    public DateTime EgitimTarihi { get; set; }

    public string VeriSeti { get; set; } = "";

    public string Yontem { get; set; } = "";

    public string Ortam { get; set; } = "";

    /// <summary>Test karışıklık matrisi: [gerçek sınıf][tahmin edilen sınıf].</summary>
    public int[][] MatrisSayilari { get; set; } = Array.Empty<int[]>();
}
