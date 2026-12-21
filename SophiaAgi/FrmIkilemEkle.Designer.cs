using System;
using System.Drawing;
using System.Windows.Forms;

namespace SophiaAgi
{
    partial class FrmIkilemEkle
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSayfaBaslik = new Label();
            this.grpForm = new GroupBox();
            this.btnIptal = new Button();
            this.btnTemizle = new Button();
            this.btnKaydet = new Button();
            this.txtAciklama = new TextBox();
            this.lblAciklama = new Label();
            this.clbDonemler = new CheckedListBox();
            this.lblDonemler = new Label();
            this.cmbKategori = new ComboBox();
            this.lblKategori = new Label();
            this.txtBaslik = new TextBox();
            this.lblBaslik = new Label();
            this.grpIlkeler = new GroupBox();
            this.lblIlkelerMetin = new Label();
            this.grpForm.SuspendLayout();
            this.grpIlkeler.SuspendLayout();
            this.SuspendLayout();

            this.lblSayfaBaslik.AutoSize = true;
            this.lblSayfaBaslik.Font = new Font("Georgia", 16F, FontStyle.Bold);
            this.lblSayfaBaslik.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblSayfaBaslik.Location = new Point(22, 16);
            this.lblSayfaBaslik.Name = "lblSayfaBaslik";
            this.lblSayfaBaslik.Size = new Size(274, 26);
            this.lblSayfaBaslik.TabIndex = 0;
            this.lblSayfaBaslik.Text = "Yeni Etik İkilem Oluştur";

            this.grpForm.BackColor = Color.White;
            this.grpForm.Controls.Add(this.btnIptal);
            this.grpForm.Controls.Add(this.btnTemizle);
            this.grpForm.Controls.Add(this.btnKaydet);
            this.grpForm.Controls.Add(this.txtAciklama);
            this.grpForm.Controls.Add(this.lblAciklama);
            this.grpForm.Controls.Add(this.clbDonemler);
            this.grpForm.Controls.Add(this.lblDonemler);
            this.grpForm.Controls.Add(this.cmbKategori);
            this.grpForm.Controls.Add(this.lblKategori);
            this.grpForm.Controls.Add(this.txtBaslik);
            this.grpForm.Controls.Add(this.lblBaslik);
            this.grpForm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpForm.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpForm.Location = new Point(22, 54);
            this.grpForm.Name = "grpForm";
            this.grpForm.Size = new Size(540, 514);
            this.grpForm.TabIndex = 1;
            this.grpForm.TabStop = false;
            this.grpForm.Text = "İkilem Bilgileri";

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBaslik.Location = new Point(18, 28);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(98, 15);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "İkilem Başlığı:";

            this.txtBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtBaslik.Location = new Point(18, 48);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new Size(500, 24);
            this.txtBaslik.TabIndex = 1;

            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblKategori.Location = new Point(18, 86);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new Size(65, 15);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori:";

            this.cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new Point(18, 106);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new Size(500, 24);
            this.cmbKategori.TabIndex = 3;

            this.lblDonemler.AutoSize = true;
            this.lblDonemler.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDonemler.Location = new Point(18, 144);
            this.lblDonemler.Name = "lblDonemler";
            this.lblDonemler.Size = new Size(340, 15);
            this.lblDonemler.TabIndex = 4;
            this.lblDonemler.Text = "İlişkili Felsefi / Edebi Dönemler (İsteğe bağlı seçiniz):";

            this.clbDonemler.CheckOnClick = true;
            this.clbDonemler.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.clbDonemler.FormattingEnabled = true;
            this.clbDonemler.Location = new Point(18, 166);
            this.clbDonemler.Name = "clbDonemler";
            this.clbDonemler.Size = new Size(500, 100);
            this.clbDonemler.TabIndex = 5;

            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAciklama.Location = new Point(18, 280);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new Size(270, 15);
            this.lblAciklama.TabIndex = 6;
            this.lblAciklama.Text = "Günlük Hayat Senaryosu ve Ahlaki Çatışma:";

