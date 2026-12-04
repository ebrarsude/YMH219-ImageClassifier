using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;
using YMH219_ImageClassifier.Servisler;

namespace YMH219_ImageClassifier.Arayuz;

/// <summary>
/// Model eğitme penceresi: veri setini denetleyip özetler, eğitimi arka planda çalıştırır, ilerlemeyi ve test
/// sonucunu (doğruluk, karışıklık matrisi) gösterir. Eğitimi <see cref="IModelEgitici"/> yapar.
/// </summary>
public partial class EgitimFormu : Form
{
    private static readonly Color HataRengi = Color.FromArgb(192, 0, 0);

    private readonly IModelEgitici _egitici;
    private readonly VeriSetiOkuyucu _okuyucu;
    private VeriSeti? _veriSeti;
    private bool _egitimSuruyor;

    public EgitimFormu(IModelEgitici egitici, VeriSetiOkuyucu okuyucu, string veriSetiKlasoru)
    {
        _egitici = egitici;
        _okuyucu = okuyucu;
        InitializeComponent();
        txtKlasor.Text = veriSetiKlasoru;
        lblOrtam.Text = "Ortam: " + CalismaOrtami.Aciklama();
        txtRapor.Text = "Eğitim bittiğinde test doğruluğu ve karışıklık matrisi burada gösterilir.";
    }

    /// <summary>Pencere açıkken bir model başarıyla eğitilip kaydedildi mi?</summary>
    public bool ModelEgitildi { get; private set; }

    private void EgitimFormu_Shown(object sender, EventArgs e)
    {
        VeriSetiniOku(txtKlasor.Text);
    }

    private void btnGozat_Click(object sender, EventArgs e)
    {
        using FolderBrowserDialog pencere = new() { Description = "Veri seti klasörünü seçin (her sınıf ayrı bir alt klasörde olmalı)" };
        if (Directory.Exists(txtKlasor.Text))
            pencere.SelectedPath = txtKlasor.Text;
        if (pencere.ShowDialog(this) == DialogResult.OK)
            VeriSetiniOku(pencere.SelectedPath);
    }

    private void VeriSetiniOku(string klasor)
    {
        txtKlasor.Text = klasor;
        lvSiniflar.Items.Clear();
        _veriSeti = null;
        try
        {
            VeriSeti veriSeti = _okuyucu.Oku(klasor);
            foreach (SinifOzeti sinif in veriSeti.SinifOzetleri())
                lvSiniflar.Items.Add(new ListViewItem(new[] { sinif.Ad, sinif.EgitimSayisi.ToString(), sinif.TestSayisi.ToString() }));

            lblVeriOzeti.ForeColor = SystemColors.ControlText;
            lblVeriOzeti.Text = veriSeti.Siniflar.Count + " sınıf\n" + veriSeti.Egitim.Count + " eğitim + " + veriSeti.Test.Count +
                                " test görüntüsü\n\n" + (veriSeti.TestEgitimdenAyrildi
                                    ? "Test klasörü bulunamadı; her sınıfın görüntülerinin beşte biri teste ayrıldı."
                                    : "Sınıf adları klasör adlarından alınır. Test görüntüleri eğitimde kullanılmaz.");
            _veriSeti = veriSeti;
        }
        catch (VeriSetiHatasi ex)
        {
            lblVeriOzeti.ForeColor = HataRengi;
            lblVeriOzeti.Text = ex.Message;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            lblVeriOzeti.ForeColor = HataRengi;
            lblVeriOzeti.Text = "Klasör okunamadı: " + ex.Message;
        }
        KomutlariGuncelle();
    }

    private async void btnEgit_Click(object sender, EventArgs e)
    {
        VeriSeti? veriSeti = _veriSeti;
        if (veriSeti == null || _egitimSuruyor)
            return;

        _egitimSuruyor = true;
        KomutlariGuncelle();
        pbEgitim.Value = 0;
        txtRapor.Clear();
        lblAsama.Text = "Eğitim başlıyor…";
        Progress<EgitimIlerlemesi> ilerleme = new(durum =>
        {
            pbEgitim.Value = Math.Max(0, Math.Min(100, durum.Yuzde));
            lblAsama.Text = durum.ToString();
        });

        try
        {
            EgitimRaporu rapor = await Task.Run(() => _egitici.Egit(veriSeti, ilerleme));
            ModelEgitildi = true;
            pbEgitim.Value = 100;
            lblAsama.Text = "Eğitim tamamlandı: test doğruluğu " + TurkceBicim.Yuzde(rapor.Ozet.TestDogrulugu) + ". Model kaydedildi.";
            txtRapor.Text = rapor.Metin().Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            btnKapat.Text = "&Modeli Kullan";
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            lblAsama.Text = "Eğitim başarısız oldu.";
            MessageBox.Show(this, HataMetni(ex), "Eğitim başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _egitimSuruyor = false;
            KomutlariGuncelle();
        }
    }

    /// <summary>
    /// ML.NET, veri okunurken oluşan hataları kendi hatalarının içine sarar; kullanıcıya anlamlı mesajı göstermek
    /// için iç hatalara da bakılır.
    /// </summary>
    private static string HataMetni(Exception hata)
    {
        for (Exception? e = hata; e != null; e = e.InnerException)
        {
            if (e is GecersizGoruntuHatasi goruntu)
                return "Veri setindeki bir görüntü okunamadı: " + goruntu.Neden + "\n" + goruntu.DosyaYolu +
                       "\n\nDosyayı düzeltip ya da veri setinden çıkarıp eğitimi yeniden başlatın.";
            if (e is SiniflandiriciHatasi bilinen)
                return bilinen.Message;
            if (e is IOException or UnauthorizedAccessException)
                return "Dosya işlemi başarısız oldu: " + e.Message;
        }
        return "Eğitim sırasında beklenmeyen bir hata oluştu:\n" + hata.Message;
    }

    private void KomutlariGuncelle()
    {
        btnEgit.Enabled = _veriSeti != null && !_egitimSuruyor;
        btnGozat.Enabled = !_egitimSuruyor;
        btnKapat.Enabled = !_egitimSuruyor;
    }

    private void btnKapat_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void EgitimFormu_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!_egitimSuruyor)
            return;
        e.Cancel = true;
        MessageBox.Show(this, "Eğitim sürüyor. Yarıda kesilirse model kaydedilmez; lütfen bitmesini bekleyin.", "Eğitim sürüyor",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
