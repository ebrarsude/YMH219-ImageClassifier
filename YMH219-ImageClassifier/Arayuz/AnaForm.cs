using System.ComponentModel;
using System.Diagnostics;
using YMH219_ImageClassifier.GoruntuIsleme;
using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;
using YMH219_ImageClassifier.Servisler;

namespace YMH219_ImageClassifier.Arayuz;

/// <summary>
/// Ana pencere. Seçilen görüntüyü gösterir, tahmini ve bütün sınıfların olasılıklarını listeler; bir klasördeki
/// görüntüleri toplu tahmin eder ve model eğitme penceresini açar. Asıl iş servislerde yapılır: pencere ML.NET'i
/// tanımaz, yalnızca <see cref="IModelDeposu"/>, <see cref="IModelEgitici"/> ve <see cref="IGoruntuSiniflandirici"/>
/// arayüzleriyle çalışır.
/// </summary>
public partial class AnaForm : Form
{
    /// <summary>Arka planda süren iş. Aynı anda yalnızca bir iş çalışır; o sırada ilgili komutlar kapalıdır.</summary>
    private enum Is
    {
        Yok,
        ModelYukleme,
        Tahmin,
        TopluTahmin
    }

    private static readonly Color YanlisRengi = Color.FromArgb(192, 0, 0);
    private static readonly Color EminDegilRengi = Color.FromArgb(176, 96, 0);
    private static readonly Bitmap UyariSimgesi = KucukSimge(SystemIcons.Warning);
    private static readonly Bitmap BilgiSimgesi = KucukSimge(SystemIcons.Information);
    private static readonly Bitmap HataSimgesi = KucukSimge(SystemIcons.Error);

    private readonly UygulamaAyarlari _ayarlar;
    private readonly IModelDeposu _modelDeposu;
    private readonly IModelEgitici _modelEgitici;
    private readonly VeriSetiOkuyucu _veriSetiOkuyucu;
    private readonly CsvSonucYazici _csvYazici = new();

    private IGoruntuSiniflandirici? _siniflandirici;
    private string? _modelHatasi;
    private TopluTahminRaporu? _topluRapor;
    private CancellationTokenSource? _topluIptal;
    private Is _calisanIs = Is.Yok;
    private bool _kapatmaIstendi;

    public AnaForm(UygulamaAyarlari ayarlar, IModelDeposu modelDeposu, IModelEgitici modelEgitici, VeriSetiOkuyucu veriSetiOkuyucu)
    {
        _ayarlar = ayarlar;
        _modelDeposu = modelDeposu;
        _modelEgitici = modelEgitici;
        _veriSetiOkuyucu = veriSetiOkuyucu;
        InitializeComponent();

        // Görüntü kutusu ve sonuç listesi de bırakma hedefi olsun: dosya pencerenin her yerine sürüklenebilsin.
        foreach (Control hedef in new Control[] { gkResim, lvToplu })
        {
            hedef.AllowDrop = true;
            hedef.DragEnter += (s, e) => AnaForm_DragEnter(this, e);
            hedef.DragDrop += (s, e) => AnaForm_DragDrop(this, e);
        }
        SonucuTemizle();
    }

    #region Model

    private async void AnaForm_Shown(object sender, EventArgs e)
    {
        await ModeliYukleAsync(eksikseSor: true);
    }