            this.txtAciklama.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtAciklama.Location = new Point(18, 302);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.ScrollBars = ScrollBars.Vertical;
            this.txtAciklama.Size = new Size(500, 138);
            this.txtAciklama.TabIndex = 7;

            this.btnKaydet.BackColor = Color.FromArgb(46, 107, 98);
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.Location = new Point(18, 456);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new Size(214, 40);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "İkilemi Gönder";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new EventHandler(this.btnKaydet_Click);

            this.btnTemizle.BackColor = Color.FromArgb(239, 236, 228);
            this.btnTemizle.FlatStyle = FlatStyle.Flat;
            this.btnTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnTemizle.ForeColor = Color.FromArgb(30, 36, 48);
            this.btnTemizle.Location = new Point(244, 456);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new Size(130, 40);
            this.btnTemizle.TabIndex = 9;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            this.btnIptal.BackColor = Color.FromArgb(30, 36, 48);
            this.btnIptal.FlatStyle = FlatStyle.Flat;
            this.btnIptal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnIptal.ForeColor = Color.White;
            this.btnIptal.Location = new Point(386, 456);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new Size(132, 40);
            this.btnIptal.TabIndex = 10;
            this.btnIptal.Text = "Vazgeç";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new EventHandler(this.btnIptal_Click);

            this.grpIlkeler.BackColor = Color.White;
            this.grpIlkeler.Controls.Add(this.lblIlkelerMetin);
            this.grpIlkeler.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpIlkeler.ForeColor = Color.FromArgb(181, 137, 46);
            this.grpIlkeler.Location = new Point(580, 54);
            this.grpIlkeler.Name = "grpIlkeler";
            this.grpIlkeler.Size = new Size(278, 514);
            this.grpIlkeler.TabIndex = 2;
            this.grpIlkeler.TabStop = false;
            this.grpIlkeler.Text = "Akademik Yazım İlkeleri";

            this.lblIlkelerMetin.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblIlkelerMetin.ForeColor = Color.FromArgb(65, 72, 84);
            this.lblIlkelerMetin.Location = new Point(16, 30);
            this.lblIlkelerMetin.Name = "lblIlkelerMetin";
            this.lblIlkelerMetin.Size = new Size(246, 464);
            this.lblIlkelerMetin.TabIndex = 0;
            this.lblIlkelerMetin.Text = "1. Açık Çatışma:\nGünlük hayattan somut bir etik ikilem ve iki farklı karar seçeneği sununuz.\n\n2. Felsefi Tartışmaya Açıklık:\nKlasik mitoloji, Dante'nin ahlaki katmanları veya 16. yy Divan tasavvufu gibi miraslarla analiz edilebilecek konular seçiniz.\n\n3. Minimum Uzunluk:\nBaşlık en az 5, senaryo açıklaması en az 15 karakter olmalıdır.\n\n4. Denetim Süreci:\nStandart üyelerin eklediği ikilemler yönetici onayından geçtikten sonra ana akışta yayınlanır. Yöneticilerin eklediği ikilemler doğrudan yayınlanır.\n\n5. SKA Hedefleri:\nPlatform, Madde 4 (Nitelikli Eğitim) ve Madde 16 (Barış, Adalet ve Güçlü Kurumlar) ilkelerine hizmet eder.";

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(247, 245, 240);
            this.ClientSize = new Size(880, 590);
            this.Controls.Add(this.grpIlkeler);
            this.Controls.Add(this.grpForm);
            this.Controls.Add(this.lblSayfaBaslik);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmIkilemEkle";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "SophiaAğı - Yeni Etik İkilem Ekle";
            this.Load += new EventHandler(this.FrmIkilemEkle_Load);
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            this.grpIlkeler.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblSayfaBaslik;
        private GroupBox grpForm;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblDonemler;
        private CheckedListBox clbDonemler;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Button btnKaydet;
        private Button btnTemizle;
        private Button btnIptal;
        private GroupBox grpIlkeler;
        private Label lblIlkelerMetin;
    }
}
