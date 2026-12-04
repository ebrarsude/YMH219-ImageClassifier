namespace YMH219_ImageClassifier.Arayuz
{
    partial class AnaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGoruntuAc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKlasorTahmin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAltKlasorler = new System.Windows.Forms.ToolStripMenuItem();
            this.ayrac1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSonuclariKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTopluDurdur = new System.Windows.Forms.ToolStripMenuItem();
            this.ayrac2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuModel = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuModeliEgit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuModelBilgileri = new System.Windows.Forms.ToolStripMenuItem();
            this.ayrac3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuModelKlasoru = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHakkinda = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbGoruntuAc = new System.Windows.Forms.ToolStripButton();
            this.tsbKlasorTahmin = new System.Windows.Forms.ToolStripButton();
            this.tsbKaydet = new System.Windows.Forms.ToolStripButton();
            this.tsAyrac1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbEgit = new System.Windows.Forms.ToolStripButton();
            this.tsbModelBilgileri = new System.Windows.Forms.ToolStripButton();
            this.tsAyrac2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbDurdur = new System.Windows.Forms.ToolStripButton();
            this.splitAna = new System.Windows.Forms.SplitContainer();
            this.splitUst = new System.Windows.Forms.SplitContainer();
            this.grpGoruntu = new System.Windows.Forms.GroupBox();
            this.gkResim = new YMH219_ImageClassifier.Arayuz.Denetimler.GoruntuKutusu();
            this.lblDosya = new System.Windows.Forms.Label();
            this.grpSonuc = new System.Windows.Forms.GroupBox();
            this.pnlTahmin = new System.Windows.Forms.Panel();
            this.lblTahminBaslik = new System.Windows.Forms.Label();
            this.lblTahmin = new System.Windows.Forms.Label();
            this.lblGuvenBaslik = new System.Windows.Forms.Label();
            this.pbGuven = new System.Windows.Forms.ProgressBar();
            this.lblGuven = new System.Windows.Forms.Label();
            this.pnlUyari = new System.Windows.Forms.Panel();
            this.pbUyari = new System.Windows.Forms.PictureBox();
            this.lblUyari = new System.Windows.Forms.Label();
            this.lblOlasiliklar = new System.Windows.Forms.Label();
            this.olasilikListesi = new YMH219_ImageClassifier.Arayuz.Denetimler.OlasilikListesi();
            this.lblSure = new System.Windows.Forms.Label();
            this.grpToplu = new System.Windows.Forms.GroupBox();
            this.lvToplu = new System.Windows.Forms.ListView();
            this.colDosya = new System.Windows.Forms.ColumnHeader();
            this.colGercek = new System.Windows.Forms.ColumnHeader();
            this.colTahmin = new System.Windows.Forms.ColumnHeader();
            this.colGuven = new System.Windows.Forms.ColumnHeader();
            this.colSonuc = new System.Windows.Forms.ColumnHeader();
            this.colIkinci = new System.Windows.Forms.ColumnHeader();
            this.lblTopluOzet = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.pbIlerleme = new System.Windows.Forms.ToolStripProgressBar();
            this.lblModel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).BeginInit();
            this.splitAna.Panel1.SuspendLayout();
            this.splitAna.Panel2.SuspendLayout();
            this.splitAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitUst)).BeginInit();
            this.splitUst.Panel1.SuspendLayout();
            this.splitUst.Panel2.SuspendLayout();
            this.splitUst.SuspendLayout();
            this.grpGoruntu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gkResim)).BeginInit();
            this.grpSonuc.SuspendLayout();
            this.pnlTahmin.SuspendLayout();
            this.pnlUyari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUyari)).BeginInit();
            this.grpToplu.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDosya,
            this.mnuModel,
            this.mnuYardim});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1100, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // mnuDosya
            // 
            this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGoruntuAc,
            this.mnuKlasorTahmin,
            this.mnuAltKlasorler,
            this.ayrac1,
            this.mnuSonuclariKaydet,
            this.mnuTopluDurdur,
            this.ayrac2,
            this.mnuCikis});
            this.mnuDosya.Name = "mnuDosya";
            this.mnuDosya.Size = new System.Drawing.Size(240, 22);
            this.mnuDosya.Text = "&Dosya";
            // 
            // mnuGoruntuAc
            // 
            this.mnuGoruntuAc.Name = "mnuGoruntuAc";
            this.mnuGoruntuAc.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O));
            this.mnuGoruntuAc.Size = new System.Drawing.Size(240, 22);
            this.mnuGoruntuAc.Text = "&Görüntü Aç…";
            this.mnuGoruntuAc.Click += new System.EventHandler(this.mnuGoruntuAc_Click);
            // 
            // mnuKlasorTahmin
            // 
            this.mnuKlasorTahmin.Name = "mnuKlasorTahmin";
            this.mnuKlasorTahmin.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.O));
            this.mnuKlasorTahmin.Size = new System.Drawing.Size(240, 22);
            this.mnuKlasorTahmin.Text = "&Klasörü Tahmin Et…";
            this.mnuKlasorTahmin.Click += new System.EventHandler(this.mnuKlasorTahmin_Click);
            // 
            // mnuAltKlasorler
            // 
            this.mnuAltKlasorler.Name = "mnuAltKlasorler";
            this.mnuAltKlasorler.Size = new System.Drawing.Size(240, 22);
            this.mnuAltKlasorler.Text = "&Alt Klasörleri de Tara";
            this.mnuAltKlasorler.Checked = true;
            this.mnuAltKlasorler.CheckOnClick = true;
            this.mnuAltKlasorler.CheckState = System.Windows.Forms.CheckState.Checked;
            // 
            // ayrac1
            // 
            this.ayrac1.Name = "ayrac1";
            this.ayrac1.Size = new System.Drawing.Size(237, 6);
            // 
            // mnuSonuclariKaydet
            // 
            this.mnuSonuclariKaydet.Name = "mnuSonuclariKaydet";
            this.mnuSonuclariKaydet.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S));
            this.mnuSonuclariKaydet.Size = new System.Drawing.Size(240, 22);
            this.mnuSonuclariKaydet.Text = "Sonuçları &Kaydet…";
            this.mnuSonuclariKaydet.Enabled = false;
            this.mnuSonuclariKaydet.Click += new System.EventHandler(this.mnuSonuclariKaydet_Click);
            // 
            // mnuTopluDurdur
            // 
            this.mnuTopluDurdur.Name = "mnuTopluDurdur";
            this.mnuTopluDurdur.Size = new System.Drawing.Size(240, 22);
            this.mnuTopluDurdur.Text = "Toplu Tahmini &Durdur";
            this.mnuTopluDurdur.Enabled = false;
            this.mnuTopluDurdur.Click += new System.EventHandler(this.mnuTopluDurdur_Click);
            // 
            // ayrac2
            // 
            this.ayrac2.Name = "ayrac2";
            this.ayrac2.Size = new System.Drawing.Size(237, 6);
            // 
            // mnuCikis
            // 
            this.mnuCikis.Name = "mnuCikis";
            this.mnuCikis.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4));
            this.mnuCikis.Size = new System.Drawing.Size(240, 22);
            this.mnuCikis.Text = "Çı&kış";
            this.mnuCikis.Click += new System.EventHandler(this.mnuCikis_Click);
            // 
            // mnuModel
            // 
            this.mnuModel.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuModeliEgit,
            this.mnuModelBilgileri,
            this.ayrac3,
            this.mnuModelKlasoru});
            this.mnuModel.Name = "mnuModel";
            this.mnuModel.Size = new System.Drawing.Size(240, 22);
            this.mnuModel.Text = "&Model";
            // 
            // mnuModeliEgit
            // 
            this.mnuModeliEgit.Name = "mnuModeliEgit";
            this.mnuModeliEgit.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E));
            this.mnuModeliEgit.Size = new System.Drawing.Size(240, 22);
            this.mnuModeliEgit.Text = "Modeli &Eğit…";
            this.mnuModeliEgit.Click += new System.EventHandler(this.mnuModeliEgit_Click);
            // 
            // mnuModelBilgileri
            // 
            this.mnuModelBilgileri.Name = "mnuModelBilgileri";
            this.mnuModelBilgileri.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I));
            this.mnuModelBilgileri.Size = new System.Drawing.Size(240, 22);
            this.mnuModelBilgileri.Text = "Model &Bilgileri…";
            this.mnuModelBilgileri.Enabled = false;
            this.mnuModelBilgileri.Click += new System.EventHandler(this.mnuModelBilgileri_Click);
            // 
            // ayrac3
            // 
            this.ayrac3.Name = "ayrac3";
            this.ayrac3.Size = new System.Drawing.Size(237, 6);
            // 
            // mnuModelKlasoru
            // 
            this.mnuModelKlasoru.Name = "mnuModelKlasoru";
            this.mnuModelKlasoru.Size = new System.Drawing.Size(240, 22);
            this.mnuModelKlasoru.Text = "Model &Klasörünü Aç";
            this.mnuModelKlasoru.Click += new System.EventHandler(this.mnuModelKlasoru_Click);
            // 
            // mnuYardim
            // 
            this.mnuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHakkinda});
            this.mnuYardim.Name = "mnuYardim";
            this.mnuYardim.Size = new System.Drawing.Size(240, 22);
            this.mnuYardim.Text = "&Yardım";
            // 
            // mnuHakkinda
            // 
            this.mnuHakkinda.Name = "mnuHakkinda";
            this.mnuHakkinda.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.F1));
            this.mnuHakkinda.Size = new System.Drawing.Size(240, 22);
            this.mnuHakkinda.Text = "&Hakkında…";
            this.mnuHakkinda.Click += new System.EventHandler(this.mnuHakkinda_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbGoruntuAc,
            this.tsbKlasorTahmin,
            this.tsbKaydet,
            this.tsAyrac1,
            this.tsbEgit,
            this.tsbModelBilgileri,
            this.tsAyrac2,
            this.tsbDurdur});
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1100, 25);
            this.toolStrip.TabIndex = 1;
            this.toolStrip.Text = "toolStrip";
            // 
            // tsbGoruntuAc
            // 
            this.tsbGoruntuAc.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbGoruntuAc.Name = "tsbGoruntuAc";
            this.tsbGoruntuAc.Size = new System.Drawing.Size(80, 22);
            this.tsbGoruntuAc.Text = "Görüntü Aç";
            this.tsbGoruntuAc.ToolTipText = "Bir görüntü seçip sınıflandırır (Ctrl+O)";
            this.tsbGoruntuAc.Click += new System.EventHandler(this.mnuGoruntuAc_Click);
            // 
            // tsbKlasorTahmin
            // 
            this.tsbKlasorTahmin.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbKlasorTahmin.Name = "tsbKlasorTahmin";
            this.tsbKlasorTahmin.Size = new System.Drawing.Size(80, 22);
            this.tsbKlasorTahmin.Text = "Klasörü Tahmin Et";
            this.tsbKlasorTahmin.ToolTipText = "Bir klasördeki bütün görüntüleri sınıflandırır (Ctrl+Shift+O)";
            this.tsbKlasorTahmin.Click += new System.EventHandler(this.mnuKlasorTahmin_Click);
            // 
            // tsbKaydet
            // 
            this.tsbKaydet.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbKaydet.Name = "tsbKaydet";
            this.tsbKaydet.Size = new System.Drawing.Size(80, 22);
            this.tsbKaydet.Text = "Sonuçları Kaydet";
            this.tsbKaydet.Enabled = false;
            this.tsbKaydet.ToolTipText = "Toplu tahmin sonuçlarını CSV dosyasına kaydeder (Ctrl+S)";
            this.tsbKaydet.Click += new System.EventHandler(this.mnuSonuclariKaydet_Click);
            // 
            // tsAyrac1
            // 
            this.tsAyrac1.Name = "tsAyrac1";
            this.tsAyrac1.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbEgit
            // 
            this.tsbEgit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEgit.Name = "tsbEgit";
            this.tsbEgit.Size = new System.Drawing.Size(80, 22);
            this.tsbEgit.Text = "Modeli Eğit";
            this.tsbEgit.ToolTipText = "Veri setiyle modeli eğitir (Ctrl+E)";
            this.tsbEgit.Click += new System.EventHandler(this.mnuModeliEgit_Click);
            // 
            // tsbModelBilgileri
            // 
            this.tsbModelBilgileri.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbModelBilgileri.Name = "tsbModelBilgileri";
            this.tsbModelBilgileri.Size = new System.Drawing.Size(80, 22);
            this.tsbModelBilgileri.Text = "Model Bilgileri";
            this.tsbModelBilgileri.Enabled = false;
            this.tsbModelBilgileri.ToolTipText = "Eğitilmiş modelin başarımını ve karışıklık matrisini gösterir (Ctrl+I)";
            this.tsbModelBilgileri.Click += new System.EventHandler(this.mnuModelBilgileri_Click);
            // 
            // tsAyrac2
            // 
            this.tsAyrac2.Name = "tsAyrac2";
            this.tsAyrac2.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbDurdur
            // 
            this.tsbDurdur.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDurdur.Name = "tsbDurdur";
            this.tsbDurdur.Size = new System.Drawing.Size(80, 22);
            this.tsbDurdur.Text = "Durdur";
            this.tsbDurdur.Enabled = false;
            this.tsbDurdur.ToolTipText = "Süren toplu tahmini durdurur";
            this.tsbDurdur.Click += new System.EventHandler(this.mnuTopluDurdur_Click);
            // 
            // splitAna
            // 
            this.splitAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitAna.Location = new System.Drawing.Point(0, 49);
            this.splitAna.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitAna.Name = "splitAna";
            // 
            // splitAna.Panel1
            // 
            this.splitAna.Panel1.Controls.Add(this.splitUst);
            // 
            // splitAna.Panel2
            // 
            this.splitAna.Panel2.Controls.Add(this.grpToplu);
            this.splitAna.Size = new System.Drawing.Size(1100, 649);
            this.splitAna.SplitterDistance = 404;
            this.splitAna.TabIndex = 2;
            // 
            // splitUst
            // 
            this.splitUst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitUst.Location = new System.Drawing.Point(0, 0);
            this.splitUst.Name = "splitUst";
            // 
            // splitUst.Panel1
            // 
            this.splitUst.Panel1.Controls.Add(this.grpGoruntu);
            // 
            // splitUst.Panel2
            // 
            this.splitUst.Panel2.Controls.Add(this.grpSonuc);
            this.splitUst.Size = new System.Drawing.Size(1100, 404);
            this.splitUst.SplitterDistance = 560;
            this.splitUst.TabIndex = 0;
            // 
            // grpGoruntu
            // 
            this.grpGoruntu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGoruntu.Controls.Add(this.gkResim);
            this.grpGoruntu.Controls.Add(this.lblDosya);
            this.grpGoruntu.Location = new System.Drawing.Point(0, 0);
            this.grpGoruntu.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
            this.grpGoruntu.Name = "grpGoruntu";
            this.grpGoruntu.Size = new System.Drawing.Size(560, 404);
            this.grpGoruntu.TabIndex = 0;
            this.grpGoruntu.TabStop = false;
            this.grpGoruntu.Text = "Görüntü";
            // 
            // gkResim
            // 
            this.gkResim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gkResim.Location = new System.Drawing.Point(8, 20);
            this.gkResim.Name = "gkResim";
            this.gkResim.Size = new System.Drawing.Size(544, 354);
            this.gkResim.TabIndex = 0;
            this.gkResim.TabStop = false;
            // 
            // lblDosya
            // 
            this.lblDosya.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDosya.AutoEllipsis = true;
            this.lblDosya.Location = new System.Drawing.Point(8, 374);
            this.lblDosya.Name = "lblDosya";
            this.lblDosya.Size = new System.Drawing.Size(544, 24);
            this.lblDosya.TabIndex = 1;
            this.lblDosya.Text = "Görüntü seçilmedi.";
            this.lblDosya.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpSonuc
            // 
            this.grpSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSonuc.Controls.Add(this.olasilikListesi);
            this.grpSonuc.Controls.Add(this.lblSure);
            this.grpSonuc.Controls.Add(this.lblOlasiliklar);
            this.grpSonuc.Controls.Add(this.pnlUyari);
            this.grpSonuc.Controls.Add(this.pnlTahmin);
            this.grpSonuc.Location = new System.Drawing.Point(0, 0);
            this.grpSonuc.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.grpSonuc.Name = "grpSonuc";
            this.grpSonuc.Size = new System.Drawing.Size(536, 404);
            this.grpSonuc.TabIndex = 0;
            this.grpSonuc.TabStop = false;
            this.grpSonuc.Text = "Sonuç";
            // 
            // pnlTahmin
            // 
            this.pnlTahmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTahmin.Controls.Add(this.lblGuven);
            this.pnlTahmin.Controls.Add(this.pbGuven);
            this.pnlTahmin.Controls.Add(this.lblGuvenBaslik);
            this.pnlTahmin.Controls.Add(this.lblTahmin);
            this.pnlTahmin.Controls.Add(this.lblTahminBaslik);
            this.pnlTahmin.Location = new System.Drawing.Point(10, 20);
            this.pnlTahmin.Name = "pnlTahmin";
            this.pnlTahmin.Size = new System.Drawing.Size(516, 78);
            this.pnlTahmin.TabIndex = 0;
            // 
            // lblTahminBaslik
            // 
            this.lblTahminBaslik.AutoSize = true;
            this.lblTahminBaslik.Location = new System.Drawing.Point(2, 16);
            this.lblTahminBaslik.Name = "lblTahminBaslik";
            this.lblTahminBaslik.TabIndex = 0;
            this.lblTahminBaslik.Text = "Tahmin:";
            // 
            // lblTahmin
            // 
            this.lblTahmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTahmin.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTahmin.AutoEllipsis = true;
            this.lblTahmin.Location = new System.Drawing.Point(68, 6);
            this.lblTahmin.Name = "lblTahmin";
            this.lblTahmin.Size = new System.Drawing.Size(444, 34);
            this.lblTahmin.TabIndex = 1;
            this.lblTahmin.Text = "—";
            this.lblTahmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGuvenBaslik
            // 
            this.lblGuvenBaslik.AutoSize = true;
            this.lblGuvenBaslik.Location = new System.Drawing.Point(2, 52);
            this.lblGuvenBaslik.Name = "lblGuvenBaslik";
            this.lblGuvenBaslik.TabIndex = 0;
            this.lblGuvenBaslik.Text = "Güven:";
            // 
            // pbGuven
            // 
            this.pbGuven.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pbGuven.Location = new System.Drawing.Point(68, 50);
            this.pbGuven.Maximum = 1000;
            this.pbGuven.Name = "pbGuven";
            this.pbGuven.Size = new System.Drawing.Size(364, 20);
            this.pbGuven.TabIndex = 3;
            // 
            // lblGuven
            // 
            this.lblGuven.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGuven.Location = new System.Drawing.Point(438, 51);
            this.lblGuven.Name = "lblGuven";
            this.lblGuven.Size = new System.Drawing.Size(74, 18);
            this.lblGuven.TabIndex = 4;
            this.lblGuven.Text = "";
            this.lblGuven.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlUyari
            // 
            this.pnlUyari.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUyari.Controls.Add(this.lblUyari);
            this.pnlUyari.Controls.Add(this.pbUyari);
            this.pnlUyari.Location = new System.Drawing.Point(10, 98);
            this.pnlUyari.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlUyari.Name = "pnlUyari";
            this.pnlUyari.Size = new System.Drawing.Size(516, 48);
            this.pnlUyari.TabIndex = 1;
            this.pnlUyari.Visible = false;
            // 
            // pbUyari
            // 
            this.pbUyari.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbUyari.Location = new System.Drawing.Point(0, 4);
            this.pbUyari.Name = "pbUyari";
            this.pbUyari.Size = new System.Drawing.Size(24, 40);
            this.pbUyari.TabIndex = 0;
            this.pbUyari.TabStop = false;
            // 
            // lblUyari
            // 
            this.lblUyari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUyari.Location = new System.Drawing.Point(24, 4);
            this.lblUyari.Name = "lblUyari";
            this.lblUyari.Size = new System.Drawing.Size(492, 40);
            this.lblUyari.TabIndex = 1;
            this.lblUyari.Text = "";
            // 
            // lblOlasiliklar
            // 
            this.lblOlasiliklar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOlasiliklar.Location = new System.Drawing.Point(10, 146);
            this.lblOlasiliklar.Name = "lblOlasiliklar";
            this.lblOlasiliklar.Size = new System.Drawing.Size(516, 26);
            this.lblOlasiliklar.TabIndex = 2;
            this.lblOlasiliklar.Text = "Bütün sınıfların olasılıkları:";
            this.lblOlasiliklar.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // olasilikListesi
            // 
            this.olasilikListesi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.olasilikListesi.Location = new System.Drawing.Point(10, 172);
            this.olasilikListesi.Name = "olasilikListesi";
            this.olasilikListesi.Size = new System.Drawing.Size(516, 204);
            this.olasilikListesi.TabIndex = 3;
            this.olasilikListesi.TabStop = false;
            // 
            // lblSure
            // 
            this.lblSure.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSure.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSure.Location = new System.Drawing.Point(10, 376);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(516, 24);
            this.lblSure.TabIndex = 4;
            this.lblSure.Text = "";
            this.lblSure.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpToplu
            // 
            this.grpToplu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpToplu.Controls.Add(this.lvToplu);
            this.grpToplu.Controls.Add(this.lblTopluOzet);
            this.grpToplu.Location = new System.Drawing.Point(0, 0);
            this.grpToplu.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
            this.grpToplu.Name = "grpToplu";
            this.grpToplu.Size = new System.Drawing.Size(1100, 241);
            this.grpToplu.TabIndex = 0;
            this.grpToplu.TabStop = false;
            this.grpToplu.Text = "Toplu Tahmin";
            // 
            // lvToplu
            // 
            this.lvToplu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDosya,
            this.colGercek,
            this.colTahmin,
            this.colGuven,
            this.colSonuc,
            this.colIkinci});
            this.lvToplu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvToplu.FullRowSelect = true;
            this.lvToplu.GridLines = true;
            this.lvToplu.HideSelection = false;
            this.lvToplu.Location = new System.Drawing.Point(8, 20);
            this.lvToplu.MultiSelect = false;
            this.lvToplu.Name = "lvToplu";
            this.lvToplu.Size = new System.Drawing.Size(1084, 191);
            this.lvToplu.TabIndex = 0;
            this.lvToplu.UseCompatibleStateImageBehavior = false;
            this.lvToplu.View = System.Windows.Forms.View.Details;
            this.lvToplu.SelectedIndexChanged += new System.EventHandler(this.lvToplu_SelectedIndexChanged);
            // 
            // colDosya
            // 
            this.colDosya.Text = "Dosya";
            this.colDosya.Width = 260;
            // 
            // colGercek
            // 
            this.colGercek.Text = "Gerçek Sınıf";
            this.colGercek.Width = 100;
            // 
            // colTahmin
            // 
            this.colTahmin.Text = "Tahmin";
            this.colTahmin.Width = 100;
            // 
            // colGuven
            // 
            this.colGuven.Text = "Güven";
            this.colGuven.Width = 70;
            this.colGuven.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colSonuc
            // 
            this.colSonuc.Text = "Sonuç";
            this.colSonuc.Width = 80;
            // 
            // colIkinci
            // 
            this.colIkinci.Text = "İkinci Tahmin";
            this.colIkinci.Width = 160;
            // 
            // lblTopluOzet
            // 
            this.lblTopluOzet.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTopluOzet.Location = new System.Drawing.Point(8, 211);
            this.lblTopluOzet.Name = "lblTopluOzet";
            this.lblTopluOzet.Size = new System.Drawing.Size(1084, 24);
            this.lblTopluOzet.TabIndex = 1;
            this.lblTopluOzet.Text = "Klasördeki görüntüleri sınıflandırmak için Dosya > Klasörü Tahmin Et komutunu kullanın; bir satır seçilince görüntüsü yukarıda gösterilir.";
            this.lblTopluOzet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum,
            this.pbIlerleme,
            this.lblModel});
            this.statusStrip.Location = new System.Drawing.Point(0, 698);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip";
            // 
            // lblDurum
            // 
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(785, 17);
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pbIlerleme
            // 
            this.pbIlerleme.Name = "pbIlerleme";
            this.pbIlerleme.Size = new System.Drawing.Size(150, 16);
            this.pbIlerleme.Visible = false;
            // 
            // lblModel
            // 
            this.lblModel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(150, 17);
            this.lblModel.Text = "Model: yükleniyor";
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.splitAna);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.AllowDrop = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(900, 620);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Görüntü Sınıflandırıcı";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnaForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AnaForm_FormClosed);
            this.Shown += new System.EventHandler(this.AnaForm_Shown);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.AnaForm_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.AnaForm_DragEnter);
            ((System.ComponentModel.ISupportInitialize)(this.pbUyari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gkResim)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.splitAna.Panel1.ResumeLayout(false);
            this.splitAna.Panel1.PerformLayout();
            this.splitAna.Panel2.ResumeLayout(false);
            this.splitAna.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).EndInit();
            this.splitAna.ResumeLayout(false);
            this.splitUst.Panel1.ResumeLayout(false);
            this.splitUst.Panel1.PerformLayout();
            this.splitUst.Panel2.ResumeLayout(false);
            this.splitUst.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitUst)).EndInit();
            this.splitUst.ResumeLayout(false);
            this.grpGoruntu.ResumeLayout(false);
            this.grpGoruntu.PerformLayout();
            this.grpSonuc.ResumeLayout(false);
            this.grpSonuc.PerformLayout();
            this.pnlTahmin.ResumeLayout(false);
            this.pnlTahmin.PerformLayout();
            this.pnlUyari.ResumeLayout(false);
            this.pnlUyari.PerformLayout();
            this.grpToplu.ResumeLayout(false);
            this.grpToplu.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuDosya;
        private System.Windows.Forms.ToolStripMenuItem mnuGoruntuAc;
        private System.Windows.Forms.ToolStripMenuItem mnuKlasorTahmin;
        private System.Windows.Forms.ToolStripMenuItem mnuAltKlasorler;
        private System.Windows.Forms.ToolStripSeparator ayrac1;
        private System.Windows.Forms.ToolStripMenuItem mnuSonuclariKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuTopluDurdur;
        private System.Windows.Forms.ToolStripSeparator ayrac2;
        private System.Windows.Forms.ToolStripMenuItem mnuCikis;
        private System.Windows.Forms.ToolStripMenuItem mnuModel;
        private System.Windows.Forms.ToolStripMenuItem mnuModeliEgit;
        private System.Windows.Forms.ToolStripMenuItem mnuModelBilgileri;
        private System.Windows.Forms.ToolStripSeparator ayrac3;
        private System.Windows.Forms.ToolStripMenuItem mnuModelKlasoru;
        private System.Windows.Forms.ToolStripMenuItem mnuYardim;
        private System.Windows.Forms.ToolStripMenuItem mnuHakkinda;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tsbGoruntuAc;
        private System.Windows.Forms.ToolStripButton tsbKlasorTahmin;
        private System.Windows.Forms.ToolStripButton tsbKaydet;
        private System.Windows.Forms.ToolStripSeparator tsAyrac1;
        private System.Windows.Forms.ToolStripButton tsbEgit;
        private System.Windows.Forms.ToolStripButton tsbModelBilgileri;
        private System.Windows.Forms.ToolStripSeparator tsAyrac2;
        private System.Windows.Forms.ToolStripButton tsbDurdur;
        private System.Windows.Forms.SplitContainer splitAna;
        private System.Windows.Forms.SplitContainer splitUst;
        private System.Windows.Forms.GroupBox grpGoruntu;
        private YMH219_ImageClassifier.Arayuz.Denetimler.GoruntuKutusu gkResim;
        private System.Windows.Forms.Label lblDosya;
        private System.Windows.Forms.GroupBox grpSonuc;
        private System.Windows.Forms.Panel pnlTahmin;
        private System.Windows.Forms.Label lblTahminBaslik;
        private System.Windows.Forms.Label lblTahmin;
        private System.Windows.Forms.Label lblGuvenBaslik;
        private System.Windows.Forms.ProgressBar pbGuven;
        private System.Windows.Forms.Label lblGuven;
        private System.Windows.Forms.Panel pnlUyari;
        private System.Windows.Forms.PictureBox pbUyari;
        private System.Windows.Forms.Label lblUyari;
        private System.Windows.Forms.Label lblOlasiliklar;
        private YMH219_ImageClassifier.Arayuz.Denetimler.OlasilikListesi olasilikListesi;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.GroupBox grpToplu;
        private System.Windows.Forms.ListView lvToplu;
        private System.Windows.Forms.ColumnHeader colDosya;
        private System.Windows.Forms.ColumnHeader colGercek;
        private System.Windows.Forms.ColumnHeader colTahmin;
        private System.Windows.Forms.ColumnHeader colGuven;
        private System.Windows.Forms.ColumnHeader colSonuc;
        private System.Windows.Forms.ColumnHeader colIkinci;
        private System.Windows.Forms.Label lblTopluOzet;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.ToolStripProgressBar pbIlerleme;
        private System.Windows.Forms.ToolStripStatusLabel lblModel;
    }
}
