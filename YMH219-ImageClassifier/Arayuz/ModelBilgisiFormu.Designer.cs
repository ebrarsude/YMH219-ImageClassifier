namespace YMH219_ImageClassifier.Arayuz
{
    partial class ModelBilgisiFormu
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
            this.lvBilgiler = new System.Windows.Forms.ListView();
            this.colOzellik = new System.Windows.Forms.ColumnHeader();
            this.colDeger = new System.Windows.Forms.ColumnHeader();
            this.grpMatris = new System.Windows.Forms.GroupBox();
            this.txtMatris = new System.Windows.Forms.TextBox();
            this.btnKapat = new System.Windows.Forms.Button();
            this.grpMatris.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvBilgiler
            // 
            this.lvBilgiler.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colOzellik,
            this.colDeger});
            this.lvBilgiler.FullRowSelect = true;
            this.lvBilgiler.GridLines = true;
            this.lvBilgiler.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvBilgiler.Location = new System.Drawing.Point(12, 12);
            this.lvBilgiler.MultiSelect = false;
            this.lvBilgiler.Name = "lvBilgiler";
            this.lvBilgiler.Size = new System.Drawing.Size(656, 262);
            this.lvBilgiler.TabIndex = 0;
            this.lvBilgiler.UseCompatibleStateImageBehavior = false;
            this.lvBilgiler.View = System.Windows.Forms.View.Details;
            // 
            // colOzellik
            // 
            this.colOzellik.Text = "Özellik";
            this.colOzellik.Width = 160;
            // 
            // colDeger
            // 
            this.colDeger.Text = "Değer";
            this.colDeger.Width = 470;
            // 
            // grpMatris
            // 
            this.grpMatris.Controls.Add(this.txtMatris);
            this.grpMatris.Location = new System.Drawing.Point(12, 282);
            this.grpMatris.Name = "grpMatris";
            this.grpMatris.Size = new System.Drawing.Size(656, 230);
            this.grpMatris.TabIndex = 1;
            this.grpMatris.TabStop = false;
            this.grpMatris.Text = "Karışıklık Matrisi (test görüntüleri)";
            // 
            // txtMatris
            // 
            this.txtMatris.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatris.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtMatris.Location = new System.Drawing.Point(3, 19);
            this.txtMatris.Multiline = true;
            this.txtMatris.ReadOnly = true;
            this.txtMatris.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtMatris.Name = "txtMatris";
            this.txtMatris.Size = new System.Drawing.Size(650, 208);
            this.txtMatris.TabIndex = 0;
            this.txtMatris.WordWrap = false;
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(584, 522);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(84, 28);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "&Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // ModelBilgisiFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 560);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.grpMatris);
            this.Controls.Add(this.lvBilgiler);
            this.CancelButton = this.btnKapat;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModelBilgisiFormu";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Model Bilgileri";
            this.grpMatris.ResumeLayout(false);
            this.grpMatris.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvBilgiler;
        private System.Windows.Forms.ColumnHeader colOzellik;
        private System.Windows.Forms.ColumnHeader colDeger;
        private System.Windows.Forms.GroupBox grpMatris;
        private System.Windows.Forms.TextBox txtMatris;
        private System.Windows.Forms.Button btnKapat;
    }
}