    /// <summary>
    /// Eğitilmiş modeli arka planda yükler. Model yoksa ya da okunamıyorsa kullanıcı bilgilendirilir; uygulama
    /// modelsiz de açık kalır ve Model > Modeli Eğit ile model oluşturulabilir.
    /// </summary>
    private async Task ModeliYukleAsync(bool eksikseSor)
    {
        IsBasladi(Is.ModelYukleme, "Model yükleniyor…");
        lblModel.Text = "Model: yükleniyor";

        IGoruntuSiniflandirici? yeni = null;
        bool eksik = false;
        string? hata = null;
        try
        {
            yeni = await Task.Run(() => _modelDeposu.Ac());
        }
        catch (ModelBulunamadiHatasi)
        {
            eksik = true;
        }
        catch (SiniflandiriciHatasi ex)
        {
            hata = ex.Message;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            hata = "Model yüklenirken beklenmeyen bir hata oluştu: " + ex.Message;
        }

        _siniflandirici?.Dispose();
        _siniflandirici = yeni;
        _modelHatasi = hata;
        lblModel.Text = yeni != null ? ModelOzetMetni(yeni) : hata != null ? "Model: okunamadı" : "Model: yok";
        IsBitti();
        SonucuTemizle();
        if (_kapatmaIstendi)
            return;

        if (yeni != null)
        {
            Durum("Model hazır: " + string.Join(", ", yeni.Siniflar) + ".");
        }
        else if (eksik)
        {
            Durum("Eğitilmiş model yok. Model > Modeli Eğit ile eğitebilirsiniz.");
            if (eksikseSor && Soru("Eğitilmiş model bulunamadı:\n" + _modelDeposu.ModelDosyasi +
                                   "\n\nProjeyle gelen örnek veri setiyle modeli şimdi eğitmek ister misiniz?", "Model bulunamadı"))
            {
                await EgitimPenceresiniAcAsync();
            }
        }
        else
        {
            Durum("Model dosyası okunamadı. Modeli yeniden eğitin.");
            Hata(hata!, "Model okunamadı");
        }
    }

    private static string ModelOzetMetni(IGoruntuSiniflandirici siniflandirici)
    {
        ModelOzeti? ozet = siniflandirici.Ozet;
        return "Model: " + siniflandirici.Siniflar.Count + " sınıf" + (ozet != null ? " · test " + TurkceBicim.Yuzde(ozet.TestDogrulugu) : "");
    }

    private async void mnuModeliEgit_Click(object sender, EventArgs e)
    {
        await EgitimPenceresiniAcAsync();
    }

    private async Task EgitimPenceresiniAcAsync()
    {
        if (_calisanIs != Is.Yok)
            return;

        bool egitildi;
        using (EgitimFormu pencere = new(_modelEgitici, _veriSetiOkuyucu, _ayarlar.VarsayilanVeriSeti))
        {
            pencere.ShowDialog(this);
            egitildi = pencere.ModelEgitildi;
        }
        if (egitildi)
            await ModeliYukleAsync(eksikseSor: false);
    }

    private void mnuModelBilgileri_Click(object sender, EventArgs e)
    {
        ModelOzeti? ozet = _siniflandirici?.Ozet;
        if (ozet == null)
        {
            Bilgi("Model bilgisi yok. Önce modeli eğitin.", "Model bilgileri");
            return;
        }
        using ModelBilgisiFormu pencere = new(ozet, _modelDeposu.ModelDosyasi);
        pencere.ShowDialog(this);
    }

