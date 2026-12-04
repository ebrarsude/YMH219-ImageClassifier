using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Arayuz;

/// <summary>Eğitilmiş modelin özetini (başarım, veri, ortam) ve test karışıklık matrisini gösterir.</summary>
public partial class ModelBilgisiFormu : Form
{
    public ModelBilgisiFormu(ModelOzeti ozet, string modelDosyasi)
    {
        InitializeComponent();
        Ekle("Model dosyası", modelDosyasi);
        Ekle("Eğitim tarihi", TurkceBicim.Tarih(ozet.EgitimTarihi));
        Ekle("Sınıflar", ozet.Siniflar.Count + ": " + string.Join(", ", ozet.Siniflar));
        Ekle("Eğitim görüntüsü", ozet.EgitimGoruntuSayisi.ToString());
        Ekle("Test görüntüsü", ozet.TestGoruntuSayisi.ToString());
        Ekle("Test doğruluğu", TurkceBicim.Yuzde(ozet.TestDogrulugu));
        Ekle("Sınıf ortalaması", TurkceBicim.Yuzde(ozet.MakroDogruluk));
        Ekle("Log kaybı", TurkceBicim.Sayi(ozet.LogKaybi, "0.0000"));
        Ekle("Eğitim süresi", TurkceBicim.Sayi(ozet.EgitimSuresiSaniye, "0.0") + " sn");
        Ekle("Veri seti", ozet.VeriSeti);
        Ekle("Yöntem", ozet.Yontem);
        Ekle("Ortam", ozet.Ortam);
        txtMatris.Text = MatrisMetni(ozet);
    }

    private void Ekle(string ozellik, string deger)
    {
        lvBilgiler.Items.Add(new ListViewItem(new[] { ozellik, deger }));
    }

    private static string MatrisMetni(ModelOzeti ozet)
    {
        if (ozet.Siniflar.Count == 0)
            return "Karışıklık matrisi bu model için kayıtlı değil.";
        try
        {
            KarisiklikMatrisi matris = new(ozet.Siniflar, ozet.MatrisSayilari);
            return matris.Tablo().Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        }
        catch (ArgumentException)
        {
            return "Karışıklık matrisi bu model için kayıtlı değil.";
        }
    }
}
