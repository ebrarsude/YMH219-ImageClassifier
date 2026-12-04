using System.Text;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Modeller;

/// <summary>Eğitimin sonucu: kaydedilen modelin özeti, karışıklık matrisi ve model dosyasının yeri.</summary>
public sealed class EgitimRaporu
{
    public EgitimRaporu(ModelOzeti ozet, KarisiklikMatrisi matris, string modelDosyasi)
    {
        Ozet = ozet;
        Matris = matris;
        ModelDosyasi = modelDosyasi;
    }

    public ModelOzeti Ozet { get; }

    public KarisiklikMatrisi Matris { get; }

    public string ModelDosyasi { get; }

    /// <summary>Eğitim penceresinde gösterilen metin: önce başarım ve karışıklık matrisi, sonra ortam bilgisi.</summary>
    public string Metin()
    {
        StringBuilder sb = new();
        sb.AppendLine("Test doğruluğu : " + TurkceBicim.Yuzde(Ozet.TestDogrulugu) + "   (sınıf ortalaması " +
                      TurkceBicim.Yuzde(Ozet.MakroDogruluk) + ", log kaybı " + TurkceBicim.Sayi(Ozet.LogKaybi, "0.0000") + ")");
        sb.AppendLine("Veri           : " + Ozet.Siniflar.Count + " sınıf · " + Ozet.EgitimGoruntuSayisi + " eğitim + " +
                      Ozet.TestGoruntuSayisi + " test görüntüsü · eğitim " + TurkceBicim.Sayi(Ozet.EgitimSuresiSaniye, "0.0") + " sn");
        sb.AppendLine();
        sb.AppendLine("Karışıklık matrisi (satır: gerçek sınıf, sütun: modelin tahmini):");
        sb.Append(Matris.Tablo());
        sb.AppendLine();
        sb.AppendLine("Ortam          : " + Ozet.Ortam);
        sb.Append("Model dosyası  : " + ModelDosyasi);
        return sb.ToString();
    }
}
