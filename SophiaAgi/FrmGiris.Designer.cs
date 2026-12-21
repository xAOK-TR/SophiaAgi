using System;
using System.Drawing;
using System.Windows.Forms;

namespace SophiaAgi
{
    partial class FrmGiris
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
            this.pnlSol = new Panel();
            this.grpTestHesaplari = new GroupBox();
            this.lblDemoNot = new Label();
            this.lblDemoYonetici = new Label();
            this.lblDemoStandart = new Label();
            this.pnlAlinti = new Panel();
            this.lblAlintiAlt = new Label();
            this.lblAlintiMetin = new Label();
            this.lblSka = new Label();
            this.lblAltBaslik = new Label();
            this.lblLogo = new Label();
            this.pnlSag = new Panel();
            this.tabGirisKayit = new TabControl();
            this.tabGiris = new TabPage();
            this.lblGirisBilgi = new Label();
            this.btnGirisYap = new Button();
            this.chkSifreGoster = new CheckBox();
            this.txtGirisSifre = new TextBox();
            this.lblGirisSifre = new Label();
            this.txtGirisKullanici = new TextBox();
            this.lblGirisKullanici = new Label();
            this.tabKayit = new TabPage();
            this.btnKayitTemizle = new Button();
            this.btnKayitOl = new Button();
            this.lblKayitYetkiNot = new Label();
            this.txtKayitSifre = new TextBox();
            this.lblKayitSifre = new Label();
            this.txtKayitKullanici = new TextBox();
            this.lblKayitKullanici = new Label();
            this.txtKayitAdSoyad = new TextBox();
            this.lblKayitAdSoyad = new Label();
            this.lblYonerge = new Label();
            this.lblHosGeldin = new Label();
            this.pnlSol.SuspendLayout();
            this.grpTestHesaplari.SuspendLayout();
            this.pnlAlinti.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.tabGirisKayit.SuspendLayout();
            this.tabGiris.SuspendLayout();
            this.tabKayit.SuspendLayout();
            this.SuspendLayout();

            this.pnlSol.BackColor = Color.FromArgb(30, 36, 48);
            this.pnlSol.Controls.Add(this.grpTestHesaplari);
            this.pnlSol.Controls.Add(this.pnlAlinti);
            this.pnlSol.Controls.Add(this.lblSka);
            this.pnlSol.Controls.Add(this.lblAltBaslik);
            this.pnlSol.Controls.Add(this.lblLogo);
            this.pnlSol.Location = new Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new Size(390, 560);
            this.pnlSol.TabIndex = 0;

            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new Font("Georgia", 24F, FontStyle.Bold);
            this.lblLogo.ForeColor = Color.FromArgb(219, 179, 92);
            this.lblLogo.Location = new Point(30, 32);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new Size(190, 38);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "SophiaAğı";

            this.lblAltBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblAltBaslik.ForeColor = Color.FromArgb(238, 234, 224);
            this.lblAltBaslik.Location = new Point(32, 78);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new Size(326, 42);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Etik İkilemler ve Felsefi Miras Platformu";

            this.lblSka.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblSka.ForeColor = Color.FromArgb(182, 191, 206);
            this.lblSka.Location = new Point(32, 126);
            this.lblSka.Name = "lblSka";
            this.lblSka.Size = new Size(326, 56);
            this.lblSka.TabIndex = 2;
            this.lblSka.Text = "Sürdürülebilir Kalkınma Amaçları:\n• Madde 4 - Nitelikli Eğitim\n• Madde 16 - Barış, Adalet ve Güçlü Kurumlar";

            this.pnlAlinti.BackColor = Color.FromArgb(40, 48, 64);
            this.pnlAlinti.Controls.Add(this.lblAlintiAlt);
            this.pnlAlinti.Controls.Add(this.lblAlintiMetin);
            this.pnlAlinti.Location = new Point(32, 198);
            this.pnlAlinti.Name = "pnlAlinti";
            this.pnlAlinti.Size = new Size(326, 140);
            this.pnlAlinti.TabIndex = 3;

