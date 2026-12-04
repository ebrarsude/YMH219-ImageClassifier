using YMH219_ImageClassifier.Arayuz;
using YMH219_ImageClassifier.Ortak;
using YMH219_ImageClassifier.Servisler;
using YMH219_ImageClassifier.Servisler.MlNet;

namespace YMH219_ImageClassifier;

internal static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası. Nesneler burada bir kez oluşturulup birbirine bağlanır: ana pencere servisleri
    /// arayüzleri üzerinden alır ve ML.NET'e doğrudan bağımlı olmaz.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        UygulamaAyarlari ayarlar = UygulamaAyarlari.Varsayilan();
        MlNetModelDeposu modelDeposu = new(ayarlar.ModelDosyasi, ayarlar.ModelOzetiDosyasi);
        MlNetModelEgitici modelEgitici = new(ayarlar.OnnxModeli, modelDeposu);

        Application.Run(new AnaForm(ayarlar, modelDeposu, modelEgitici, new VeriSetiOkuyucu()));
    }
}
