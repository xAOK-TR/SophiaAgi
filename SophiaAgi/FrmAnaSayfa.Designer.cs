using System;
using System.Drawing;
using System.Windows.Forms;

namespace SophiaAgi
{
    partial class FrmAnaSayfa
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
            this.pnlMenu = new Panel();
            this.btnCikisYap = new Button();
            this.btnMenuYonetim = new Button();
            this.btnMenuProfil = new Button();
            this.btnMenuKutuphane = new Button();
            this.btnMenuIkilemEkle = new Button();
            this.btnMenuAkis = new Button();
            this.pnlKullaniciKutusu = new Panel();
            this.lblAktifYetki = new Label();
            this.lblAktifAd = new Label();
            this.lblMenuAlt = new Label();
            this.lblMenuLogo = new Label();
            this.pnlIcerik = new Panel();
            this.btnYeniIkilem = new Button();
            this.btnHizliOyVer = new Button();
            this.btnDetayGor = new Button();
            this.dgvIkilemler = new DataGridView();
            this.grpFiltre = new GroupBox();
            this.btnTemizle = new Button();
            this.btnFiltrele = new Button();
            this.cmbKategori = new ComboBox();
            this.lblKategori = new Label();
            this.txtArama = new TextBox();
            this.lblAra = new Label();
            this.lblOzetBilgi = new Label();
            this.lblSayfaBaslik = new Label();
            this.pnlMenu.SuspendLayout();
            this.pnlKullaniciKutusu.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIkilemler)).BeginInit();
            this.grpFiltre.SuspendLayout();
            this.SuspendLayout();

            this.pnlMenu.BackColor = Color.FromArgb(30, 36, 48);
            this.pnlMenu.Controls.Add(this.btnCikisYap);
            this.pnlMenu.Controls.Add(this.btnMenuYonetim);
            this.pnlMenu.Controls.Add(this.btnMenuProfil);
            this.pnlMenu.Controls.Add(this.btnMenuKutuphane);
            this.pnlMenu.Controls.Add(this.btnMenuIkilemEkle);
            this.pnlMenu.Controls.Add(this.btnMenuAkis);
            this.pnlMenu.Controls.Add(this.pnlKullaniciKutusu);
            this.pnlMenu.Controls.Add(this.lblMenuAlt);
            this.pnlMenu.Controls.Add(this.lblMenuLogo);
            this.pnlMenu.Dock = DockStyle.Left;
            this.pnlMenu.Location = new Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new Size(230, 680);
            this.pnlMenu.TabIndex = 0;

            this.lblMenuLogo.AutoSize = true;
            this.lblMenuLogo.Font = new Font("Georgia", 18F, FontStyle.Bold);
            this.lblMenuLogo.ForeColor = Color.FromArgb(219, 179, 92);
            this.lblMenuLogo.Location = new Point(18, 22);
            this.lblMenuLogo.Name = "lblMenuLogo";
            this.lblMenuLogo.Size = new Size(146, 29);
            this.lblMenuLogo.TabIndex = 0;
            this.lblMenuLogo.Text = "SophiaAğı";

            this.lblMenuAlt.AutoSize = true;
            this.lblMenuAlt.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblMenuAlt.ForeColor = Color.FromArgb(182, 191, 206);
            this.lblMenuAlt.Location = new Point(20, 54);
            this.lblMenuAlt.Name = "lblMenuAlt";
            this.lblMenuAlt.Size = new Size(156, 15);
            this.lblMenuAlt.TabIndex = 1;
            this.lblMenuAlt.Text = "Etik ve Felsefi Miras Platformu";

            this.pnlKullaniciKutusu.BackColor = Color.FromArgb(40, 48, 64);
            this.pnlKullaniciKutusu.Controls.Add(this.lblAktifYetki);
            this.pnlKullaniciKutusu.Controls.Add(this.lblAktifAd);
            this.pnlKullaniciKutusu.Location = new Point(14, 86);
            this.pnlKullaniciKutusu.Name = "pnlKullaniciKutusu";
            this.pnlKullaniciKutusu.Size = new Size(202, 92);
            this.pnlKullaniciKutusu.TabIndex = 2;

            this.lblAktifAd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblAktifAd.ForeColor = Color.White;
            this.lblAktifAd.Location = new Point(10, 10);
            this.lblAktifAd.Name = "lblAktifAd";
            this.lblAktifAd.Size = new Size(182, 22);
            this.lblAktifAd.TabIndex = 0;
            this.lblAktifAd.Text = "Kullanıcı Adı";

            this.lblAktifYetki.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            this.lblAktifYetki.ForeColor = Color.FromArgb(219, 179, 92);
            this.lblAktifYetki.Location = new Point(10, 34);
            this.lblAktifYetki.Name = "lblAktifYetki";
            this.lblAktifYetki.Size = new Size(182, 50);
            this.lblAktifYetki.TabIndex = 1;
            this.lblAktifYetki.Text = "Yetki Bilgisi";

            this.btnMenuAkis.BackColor = Color.FromArgb(54, 65, 86);
            this.btnMenuAkis.FlatAppearance.BorderSize = 0;
            this.btnMenuAkis.FlatStyle = FlatStyle.Flat;
            this.btnMenuAkis.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnMenuAkis.ForeColor = Color.White;
            this.btnMenuAkis.Location = new Point(14, 200);
            this.btnMenuAkis.Name = "btnMenuAkis";
            this.btnMenuAkis.Padding = new Padding(10, 0, 0, 0);
            this.btnMenuAkis.Size = new Size(202, 40);
            this.btnMenuAkis.TabIndex = 3;
            this.btnMenuAkis.Text = "Etik İkilemler Akışı";
            this.btnMenuAkis.TextAlign = ContentAlignment.MiddleLeft;
            this.btnMenuAkis.UseVisualStyleBackColor = false;
            this.btnMenuAkis.Click += new EventHandler(this.btnMenuAkis_Click);

            this.btnMenuIkilemEkle.BackColor = Color.FromArgb(30, 36, 48);
            this.btnMenuIkilemEkle.FlatAppearance.BorderSize = 0;
            this.btnMenuIkilemEkle.FlatStyle = FlatStyle.Flat;
            this.btnMenuIkilemEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnMenuIkilemEkle.ForeColor = Color.FromArgb(228, 232, 238);
            this.btnMenuIkilemEkle.Location = new Point(14, 248);
            this.btnMenuIkilemEkle.Name = "btnMenuIkilemEkle";
            this.btnMenuIkilemEkle.Padding = new Padding(10, 0, 0, 0);
            this.btnMenuIkilemEkle.Size = new Size(202, 40);
            this.btnMenuIkilemEkle.TabIndex = 4;
            this.btnMenuIkilemEkle.Text = "Yeni İkilem Ekle";
            this.btnMenuIkilemEkle.TextAlign = ContentAlignment.MiddleLeft;
            this.btnMenuIkilemEkle.UseVisualStyleBackColor = false;
            this.btnMenuIkilemEkle.Click += new EventHandler(this.btnMenuIkilemEkle_Click);

            this.btnMenuKutuphane.BackColor = Color.FromArgb(30, 36, 48);
            this.btnMenuKutuphane.FlatAppearance.BorderSize = 0;
            this.btnMenuKutuphane.FlatStyle = FlatStyle.Flat;
            this.btnMenuKutuphane.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnMenuKutuphane.ForeColor = Color.FromArgb(228, 232, 238);
            this.btnMenuKutuphane.Location = new Point(14, 296);
            this.btnMenuKutuphane.Name = "btnMenuKutuphane";
            this.btnMenuKutuphane.Padding = new Padding(10, 0, 0, 0);
            this.btnMenuKutuphane.Size = new Size(202, 40);
            this.btnMenuKutuphane.TabIndex = 5;
            this.btnMenuKutuphane.Text = "Kaynak Kütüphanesi";
            this.btnMenuKutuphane.TextAlign = ContentAlignment.MiddleLeft;
            this.btnMenuKutuphane.UseVisualStyleBackColor = false;
            this.btnMenuKutuphane.Click += new EventHandler(this.btnMenuKutuphane_Click);

            this.btnMenuProfil.BackColor = Color.FromArgb(30, 36, 48);
            this.btnMenuProfil.FlatAppearance.BorderSize = 0;
            this.btnMenuProfil.FlatStyle = FlatStyle.Flat;
            this.btnMenuProfil.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnMenuProfil.ForeColor = Color.FromArgb(228, 232, 238);
            this.btnMenuProfil.Location = new Point(14, 344);
            this.btnMenuProfil.Name = "btnMenuProfil";
            this.btnMenuProfil.Padding = new Padding(10, 0, 0, 0);
            this.btnMenuProfil.Size = new Size(202, 40);
            this.btnMenuProfil.TabIndex = 6;
            this.btnMenuProfil.Text = "Profilim";
            this.btnMenuProfil.TextAlign = ContentAlignment.MiddleLeft;
            this.btnMenuProfil.UseVisualStyleBackColor = false;
            this.btnMenuProfil.Click += new EventHandler(this.btnMenuProfil_Click);

            this.btnMenuYonetim.BackColor = Color.FromArgb(48, 42, 28);
            this.btnMenuYonetim.FlatAppearance.BorderSize = 0;
            this.btnMenuYonetim.FlatStyle = FlatStyle.Flat;
            this.btnMenuYonetim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnMenuYonetim.ForeColor = Color.FromArgb(219, 179, 92);
            this.btnMenuYonetim.Location = new Point(14, 398);
            this.btnMenuYonetim.Name = "btnMenuYonetim";
            this.btnMenuYonetim.Padding = new Padding(10, 0, 0, 0);
            this.btnMenuYonetim.Size = new Size(202, 42);
            this.btnMenuYonetim.TabIndex = 7;
            this.btnMenuYonetim.Text = "Yönetim Paneli";
            this.btnMenuYonetim.TextAlign = ContentAlignment.MiddleLeft;
            this.btnMenuYonetim.UseVisualStyleBackColor = false;
            this.btnMenuYonetim.Click += new EventHandler(this.btnMenuYonetim_Click);

            this.btnCikisYap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnCikisYap.BackColor = Color.FromArgb(155, 44, 44);
            this.btnCikisYap.FlatAppearance.BorderSize = 0;
            this.btnCikisYap.FlatStyle = FlatStyle.Flat;
            this.btnCikisYap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnCikisYap.ForeColor = Color.White;
            this.btnCikisYap.Location = new Point(14, 616);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new Size(202, 40);
            this.btnCikisYap.TabIndex = 8;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new EventHandler(this.btnCikisYap_Click);

            this.pnlIcerik.BackColor = Color.FromArgb(247, 245, 240);
            this.pnlIcerik.Controls.Add(this.btnYeniIkilem);
            this.pnlIcerik.Controls.Add(this.btnHizliOyVer);
            this.pnlIcerik.Controls.Add(this.btnDetayGor);
            this.pnlIcerik.Controls.Add(this.dgvIkilemler);
            this.pnlIcerik.Controls.Add(this.grpFiltre);
            this.pnlIcerik.Controls.Add(this.lblOzetBilgi);
            this.pnlIcerik.Controls.Add(this.lblSayfaBaslik);
            this.pnlIcerik.Dock = DockStyle.Fill;
            this.pnlIcerik.Location = new Point(230, 0);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new Size(930, 680);
            this.pnlIcerik.TabIndex = 1;

            this.lblSayfaBaslik.AutoSize = true;
            this.lblSayfaBaslik.Font = new Font("Georgia", 17F, FontStyle.Bold);
            this.lblSayfaBaslik.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblSayfaBaslik.Location = new Point(24, 20);
            this.lblSayfaBaslik.Name = "lblSayfaBaslik";
            this.lblSayfaBaslik.Size = new Size(256, 27);
            this.lblSayfaBaslik.TabIndex = 0;
            this.lblSayfaBaslik.Text = "Etik İkilemler Akışı";

            this.lblOzetBilgi.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblOzetBilgi.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblOzetBilgi.Location = new Point(26, 54);
            this.lblOzetBilgi.Name = "lblOzetBilgi";
            this.lblOzetBilgi.Size = new Size(880, 22);
            this.lblOzetBilgi.TabIndex = 1;
            this.lblOzetBilgi.Text = "Platform Özeti";

            this.grpFiltre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpFiltre.BackColor = Color.White;
            this.grpFiltre.Controls.Add(this.btnTemizle);
            this.grpFiltre.Controls.Add(this.btnFiltrele);
            this.grpFiltre.Controls.Add(this.cmbKategori);
            this.grpFiltre.Controls.Add(this.lblKategori);
            this.grpFiltre.Controls.Add(this.txtArama);
            this.grpFiltre.Controls.Add(this.lblAra);
            this.grpFiltre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpFiltre.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpFiltre.Location = new Point(24, 86);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new Size(882, 76);
            this.grpFiltre.TabIndex = 2;
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Arama ve Kategori Filtresi";

            this.lblAra.AutoSize = true;
            this.lblAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblAra.Location = new Point(16, 33);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new Size(32, 17);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Ara:";

            this.txtArama.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtArama.Location = new Point(54, 30);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new Size(270, 24);
            this.txtArama.TabIndex = 1;

            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblKategori.Location = new Point(342, 33);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new Size(60, 17);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori:";

            this.cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new Point(408, 29);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new Size(204, 24);
            this.cmbKategori.TabIndex = 3;

            this.btnFiltrele.BackColor = Color.FromArgb(46, 107, 98);
            this.btnFiltrele.FlatStyle = FlatStyle.Flat;
            this.btnFiltrele.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnFiltrele.ForeColor = Color.White;
            this.btnFiltrele.Location = new Point(630, 27);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new Size(112, 30);
            this.btnFiltrele.TabIndex = 4;
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new EventHandler(this.btnFiltrele_Click);

            this.btnTemizle.BackColor = Color.FromArgb(239, 236, 228);
            this.btnTemizle.FlatStyle = FlatStyle.Flat;
            this.btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnTemizle.ForeColor = Color.FromArgb(30, 36, 48);
            this.btnTemizle.Location = new Point(752, 27);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new Size(112, 30);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            this.dgvIkilemler.AllowUserToAddRows = false;
            this.dgvIkilemler.AllowUserToDeleteRows = false;
            this.dgvIkilemler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvIkilemler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIkilemler.BackgroundColor = Color.White;
            this.dgvIkilemler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIkilemler.Location = new Point(24, 176);
            this.dgvIkilemler.MultiSelect = false;
            this.dgvIkilemler.Name = "dgvIkilemler";
            this.dgvIkilemler.ReadOnly = true;
            this.dgvIkilemler.RowHeadersVisible = false;
            this.dgvIkilemler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvIkilemler.Size = new Size(882, 424);
            this.dgvIkilemler.TabIndex = 3;
            this.dgvIkilemler.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvIkilemler_CellDoubleClick);

            this.btnDetayGor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnDetayGor.BackColor = Color.FromArgb(46, 107, 98);
            this.btnDetayGor.FlatStyle = FlatStyle.Flat;
            this.btnDetayGor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnDetayGor.ForeColor = Color.White;
            this.btnDetayGor.Location = new Point(24, 616);
            this.btnDetayGor.Name = "btnDetayGor";
            this.btnDetayGor.Size = new Size(226, 40);
            this.btnDetayGor.TabIndex = 4;
            this.btnDetayGor.Text = "Seçili İkilemi İncele / Tartış";
            this.btnDetayGor.UseVisualStyleBackColor = false;
            this.btnDetayGor.Click += new EventHandler(this.btnDetayGor_Click);

            this.btnHizliOyVer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnHizliOyVer.BackColor = Color.FromArgb(181, 137, 46);
            this.btnHizliOyVer.FlatStyle = FlatStyle.Flat;
            this.btnHizliOyVer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnHizliOyVer.ForeColor = Color.White;
            this.btnHizliOyVer.Location = new Point(264, 616);
            this.btnHizliOyVer.Name = "btnHizliOyVer";
            this.btnHizliOyVer.Size = new Size(192, 40);
            this.btnHizliOyVer.TabIndex = 5;
            this.btnHizliOyVer.Text = "Seçili İkileme Oy Ver (+1)";
            this.btnHizliOyVer.UseVisualStyleBackColor = false;
            this.btnHizliOyVer.Click += new EventHandler(this.btnHizliOyVer_Click);

            this.btnYeniIkilem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnYeniIkilem.BackColor = Color.FromArgb(61, 78, 122);
            this.btnYeniIkilem.FlatStyle = FlatStyle.Flat;
            this.btnYeniIkilem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnYeniIkilem.ForeColor = Color.White;
            this.btnYeniIkilem.Location = new Point(700, 616);
            this.btnYeniIkilem.Name = "btnYeniIkilem";
            this.btnYeniIkilem.Size = new Size(206, 40);
            this.btnYeniIkilem.TabIndex = 6;
            this.btnYeniIkilem.Text = "+ Yeni Etik İkilem Ekle";
            this.btnYeniIkilem.UseVisualStyleBackColor = false;
            this.btnYeniIkilem.Click += new EventHandler(this.btnYeniIkilem_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1160, 680);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlMenu);
            this.MinimumSize = new Size(1060, 620);
            this.Name = "FrmAnaSayfa";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SophiaAğı - Etik İkilemler ve Felsefi Miras Platformu";
            this.Load += new EventHandler(this.FrmAnaSayfa_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlKullaniciKutusu.ResumeLayout(false);
            this.pnlIcerik.ResumeLayout(false);
            this.pnlIcerik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIkilemler)).EndInit();
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblMenuLogo;
        private Label lblMenuAlt;
        private Panel pnlKullaniciKutusu;
        private Label lblAktifAd;
        private Label lblAktifYetki;
        private Button btnMenuAkis;
        private Button btnMenuIkilemEkle;
        private Button btnMenuKutuphane;
        private Button btnMenuProfil;
        private Button btnMenuYonetim;
        private Button btnCikisYap;
        private Panel pnlIcerik;
        private Label lblSayfaBaslik;
        private Label lblOzetBilgi;
        private GroupBox grpFiltre;
        private Label lblAra;
        private TextBox txtArama;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Button btnFiltrele;
        private Button btnTemizle;
        private DataGridView dgvIkilemler;
        private Button btnDetayGor;
        private Button btnHizliOyVer;
        private Button btnYeniIkilem;
    }
}