            this.lblAlintiMetin.Font = new Font("Georgia", 9.5F, FontStyle.Italic);
            this.lblAlintiMetin.ForeColor = Color.White;
            this.lblAlintiMetin.Location = new Point(14, 14);
            this.lblAlintiMetin.Name = "lblAlintiMetin";
            this.lblAlintiMetin.Size = new Size(298, 90);
            this.lblAlintiMetin.TabIndex = 0;
            this.lblAlintiMetin.Text = "\"Günlük hayattaki ahlaki ikilemleri klasik mitoloji, Dante'nin ahlaki katmanları ve 16. yüzyıl Divan tasavvufu ışığında birlikte tartışalım.\"";

            this.lblAlintiAlt.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblAlintiAlt.ForeColor = Color.FromArgb(219, 179, 92);
            this.lblAlintiAlt.Location = new Point(14, 108);
            this.lblAlintiAlt.Name = "lblAlintiAlt";
            this.lblAlintiAlt.Size = new Size(298, 20);
            this.lblAlintiAlt.TabIndex = 1;
            this.lblAlintiAlt.Text = "— SophiaAğı Felsefe ve Etik Arşivi";

            this.grpTestHesaplari.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpTestHesaplari.ForeColor = Color.FromArgb(219, 179, 92);
            this.grpTestHesaplari.Controls.Add(this.lblDemoNot);
            this.grpTestHesaplari.Controls.Add(this.lblDemoYonetici);
            this.grpTestHesaplari.Controls.Add(this.lblDemoStandart);
            this.grpTestHesaplari.Location = new Point(32, 356);
            this.grpTestHesaplari.Name = "grpTestHesaplari";
            this.grpTestHesaplari.Size = new Size(326, 172);
            this.grpTestHesaplari.TabIndex = 4;
            this.grpTestHesaplari.TabStop = false;
            this.grpTestHesaplari.Text = "Hazır Demo Hesapları";

            this.lblDemoStandart.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblDemoStandart.ForeColor = Color.White;
            this.lblDemoStandart.Location = new Point(14, 28);
            this.lblDemoStandart.Name = "lblDemoStandart";
            this.lblDemoStandart.Size = new Size(298, 42);
            this.lblDemoStandart.TabIndex = 0;
            this.lblDemoStandart.Text = "Standart Üye:\nKullanıcı Adı: zeynep   |   Şifre: 1234";

            this.lblDemoYonetici.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblDemoYonetici.ForeColor = Color.White;
            this.lblDemoYonetici.Location = new Point(14, 78);
            this.lblDemoYonetici.Name = "lblDemoYonetici";
            this.lblDemoYonetici.Size = new Size(298, 42);
            this.lblDemoYonetici.TabIndex = 1;
            this.lblDemoYonetici.Text = "Üst Düzey Yönetici:\nKullanıcı Adı: selim    |   Şifre: 1234";

            this.lblDemoNot.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            this.lblDemoNot.ForeColor = Color.FromArgb(182, 191, 206);
            this.lblDemoNot.Location = new Point(14, 128);
            this.lblDemoNot.Name = "lblDemoNot";
            this.lblDemoNot.Size = new Size(298, 32);
            this.lblDemoNot.TabIndex = 2;
            this.lblDemoNot.Text = "* Yeni kayıt açtığınızda Standart Üye yetkisiyle sisteme eklenirsiniz.";