    private void mnuModelKlasoru_Click(object sender, EventArgs e)
    {
        string klasor = Path.GetDirectoryName(_modelDeposu.ModelDosyasi) ?? "";
        if (!Directory.Exists(klasor))
        {
            Bilgi("Model klasörü henüz oluşturulmadı; model ilk kez eğitildiğinde oluşturulur:\n" + klasor, "Model klasörü");
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo { FileName = klasor, UseShellExecute = true });
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            Hata("Klasör açılamadı:\n" + klasor + "\n\n" + ex.Message, "Model klasörü");
        }
    }

    #endregion

    #region Tek görüntü

    private async void mnuGoruntuAc_Click(object sender, EventArgs e)
    {
        using OpenFileDialog pencere = new() { Title = "Sınıflandırılacak görüntüyü seçin", Filter = GoruntuDosyasi.AcmaFiltresi };
        if (Directory.Exists(_ayarlar.OrnekGoruntuKlasoru))
            pencere.InitialDirectory = _ayarlar.OrnekGoruntuKlasoru;
        if (pencere.ShowDialog(this) == DialogResult.OK)
            await GoruntuyuSiniflandirAsync(pencere.FileName);
    }

    /// <summary>Görüntüyü gösterir ve model varsa sınıflandırır.</summary>
    private async Task GoruntuyuSiniflandirAsync(string yol)
    {
        if (!GoruntuyuGoster(yol, hatayiGoster: true))
            return;

        if (_siniflandirici == null)
        {
            SonucuTemizle();
            Durum("Görüntü açıldı; model olmadığı için tahmin yapılamadı.");
            if (!Soru("Bu görüntüyü sınıflandırmak için eğitilmiş bir model gerekiyor, ancak model yüklenemedi.\n\nModeli şimdi eğitmek ister misiniz?", "Model yok"))
                return;
            await EgitimPenceresiniAcAsync();
            if (_siniflandirici == null)
                return;
        }
        await TahminEtAsync(_siniflandirici, yol);
    }

    private async Task TahminEtAsync(IGoruntuSiniflandirici siniflandirici, string yol)
    {
        IsBasladi(Is.Tahmin, "Tahmin ediliyor: " + Path.GetFileName(yol));
        SonucuTemizle();
        lblTahmin.Text = "Tahmin ediliyor…";
        try
        {
            TahminSonucu sonuc = await Task.Run(() => siniflandirici.Siniflandir(yol));
            SonucuGoster(sonuc);
            Durum(Path.GetFileName(yol) + " → " + sonuc.Etiket + " (" + TurkceBicim.Yuzde(sonuc.Guven) + ")" +
                  (sonuc.EminDegil ? " · model emin değil" : ""));
        }
        catch (GecersizGoruntuHatasi ex)
        {
            SonucuTemizle();
            Durum("Tahmin yapılamadı: " + ex.Neden);
            Hata(ex.Neden + "\n\n" + ex.DosyaYolu, "Tahmin yapılamadı");
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            SonucuTemizle();
            Durum("Tahmin sırasında hata oluştu.");
            Hata("Tahmin sırasında beklenmeyen bir hata oluştu:\n" + ex.Message, "Tahmin yapılamadı");
        }
        finally
        {
            IsBitti();
        }
    }

    /// <summary>Görüntüyü kutuda gösterir. Açılamazsa false döner; istenirse hatayı mesaj kutusuyla bildirir.</summary>
    private bool GoruntuyuGoster(string yol, bool hatayiGoster)
    {
        Bitmap resim;
        try
        {
            resim = GoruntuDosyasi.Ac(yol);
        }
        catch (GecersizGoruntuHatasi ex)
        {
            if (hatayiGoster)
            {
                Durum("Görüntü açılamadı: " + ex.Neden);
                Hata(ex.Neden + "\n\n" + ex.DosyaYolu, "Görüntü açılamadı");
            }
            return false;
        }

        Image? eski = gkResim.Image;
        gkResim.Image = resim;
        eski?.Dispose();
        lblDosya.Text = Path.GetFileName(yol) + "   (" + resim.Width + "×" + resim.Height + " piksel)   " + KisaYol(Path.GetDirectoryName(yol) ?? "");
        return true;
    }

    private void GoruntuyuKaldir(string aciklama)
    {
        Image? eski = gkResim.Image;
        gkResim.Image = null;
        eski?.Dispose();
        lblDosya.Text = aciklama;
    }

    /// <summary>Klasör yolunun son iki parçası, ör. "…\Test\Muz"; tam yol uzun olabileceği için kısaltılır.</summary>
    private static string KisaYol(string klasor)
    {
        string temiz = klasor.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string? ust = Path.GetDirectoryName(temiz);
        if (ust == null || Path.GetDirectoryName(ust) == null)
            return klasor;
        return "…" + Path.DirectorySeparatorChar + Path.GetFileName(ust) + Path.DirectorySeparatorChar + Path.GetFileName(temiz);
    }

    private void SonucuGoster(TahminSonucu sonuc)
    {
        lblTahmin.ForeColor = sonuc.EminDegil ? EminDegilRengi : SystemColors.ControlText;
        lblTahmin.Text = sonuc.Etiket;
        pbGuven.Value = (int)Math.Round(sonuc.Guven * pbGuven.Maximum);
        lblGuven.Text = TurkceBicim.Yuzde(sonuc.Guven);
        olasilikListesi.Goster(sonuc.Olasiliklar);
        lblSure.Text = "Tahmin süresi: " + TurkceBicim.Sayi(sonuc.Sure.TotalMilliseconds, "0") + " ms";
        if (sonuc.EminDegil)
            UyariGoster(UyariSimgesi, "Model emin değil (güven " + TurkceBicim.Yuzde(sonuc.Guven) + ", sınır " +
                                      TurkceBicim.Yuzde(TahminSonucu.DusukGuvenSiniri) + "). Görüntü, modelin tanıdığı sınıflardan hiçbirine ait olmayabilir.");
        else
            pnlUyari.Visible = false;
    }

    /// <summary>Sonuç alanını boşaltır; model yoksa ya da okunamadıysa bunu bildirir.</summary>
    private void SonucuTemizle()
    {
        lblTahmin.ForeColor = SystemColors.ControlText;
        lblTahmin.Text = "—";
        pbGuven.Value = 0;
        lblGuven.Text = "";
        olasilikListesi.Temizle();
        lblSure.Text = "";
        if (_calisanIs == Is.ModelYukleme)
            pnlUyari.Visible = false;
        else if (_siniflandirici == null && _modelHatasi != null)
            UyariGoster(HataSimgesi, "Model dosyası okunamadı; tahmin için modeli yeniden eğitin (Model > Modeli Eğit).");
        else if (_siniflandirici == null)
            UyariGoster(BilgiSimgesi, "Tahmin için eğitilmiş bir model gerekiyor: Model > Modeli Eğit.");
        else
            pnlUyari.Visible = false;
    }

    private void UyariGoster(Bitmap simge, string metin)
    {
        pbUyari.Image = simge;
        lblUyari.Text = metin;
        pnlUyari.Visible = true;
    }

    private static Bitmap KucukSimge(Icon simge)
    {
        using Bitmap buyuk = simge.ToBitmap();
        return new Bitmap(buyuk, new Size(16, 16));
    }

    #endregion

    #region Toplu tahmin

    private async void mnuKlasorTahmin_Click(object sender, EventArgs e)
    {
        using FolderBrowserDialog pencere = new() { Description = "Sınıflandırılacak görüntülerin bulunduğu klasörü seçin" };
        if (Directory.Exists(_ayarlar.OrnekGoruntuKlasoru))
            pencere.SelectedPath = _ayarlar.OrnekGoruntuKlasoru;
        if (pencere.ShowDialog(this) == DialogResult.OK)
            await KlasoruTahminEtAsync(pencere.SelectedPath);
    }

    private async Task KlasoruTahminEtAsync(string klasor)
    {
        if (_siniflandirici == null)
        {
            Uyari("Klasördeki görüntüleri sınıflandırmak için önce modeli eğitmeniz gerekiyor (Model > Modeli Eğit).", "Model yok");
            return;
        }

        bool altKlasorler = mnuAltKlasorler.Checked;
        IReadOnlyList<string> dosyalar;
        try
        {
            dosyalar = TopluTahminServisi.GoruntuleriBul(klasor, altKlasorler);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Hata("Klasör okunamadı:\n" + ex.Message, "Toplu tahmin");
            return;
        }
        if (dosyalar.Count == 0)
        {
            Bilgi("Seçilen klasörde" + (altKlasorler ? " ve alt klasörlerinde" : "") + " görüntü dosyası bulunamadı.\nDesteklenen türler: " +
                  string.Join(", ", GoruntuDosyasi.Uzantilar) + "\n\n" + klasor, "Toplu tahmin");
            return;
        }

        lvToplu.Items.Clear();
        _topluRapor = null;
        grpToplu.Text = "Toplu Tahmin: " + KisaYol(klasor);
        pbIlerleme.Maximum = dosyalar.Count;
        pbIlerleme.Value = 0;
        pbIlerleme.Visible = true;
        lblTopluOzet.Text = "Tahmin ediliyor: 0 / " + dosyalar.Count;

        using CancellationTokenSource iptal = new();
        _topluIptal = iptal;
        IsBasladi(Is.TopluTahmin, dosyalar.Count + " görüntü sınıflandırılıyor…");

        TopluTahminServisi servis = new(_siniflandirici);
        Progress<TopluTahminSatiri> ilerleme = new(SatirEkle);
        try
        {
            TopluTahminRaporu rapor = await Task.Run(() => servis.TahminEt(klasor, dosyalar, ilerleme, iptal.Token));
            _topluRapor = rapor;
            lblTopluOzet.Text = rapor.Ozet();
            Durum("Toplu tahmin " + (rapor.IptalEdildi ? "durduruldu" : "tamamlandı") + ": " + rapor.Ozet());
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            lblTopluOzet.Text = "Toplu tahmin yarıda kaldı.";
            Durum("Toplu tahmin sırasında hata oluştu.");
            Hata("Toplu tahmin sırasında beklenmeyen bir hata oluştu:\n" + ex.Message, "Toplu tahmin");
        }
        finally
        {
            _topluIptal = null;
            pbIlerleme.Visible = false;
            IsBitti();
        }
    }

    /// <summary>Arka plandaki toplu tahminden gelen her sonucu listeye ekler (arayüz iş parçacığında çalışır).</summary>
    private void SatirEkle(TopluTahminSatiri satir)
    {
        TahminSonucu? sonuc = satir.Sonuc;
        ListViewItem oge = new(satir.GoreliYol) { Tag = satir };
        oge.SubItems.Add(satir.GercekEtiket ?? "—");
        oge.SubItems.Add(sonuc?.Etiket ?? "(okunamadı)");
        oge.SubItems.Add(sonuc == null ? "" : TurkceBicim.Yuzde(sonuc.Guven));
        oge.SubItems.Add(sonuc == null ? "Hata" : satir.Dogru switch
        {
            true => "Doğru",
            false => "Yanlış",
            null => sonuc.EminDegil ? "Emin değil" : ""
        });
        oge.SubItems.Add(satir.Hata ?? (sonuc?.IkinciTahmin is SinifOlasiligi ikinci
            ? ikinci.Sinif + " (" + TurkceBicim.Yuzde(ikinci.Olasilik) + ")"
            : ""));

        if (sonuc == null)
            oge.ForeColor = SystemColors.GrayText;
        else if (satir.Dogru == false)
            oge.ForeColor = YanlisRengi;
        else if (sonuc.EminDegil)
            oge.ForeColor = EminDegilRengi;

        lvToplu.Items.Add(oge);
        if (lvToplu.SelectedItems.Count == 0)
            oge.EnsureVisible();
        pbIlerleme.Value = Math.Min(pbIlerleme.Maximum, lvToplu.Items.Count);
        lblTopluOzet.Text = "Tahmin ediliyor: " + lvToplu.Items.Count + " / " + pbIlerleme.Maximum;
    }

    /// <summary>Seçilen satırın görüntüsü ve sonucu üstteki alanda gösterilir.</summary>
    private void lvToplu_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_calisanIs == Is.Tahmin || lvToplu.SelectedItems.Count == 0 || lvToplu.SelectedItems[0].Tag is not TopluTahminSatiri satir)
            return;

        if (!GoruntuyuGoster(satir.DosyaYolu, hatayiGoster: false))
            GoruntuyuKaldir(Path.GetFileName(satir.DosyaYolu) + "   (görüntü açılamadı)");

        if (satir.Sonuc != null)
        {
            SonucuGoster(satir.Sonuc);
        }
        else
        {
            SonucuTemizle();
            lblTahmin.Text = "(okunamadı)";
            UyariGoster(HataSimgesi, "Dosya okunamadı: " + satir.Hata);
        }
        Durum(satir.GoreliYol + (satir.GercekEtiket != null ? " · gerçek sınıf: " + satir.GercekEtiket : ""));
    }

    private void mnuTopluDurdur_Click(object sender, EventArgs e)
    {
        _topluIptal?.Cancel();
        KomutlariGuncelle();
        Durum("Durduruluyor…");
    }

    private void mnuSonuclariKaydet_Click(object sender, EventArgs e)
    {
        TopluTahminRaporu? rapor = _topluRapor;
        if (rapor == null || rapor.Satirlar.Count == 0)
        {
            Bilgi("Kaydedilecek sonuç yok. Önce bir klasörü tahmin edin.", "Sonuçları kaydet");
            return;
        }

        using SaveFileDialog pencere = new()
        {
            Title = "Tahmin sonuçlarını kaydet",
            Filter = "CSV dosyası (*.csv)|*.csv",
            FileName = CsvSonucYazici.DosyaAdiOner(DateTime.Now),
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _csvYazici.Yaz(pencere.FileName, rapor);
            Durum("Sonuçlar kaydedildi: " + pencere.FileName);
            Bilgi(rapor.Satirlar.Count + " satır kaydedildi:\n" + pencere.FileName + "\n\nDosya Excel ile açılabilir.", "Sonuçlar kaydedildi");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Hata("Dosya kaydedilemedi:\n" + ex.Message, "Sonuçları kaydet");
        }
    }

    #endregion

    #region Sürükle-bırak, yardım ve çıkış

    private void AnaForm_DragEnter(object sender, DragEventArgs e)
    {
        string? yol = SuruklenenYol(e);
        bool uygun = yol != null && (Directory.Exists(yol) || GoruntuDosyasi.DesteklenirMi(yol));
        e.Effect = uygun && _calisanIs == Is.Yok ? DragDropEffects.Copy : DragDropEffects.None;
    }

    /// <summary>Görüntü bırakılırsa sınıflandırılır, klasör bırakılırsa toplu tahmin edilir.</summary>
    private async void AnaForm_DragDrop(object sender, DragEventArgs e)
    {
        string? yol = SuruklenenYol(e);
        if (yol == null || _calisanIs != Is.Yok)
            return;

        if (Directory.Exists(yol))
            await KlasoruTahminEtAsync(yol);
        else
            await GoruntuyuSiniflandirAsync(yol);
    }

    private static string? SuruklenenYol(DragEventArgs e)
    {
        if (e.Data == null || !e.Data.GetDataPresent(DataFormats.FileDrop))
            return null;
        return e.Data.GetData(DataFormats.FileDrop) is string[] yollar && yollar.Length > 0 ? yollar[0] : null;
    }

    private void mnuHakkinda_Click(object sender, EventArgs e)
    {
        Bilgi("Görüntü Sınıflandırıcı\nYMH 219 Nesne Tabanlı Programlama · Ek Uygulama Ödevi\n\n" +
              "ML.NET ile görüntü sınıflandırma: ImageNet ile önceden eğitilmiş MobileNetV2 (ONNX) özellikleri ve " +
              "L-BFGS maksimum entropi sınıflandırıcısı. Yalnızca CPU kullanılır.\n\n" +
              "Örnek veri seti: Fruits-360 (Mihai Oltean, CC BY-SA 4.0)\nMobileNetV2: ONNX Model Zoo (Apache 2.0)", "Hakkında");
    }

    private void mnuCikis_Click(object sender, EventArgs e)
    {
        Close();
    }

    #endregion

    #region Durum yönetimi ve mesajlar

    private void IsBasladi(Is yeniIs, string durum)
    {
        _calisanIs = yeniIs;
        Durum(durum);
        KomutlariGuncelle();
    }

    private void IsBitti()
    {
        _calisanIs = Is.Yok;
        KomutlariGuncelle();
        if (_kapatmaIstendi)
            BeginInvoke(new Action(Close));
    }

    /// <summary>Menü ve araç çubuğu komutlarını o anki duruma göre açar ya da kapatır.</summary>
    private void KomutlariGuncelle()
    {
        bool bos = _calisanIs == Is.Yok;
        bool sonucVar = _topluRapor != null && _topluRapor.Satirlar.Count > 0;

        mnuGoruntuAc.Enabled = tsbGoruntuAc.Enabled = bos;
        mnuKlasorTahmin.Enabled = tsbKlasorTahmin.Enabled = bos;
        mnuAltKlasorler.Enabled = bos;
        mnuSonuclariKaydet.Enabled = tsbKaydet.Enabled = bos && sonucVar;
        mnuTopluDurdur.Enabled = tsbDurdur.Enabled = _calisanIs == Is.TopluTahmin && _topluIptal is { IsCancellationRequested: false };
        mnuModeliEgit.Enabled = tsbEgit.Enabled = bos;
        mnuModelBilgileri.Enabled = tsbModelBilgileri.Enabled = bos && _siniflandirici?.Ozet != null;
    }

    private void Durum(string metin)
    {
        lblDurum.Text = metin;
    }

    private bool Soru(string metin, string baslik) =>
        MessageBox.Show(this, metin, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private void Bilgi(string metin, string baslik) => MessageBox.Show(this, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void Uyari(string metin, string baslik) => MessageBox.Show(this, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void Hata(string metin, string baslik) => MessageBox.Show(this, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_calisanIs == Is.Yok)
            return;

        // Arka plandaki iş bitmeden pencere kapanırsa iş, kapanmış pencerenin denetimlerine erişmeye çalışırdı.
        // Bu yüzden iş durdurulur; bitince pencere kendiliğinden kapanır.
        e.Cancel = true;
        _kapatmaIstendi = true;
        _topluIptal?.Cancel();
        Durum("Kapatılıyor: süren işin bitmesi bekleniyor…");
    }

    private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _siniflandirici?.Dispose();
        gkResim.Image?.Dispose();
    }

    #endregion
}
