namespace YMH219_ImageClassifier.Modeller;

/// <summary>Bir sınıf ve modelin görüntüye o sınıf için verdiği olasılık (0–1).</summary>
public sealed record SinifOlasiligi(string Sinif, float Olasilik);