            this.pnlSag.BackColor = Color.FromArgb(247, 245, 240);
            this.pnlSag.Controls.Add(this.tabGirisKayit);
            this.pnlSag.Controls.Add(this.lblYonerge);
            this.pnlSag.Controls.Add(this.lblHosGeldin);
            this.pnlSag.Location = new Point(390, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new Size(530, 560);
            this.pnlSag.TabIndex = 1;

            this.lblHosGeldin.AutoSize = true;
            this.lblHosGeldin.Font = new Font("Georgia", 16F, FontStyle.Bold);
            this.lblHosGeldin.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblHosGeldin.Location = new Point(36, 30);
            this.lblHosGeldin.Name = "lblHosGeldin";
            this.lblHosGeldin.Size = new Size(195, 26);
            this.lblHosGeldin.TabIndex = 0;
            this.lblHosGeldin.Text = "Platforma Giriş";

            this.lblYonerge.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblYonerge.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblYonerge.Location = new Point(38, 64);
            this.lblYonerge.Name = "lblYonerge";
            this.lblYonerge.Size = new Size(454, 24);
            this.lblYonerge.TabIndex = 1;
            this.lblYonerge.Text = "Mevcut hesabınızla giriş yapın veya yeni kullanıcı kaydı oluşturun.";

            this.tabGirisKayit.Controls.Add(this.tabGiris);
            this.tabGirisKayit.Controls.Add(this.tabKayit);
            this.tabGirisKayit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.tabGirisKayit.Location = new Point(36, 102);
            this.tabGirisKayit.Name = "tabGirisKayit";
            this.tabGirisKayit.SelectedIndex = 0;
            this.tabGirisKayit.Size = new Size(458, 426);
            this.tabGirisKayit.TabIndex = 2;

            this.tabGiris.BackColor = Color.White;
            this.tabGiris.Controls.Add(this.lblGirisBilgi);
            this.tabGiris.Controls.Add(this.btnGirisYap);
            this.tabGiris.Controls.Add(this.chkSifreGoster);
            this.tabGiris.Controls.Add(this.txtGirisSifre);
            this.tabGiris.Controls.Add(this.lblGirisSifre);
            this.tabGiris.Controls.Add(this.txtGirisKullanici);
            this.tabGiris.Controls.Add(this.lblGirisKullanici);
            this.tabGiris.Location = new Point(4, 26);
            this.tabGiris.Name = "tabGiris";
            this.tabGiris.Padding = new Padding(3);
            this.tabGiris.Size = new Size(450, 396);
            this.tabGiris.TabIndex = 0;
            this.tabGiris.Text = "Giriş Yap";

            this.lblGirisKullanici.AutoSize = true;
            this.lblGirisKullanici.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblGirisKullanici.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblGirisKullanici.Location = new Point(32, 36);
            this.lblGirisKullanici.Name = "lblGirisKullanici";
            this.lblGirisKullanici.Size = new Size(96, 17);
            this.lblGirisKullanici.TabIndex = 0;
            this.lblGirisKullanici.Text = "Kullanıcı Adı:";

            this.txtGirisKullanici.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.txtGirisKullanici.Location = new Point(32, 60);
            this.txtGirisKullanici.Name = "txtGirisKullanici";
            this.txtGirisKullanici.Size = new Size(382, 26);
            this.txtGirisKullanici.TabIndex = 1;

            this.lblGirisSifre.AutoSize = true;
            this.lblGirisSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblGirisSifre.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblGirisSifre.Location = new Point(32, 108);
            this.lblGirisSifre.Name = "lblGirisSifre";
            this.lblGirisSifre.Size = new Size(42, 17);
            this.lblGirisSifre.TabIndex = 2;
            this.lblGirisSifre.Text = "Şifre:";

            this.txtGirisSifre.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.txtGirisSifre.Location = new Point(32, 132);
            this.txtGirisSifre.Name = "txtGirisSifre";
            this.txtGirisSifre.Size = new Size(382, 26);
            this.txtGirisSifre.TabIndex = 3;
            this.txtGirisSifre.UseSystemPasswordChar = true;

            this.chkSifreGoster.AutoSize = true;
            this.chkSifreGoster.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.chkSifreGoster.ForeColor = Color.FromArgb(95, 102, 114);
            this.chkSifreGoster.Location = new Point(32, 172);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new Size(98, 19);
            this.chkSifreGoster.TabIndex = 4;
            this.chkSifreGoster.Text = "Şifreyi Göster";
            this.chkSifreGoster.UseVisualStyleBackColor = true;
            this.chkSifreGoster.CheckedChanged += new EventHandler(this.chkSifreGoster_CheckedChanged);

            this.btnGirisYap.BackColor = Color.FromArgb(46, 107, 98);
            this.btnGirisYap.FlatStyle = FlatStyle.Flat;
            this.btnGirisYap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnGirisYap.ForeColor = Color.White;
            this.btnGirisYap.Location = new Point(32, 214);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new Size(382, 42);
            this.btnGirisYap.TabIndex = 5;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.UseVisualStyleBackColor = false;
            this.btnGirisYap.Click += new EventHandler(this.btnGirisYap_Click);

            this.lblGirisBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblGirisBilgi.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblGirisBilgi.Location = new Point(32, 278);
            this.lblGirisBilgi.Name = "lblGirisBilgi";
            this.lblGirisBilgi.Size = new Size(382, 66);
            this.lblGirisBilgi.TabIndex = 6;
            this.lblGirisBilgi.Text = "Bilgi: Yönetici hesabıyla (selim / 1234) giriş yaptığınızda tartışmaları denetleyebilir ve sisteme yeni referans kaynaklar ekleyebilirsiniz.";

            this.tabKayit.BackColor = Color.White;
            this.tabKayit.Controls.Add(this.btnKayitTemizle);
            this.tabKayit.Controls.Add(this.btnKayitOl);
            this.tabKayit.Controls.Add(this.lblKayitYetkiNot);
            this.tabKayit.Controls.Add(this.txtKayitSifre);
            this.tabKayit.Controls.Add(this.lblKayitSifre);
            this.tabKayit.Controls.Add(this.txtKayitKullanici);
            this.tabKayit.Controls.Add(this.lblKayitKullanici);
            this.tabKayit.Controls.Add(this.txtKayitAdSoyad);
            this.tabKayit.Controls.Add(this.lblKayitAdSoyad);
            this.tabKayit.Location = new Point(4, 26);
            this.tabKayit.Name = "tabKayit";
            this.tabKayit.Padding = new Padding(3);
            this.tabKayit.Size = new Size(450, 396);
            this.tabKayit.TabIndex = 1;
            this.tabKayit.Text = "Yeni Kayıt";

            this.lblKayitAdSoyad.AutoSize = true;
            this.lblKayitAdSoyad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblKayitAdSoyad.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblKayitAdSoyad.Location = new Point(32, 28);
            this.lblKayitAdSoyad.Name = "lblKayitAdSoyad";
            this.lblKayitAdSoyad.Size = new Size(73, 17);
            this.lblKayitAdSoyad.TabIndex = 0;
            this.lblKayitAdSoyad.Text = "Ad Soyad:";

            this.txtKayitAdSoyad.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.txtKayitAdSoyad.Location = new Point(32, 52);
            this.txtKayitAdSoyad.Name = "txtKayitAdSoyad";
            this.txtKayitAdSoyad.Size = new Size(382, 26);
            this.txtKayitAdSoyad.TabIndex = 1;

            this.lblKayitKullanici.AutoSize = true;
            this.lblKayitKullanici.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblKayitKullanici.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblKayitKullanici.Location = new Point(32, 94);
            this.lblKayitKullanici.Name = "lblKayitKullanici";
            this.lblKayitKullanici.Size = new Size(96, 17);
            this.lblKayitKullanici.TabIndex = 2;
            this.lblKayitKullanici.Text = "Kullanıcı Adı:";

            this.txtKayitKullanici.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.txtKayitKullanici.Location = new Point(32, 118);
            this.txtKayitKullanici.Name = "txtKayitKullanici";
            this.txtKayitKullanici.Size = new Size(382, 26);
            this.txtKayitKullanici.TabIndex = 3;

            this.lblKayitSifre.AutoSize = true;
            this.lblKayitSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblKayitSifre.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblKayitSifre.Location = new Point(32, 160);
            this.lblKayitSifre.Name = "lblKayitSifre";
            this.lblKayitSifre.Size = new Size(165, 17);
            this.lblKayitSifre.TabIndex = 4;
            this.lblKayitSifre.Text = "Şifre (en az 4 karakter):";

            this.txtKayitSifre.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.txtKayitSifre.Location = new Point(32, 184);
            this.txtKayitSifre.Name = "txtKayitSifre";
            this.txtKayitSifre.Size = new Size(382, 26);
            this.txtKayitSifre.TabIndex = 5;
            this.txtKayitSifre.UseSystemPasswordChar = true;

            this.lblKayitYetkiNot.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblKayitYetkiNot.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblKayitYetkiNot.Location = new Point(32, 226);
            this.lblKayitYetkiNot.Name = "lblKayitYetkiNot";
            this.lblKayitYetkiNot.Size = new Size(382, 36);
            this.lblKayitYetkiNot.TabIndex = 6;
            this.lblKayitYetkiNot.Text = "Yeni kayıtlar temel yetki seviyesinde (Standart Üye) oluşturulur.";

            this.btnKayitOl.BackColor = Color.FromArgb(61, 78, 122);
            this.btnKayitOl.FlatStyle = FlatStyle.Flat;
            this.btnKayitOl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnKayitOl.ForeColor = Color.White;
            this.btnKayitOl.Location = new Point(32, 278);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new Size(244, 40);
            this.btnKayitOl.TabIndex = 7;
            this.btnKayitOl.Text = "Kayıt Ol";
            this.btnKayitOl.UseVisualStyleBackColor = false;
            this.btnKayitOl.Click += new EventHandler(this.btnKayitOl_Click);

            this.btnKayitTemizle.BackColor = Color.FromArgb(239, 236, 228);
            this.btnKayitTemizle.FlatStyle = FlatStyle.Flat;
            this.btnKayitTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnKayitTemizle.ForeColor = Color.FromArgb(30, 36, 48);
            this.btnKayitTemizle.Location = new Point(288, 278);
            this.btnKayitTemizle.Name = "btnKayitTemizle";
            this.btnKayitTemizle.Size = new Size(126, 40);
            this.btnKayitTemizle.TabIndex = 8;
            this.btnKayitTemizle.Text = "Temizle";
            this.btnKayitTemizle.UseVisualStyleBackColor = false;
            this.btnKayitTemizle.Click += new EventHandler(this.btnKayitTemizle_Click);

            this.AcceptButton = this.btnGirisYap;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(920, 560);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmGiris";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SophiaAğı - Giriş ve Kayıt";
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.grpTestHesaplari.ResumeLayout(false);
            this.pnlAlinti.ResumeLayout(false);
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.tabGirisKayit.ResumeLayout(false);
            this.tabGiris.ResumeLayout(false);
            this.tabGiris.PerformLayout();
            this.tabKayit.ResumeLayout(false);
            this.tabKayit.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlSol;
        private Label lblLogo;
        private Label lblAltBaslik;
        private Label lblSka;
        private Panel pnlAlinti;
        private Label lblAlintiMetin;
        private Label lblAlintiAlt;
        private GroupBox grpTestHesaplari;
        private Label lblDemoStandart;
        private Label lblDemoYonetici;
        private Label lblDemoNot;
        private Panel pnlSag;
        private Label lblHosGeldin;
        private Label lblYonerge;
        private TabControl tabGirisKayit;
        private TabPage tabGiris;
        private Label lblGirisKullanici;
        private TextBox txtGirisKullanici;
        private Label lblGirisSifre;
        private TextBox txtGirisSifre;
        private CheckBox chkSifreGoster;
        private Button btnGirisYap;
        private Label lblGirisBilgi;
        private TabPage tabKayit;
        private Label lblKayitAdSoyad;
        private TextBox txtKayitAdSoyad;
        private Label lblKayitKullanici;
        private TextBox txtKayitKullanici;
        private Label lblKayitSifre;
        private TextBox txtKayitSifre;
        private Label lblKayitYetkiNot;
        private Button btnKayitOl;
        private Button btnKayitTemizle;
    }
}
