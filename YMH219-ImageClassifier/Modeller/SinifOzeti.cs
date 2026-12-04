namespace YMH219_ImageClassifier.Modeller;

/// <summary>Veri setindeki bir sınıfın eğitim ve test görüntüsü sayısı.</summary>
public sealed record SinifOzeti(string Ad, int EgitimSayisi, int TestSayisi);
