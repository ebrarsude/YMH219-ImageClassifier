namespace YMH219_ImageClassifier.Arayuz
{
    partial class EgitimFormu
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
            this.grpVeriSeti = new System.Windows.Forms.GroupBox();
            this.lblKlasor = new System.Windows.Forms.Label();
            this.txtKlasor = new System.Windows.Forms.TextBox();
            this.btnGozat = new System.Windows.Forms.Button();
            this.lvSiniflar = new System.Windows.Forms.ListView();
            this.colSinif = new System.Windows.Forms.ColumnHeader();
            this.colEgitim = new System.Windows.Forms.ColumnHeader();
            this.colTest = new System.Windows.Forms.ColumnHeader();
            this.lblVeriOzeti = new System.Windows.Forms.Label();
            this.grpYontem = new System.Windows.Forms.GroupBox();
            this.lblYontem = new System.Windows.Forms.Label();
            this.lblOrtam = new System.Windows.Forms.Label();
            this.grpIlerleme = new System.Windows.Forms.GroupBox();
            this.pbEgitim = new System.Windows.Forms.ProgressBar();
            this.lblAsama = new System.Windows.Forms.Label();
            this.grpSonuc = new System.Windows.Forms.GroupBox();
            this.txtRapor = new System.Windows.Forms.TextBox();
            this.btnEgit = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.grpVeriSeti.SuspendLayout();
            this.grpYontem.SuspendLayout();
            this.grpIlerleme.SuspendLayout();
            this.grpSonuc.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpVeriSeti
            // 
            this.grpVeriSeti.Controls.Add(this.lblVeriOzeti);
            this.grpVeriSeti.Controls.Add(this.lvSiniflar);
            this.grpVeriSeti.Controls.Add(this.btnGozat);
            this.grpVeriSeti.Controls.Add(this.txtKlasor);
            this.grpVeriSeti.Controls.Add(this.lblKlasor);
            this.grpVeriSeti.Location = new System.Drawing.Point(12, 12);
            this.grpVeriSeti.Name = "grpVeriSeti";
            this.grpVeriSeti.Size = new System.Drawing.Size(656, 200);
            this.grpVeriSeti.TabIndex = 0;
            this.grpVeriSeti.TabStop = false;
            this.grpVeriSeti.Text = "Veri Seti";
            // 
            // lblKlasor
            // 
            this.lblKlasor.AutoSize = true;
            this.lblKlasor.Location = new System.Drawing.Point(12, 27);
            this.lblKlasor.Name = "lblKlasor";
            this.lblKlasor.TabIndex = 0;
            this.lblKlasor.Text = "Klasör:";
            // 
            // txtKlasor
            // 
            this.txtKlasor.Location = new System.Drawing.Point(70, 23);
            this.txtKlasor.ReadOnly = true;
            this.txtKlasor.Name = "txtKlasor";
            this.txtKlasor.Size = new System.Drawing.Size(466, 23);
            this.txtKlasor.TabIndex = 1;
            this.txtKlasor.TabStop = false;
            // 
            // btnGozat
            // 
            this.btnGozat.Location = new System.Drawing.Point(544, 22);
            this.btnGozat.Name = "btnGozat";
            this.btnGozat.Size = new System.Drawing.Size(100, 25);
            this.btnGozat.TabIndex = 2;
            this.btnGozat.Text = "&Gözat…";
            this.btnGozat.UseVisualStyleBackColor = true;
            this.btnGozat.Click += new System.EventHandler(this.btnGozat_Click);
            // 
            // lvSiniflar
            // 
            this.lvSiniflar.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSinif,
            this.colEgitim,
            this.colTest});
            this.lvSiniflar.FullRowSelect = true;
            this.lvSiniflar.GridLines = true;
            this.lvSiniflar.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvSiniflar.Location = new System.Drawing.Point(12, 54);
            this.lvSiniflar.MultiSelect = false;
            this.lvSiniflar.Name = "lvSiniflar";
            this.lvSiniflar.Size = new System.Drawing.Size(300, 134);
            this.lvSiniflar.TabIndex = 3;
            this.lvSiniflar.UseCompatibleStateImageBehavior = false;
            this.lvSiniflar.View = System.Windows.Forms.View.Details;
            // 
            // colSinif
            // 
            this.colSinif.Text = "Sınıf (klasör)";
            this.colSinif.Width = 140;
            // 
            // colEgitim
            // 
            this.colEgitim.Text = "Eğitim";
            this.colEgitim.Width = 70;
            this.colEgitim.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colTest
            // 
            this.colTest.Text = "Test";
            this.colTest.Width = 70;
            this.colTest.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblVeriOzeti
            // 
            this.lblVeriOzeti.Location = new System.Drawing.Point(324, 54);
            this.lblVeriOzeti.Name = "lblVeriOzeti";
            this.lblVeriOzeti.Size = new System.Drawing.Size(320, 134);
            this.lblVeriOzeti.TabIndex = 4;
            this.lblVeriOzeti.Text = "";
            // 
            // grpYontem
            // 
            this.grpYontem.Controls.Add(this.lblOrtam);
            this.grpYontem.Controls.Add(this.lblYontem);
            this.grpYontem.Location = new System.Drawing.Point(12, 218);
            this.grpYontem.Name = "grpYontem";
            this.grpYontem.Size = new System.Drawing.Size(656, 84);
            this.grpYontem.TabIndex = 1;
            this.grpYontem.TabStop = false;
            this.grpYontem.Text = "Yöntem";
            // 
            // lblYontem
            // 
            this.lblYontem.Location = new System.Drawing.Point(12, 20);
            this.lblYontem.Name = "lblYontem";
            this.lblYontem.Size = new System.Drawing.Size(632, 40);
            this.lblYontem.TabIndex = 0;
            this.lblYontem.Text = "ImageNet ile önceden eğitilmiş MobileNetV2 (ONNX) her görüntüden 1000 sayılık bir özellik vektörü çıkarır; bu özelliklerle ML.NET'in L-BFGS maksimum entropi sınıflandırıcısı eğitilir. Test görüntüleriyle doğruluk ölçülür.";
            // 
            // lblOrtam
            // 
            this.lblOrtam.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblOrtam.AutoEllipsis = true;
            this.lblOrtam.Location = new System.Drawing.Point(12, 60);
            this.lblOrtam.Name = "lblOrtam";
            this.lblOrtam.Size = new System.Drawing.Size(632, 18);
            this.lblOrtam.TabIndex = 1;
            this.lblOrtam.Text = "Ortam:";
            // 
            // grpIlerleme
            // 
            this.grpIlerleme.Controls.Add(this.lblAsama);
            this.grpIlerleme.Controls.Add(this.pbEgitim);
            this.grpIlerleme.Location = new System.Drawing.Point(12, 308);
            this.grpIlerleme.Name = "grpIlerleme";
            this.grpIlerleme.Size = new System.Drawing.Size(656, 68);
            this.grpIlerleme.TabIndex = 2;
            this.grpIlerleme.TabStop = false;
            this.grpIlerleme.Text = "İlerleme";
            // 
            // pbEgitim
            // 
            this.pbEgitim.Location = new System.Drawing.Point(12, 22);
            this.pbEgitim.Name = "pbEgitim";
            this.pbEgitim.Size = new System.Drawing.Size(632, 18);
            this.pbEgitim.TabIndex = 0;
            // 
            // lblAsama
            // 
            this.lblAsama.AutoEllipsis = true;
            this.lblAsama.Location = new System.Drawing.Point(12, 44);
            this.lblAsama.Name = "lblAsama";
            this.lblAsama.Size = new System.Drawing.Size(632, 18);
            this.lblAsama.TabIndex = 1;
            this.lblAsama.Text = "Eğitim başlatılmadı.";
            // 
            // grpSonuc
            // 
            this.grpSonuc.Controls.Add(this.txtRapor);
            this.grpSonuc.Location = new System.Drawing.Point(12, 382);
            this.grpSonuc.Name = "grpSonuc";
            this.grpSonuc.Size = new System.Drawing.Size(656, 240);
            this.grpSonuc.TabIndex = 3;
            this.grpSonuc.TabStop = false;
            this.grpSonuc.Text = "Sonuç";
            // 
            // txtRapor
            // 
            this.txtRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRapor.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtRapor.Location = new System.Drawing.Point(3, 19);
            this.txtRapor.Multiline = true;
            this.txtRapor.ReadOnly = true;
            this.txtRapor.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtRapor.Name = "txtRapor";
            this.txtRapor.Size = new System.Drawing.Size(650, 218);
            this.txtRapor.TabIndex = 0;
            this.txtRapor.WordWrap = false;
            // 
            // btnEgit
            // 
            this.btnEgit.Location = new System.Drawing.Point(468, 630);
            this.btnEgit.Name = "btnEgit";
            this.btnEgit.Size = new System.Drawing.Size(110, 28);
            this.btnEgit.TabIndex = 4;
            this.btnEgit.Text = "Eğitimi &Başlat";
            this.btnEgit.UseVisualStyleBackColor = true;
            this.btnEgit.Click += new System.EventHandler(this.btnEgit_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(584, 630);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(84, 28);
            this.btnKapat.TabIndex = 5;
            this.btnKapat.Text = "&Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // EgitimFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 670);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnEgit);
            this.Controls.Add(this.grpSonuc);
            this.Controls.Add(this.grpIlerleme);
            this.Controls.Add(this.grpYontem);
            this.Controls.Add(this.grpVeriSeti);
            this.CancelButton = this.btnKapat;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EgitimFormu";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Modeli Eğit";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.EgitimFormu_FormClosing);
            this.Shown += new System.EventHandler(this.EgitimFormu_Shown);
            this.grpVeriSeti.ResumeLayout(false);
            this.grpVeriSeti.PerformLayout();
            this.grpYontem.ResumeLayout(false);
            this.grpYontem.PerformLayout();
            this.grpIlerleme.ResumeLayout(false);
            this.grpIlerleme.PerformLayout();
            this.grpSonuc.ResumeLayout(false);
            this.grpSonuc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpVeriSeti;
        private System.Windows.Forms.Label lblKlasor;
        private System.Windows.Forms.TextBox txtKlasor;
        private System.Windows.Forms.Button btnGozat;
        private System.Windows.Forms.ListView lvSiniflar;
        private System.Windows.Forms.ColumnHeader colSinif;
        private System.Windows.Forms.ColumnHeader colEgitim;
        private System.Windows.Forms.ColumnHeader colTest;
        private System.Windows.Forms.Label lblVeriOzeti;
        private System.Windows.Forms.GroupBox grpYontem;
        private System.Windows.Forms.Label lblYontem;
        private System.Windows.Forms.Label lblOrtam;
        private System.Windows.Forms.GroupBox grpIlerleme;
        private System.Windows.Forms.ProgressBar pbEgitim;
        private System.Windows.Forms.Label lblAsama;
        private System.Windows.Forms.GroupBox grpSonuc;
        private System.Windows.Forms.TextBox txtRapor;
        private System.Windows.Forms.Button btnEgit;
        private System.Windows.Forms.Button btnKapat;
    }
}
