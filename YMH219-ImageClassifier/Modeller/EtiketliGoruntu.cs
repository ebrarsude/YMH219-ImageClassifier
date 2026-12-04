namespace YMH219_ImageClassifier.Modeller;

/// <summary>Sınıfı (etiketi) bilinen bir görüntü dosyası.</summary>
/// <param name="Yol">Görüntü dosyasının tam yolu.</param>
/// <param name="Etiket">Görüntünün sınıfı; veri setinde bulunduğu klasörün adıdır.</param>
public sealed record EtiketliGoruntu(string Yol, string Etiket);
