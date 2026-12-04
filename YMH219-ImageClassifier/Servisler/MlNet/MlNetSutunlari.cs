namespace YMH219_ImageClassifier.Servisler.MlNet;

/// <summary>ML.NET boru hattındaki sütunların adları.</summary>
internal static class MlNetSutunlari
{
    /// <summary>Görüntünün sınıf adı (metin).</summary>
    public const string Etiket = "Etiket";

    /// <summary>Sınıf adının ML.NET'in kullandığı sayısal anahtara çevrilmiş hâli.</summary>
    public const string EtiketAnahtari = "EtiketAnahtari";

    /// <summary>MobileNetV2 ONNX modelinin giriş katmanı: 3×224×224 sayı.</summary>
    public const string OnnxGirdisi = "data";

    /// <summary>MobileNetV2'nin son katmanı: 1000 sayılık özellik vektörü.</summary>
    public const string OnnxCiktisi = "mobilenetv20_output_flatten0_reshape0";

    /// <summary>Ölçeklenmiş özellikler; sınıflandırıcının girdisi.</summary>
    public const string Ozellikler = "Ozellikler";

    /// <summary>Sınıflandırıcının tahmin ettiği anahtar (ML.NET'in sabit adı).</summary>
    public const string TahminAnahtari = "PredictedLabel";

    /// <summary>Her sınıfın olasılığı (ML.NET'in sabit adı).</summary>
    public const string Puanlar = "Score";

    /// <summary>Tahmin edilen anahtarın yeniden sınıf adına çevrilmiş hâli.</summary>
    public const string TahminEdilenEtiket = "TahminEdilenEtiket";
}
