using System;
using System.Drawing;
using System.Windows.Forms;

namespace SophiaAgi
{
    partial class FrmProfil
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
            this.grpKullanici = new GroupBox();
            this.pnlStatOy = new Panel();
            this.lblBaslikOy = new Label();
            this.lblSayiOy = new Label();
            this.pnlStatArguman = new Panel();
            this.lblBaslikArguman = new Label();
            this.lblSayiArguman = new Label();
            this.pnlStatIkilem = new Panel();
            this.lblBaslikIkilem = new Label();
            this.lblSayiIkilem = new Label();
            this.lblYetki = new Label();
            this.lblKullaniciAdi = new Label();
            this.lblAdSoyad = new Label();
            this.tabGecmis = new TabControl();
            this.tabIkilemlerim = new TabPage();
            this.dgvBenimIkilemlerim = new DataGridView();
            this.tabArgumanlarim = new TabPage();
            this.dgvBenimArgumanlarim = new DataGridView();
            this.btnKapat = new Button();
            this.grpKullanici.SuspendLayout();
            this.pnlStatOy.SuspendLayout();
            this.pnlStatArguman.SuspendLayout();
            this.pnlStatIkilem.SuspendLayout();
            this.tabGecmis.SuspendLayout();
            this.tabIkilemlerim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenimIkilemlerim)).BeginInit();
            this.tabArgumanlarim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenimArgumanlarim)).BeginInit();
            this.SuspendLayout();

            this.grpKullanici.BackColor = Color.White;
            this.grpKullanici.Controls.Add(this.pnlStatOy);
            this.grpKullanici.Controls.Add(this.pnlStatArguman);
            this.grpKullanici.Controls.Add(this.pnlStatIkilem);
            this.grpKullanici.Controls.Add(this.lblYetki);
            this.grpKullanici.Controls.Add(this.lblKullaniciAdi);
            this.grpKullanici.Controls.Add(this.lblAdSoyad);
            this.grpKullanici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpKullanici.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpKullanici.Location = new Point(20, 16);
            this.grpKullanici.Name = "grpKullanici";
            this.grpKullanici.Size = new Size(900, 134);
            this.grpKullanici.TabIndex = 0;
            this.grpKullanici.TabStop = false;
            this.grpKullanici.Text = "Kullanıcı Profil Özeti";

            this.lblAdSoyad.Font = new Font("Georgia", 15F, FontStyle.Bold);
            this.lblAdSoyad.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblAdSoyad.Location = new Point(18, 26);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new Size(436, 28);
            this.lblAdSoyad.TabIndex = 0;
            this.lblAdSoyad.Text = "Ad Soyad";

            this.lblKullaniciAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblKullaniciAdi.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblKullaniciAdi.Location = new Point(18, 58);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new Size(436, 20);
            this.lblKullaniciAdi.TabIndex = 1;
            this.lblKullaniciAdi.Text = "@kullanici";

            this.lblYetki.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblYetki.ForeColor = Color.FromArgb(46, 107, 98);
            this.lblYetki.Location = new Point(18, 84);
            this.lblYetki.Name = "lblYetki";
            this.lblYetki.Size = new Size(436, 36);
            this.lblYetki.TabIndex = 2;
            this.lblYetki.Text = "Yetki Bilgisi";

            this.pnlStatIkilem.BackColor = Color.FromArgb(247, 245, 240);
            this.pnlStatIkilem.Controls.Add(this.lblBaslikIkilem);
            this.pnlStatIkilem.Controls.Add(this.lblSayiIkilem);
            this.pnlStatIkilem.Location = new Point(468, 26);
            this.pnlStatIkilem.Name = "pnlStatIkilem";
            this.pnlStatIkilem.Size = new Size(132, 88);
            this.pnlStatIkilem.TabIndex = 3;

            this.lblSayiIkilem.Font = new Font("Georgia", 20F, FontStyle.Bold);
            this.lblSayiIkilem.ForeColor = Color.FromArgb(61, 78, 122);
            this.lblSayiIkilem.Location = new Point(6, 12);
            this.lblSayiIkilem.Name = "lblSayiIkilem";
            this.lblSayiIkilem.Size = new Size(120, 36);
            this.lblSayiIkilem.TabIndex = 0;
            this.lblSayiIkilem.Text = "0";
            this.lblSayiIkilem.TextAlign = ContentAlignment.MiddleCenter;

            this.lblBaslikIkilem.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblBaslikIkilem.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblBaslikIkilem.Location = new Point(6, 54);
            this.lblBaslikIkilem.Name = "lblBaslikIkilem";
            this.lblBaslikIkilem.Size = new Size(120, 22);
            this.lblBaslikIkilem.TabIndex = 1;
            this.lblBaslikIkilem.Text = "Açtığım İkilem";
            this.lblBaslikIkilem.TextAlign = ContentAlignment.MiddleCenter;

            this.pnlStatArguman.BackColor = Color.FromArgb(247, 245, 240);
            this.pnlStatArguman.Controls.Add(this.lblBaslikArguman);
            this.pnlStatArguman.Controls.Add(this.lblSayiArguman);
            this.pnlStatArguman.Location = new Point(610, 26);
            this.pnlStatArguman.Name = "pnlStatArguman";
            this.pnlStatArguman.Size = new Size(132, 88);
            this.pnlStatArguman.TabIndex = 4;

            this.lblSayiArguman.Font = new Font("Georgia", 20F, FontStyle.Bold);
            this.lblSayiArguman.ForeColor = Color.FromArgb(46, 107, 98);
            this.lblSayiArguman.Location = new Point(6, 12);
            this.lblSayiArguman.Name = "lblSayiArguman";
            this.lblSayiArguman.Size = new Size(120, 36);
            this.lblSayiArguman.TabIndex = 0;
            this.lblSayiArguman.Text = "0";
            this.lblSayiArguman.TextAlign = ContentAlignment.MiddleCenter;

            this.lblBaslikArguman.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblBaslikArguman.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblBaslikArguman.Location = new Point(6, 54);
            this.lblBaslikArguman.Name = "lblBaslikArguman";
            this.lblBaslikArguman.Size = new Size(120, 22);
            this.lblBaslikArguman.TabIndex = 1;
            this.lblBaslikArguman.Text = "Yazdığım Argüman";
            this.lblBaslikArguman.TextAlign = ContentAlignment.MiddleCenter;

            this.pnlStatOy.BackColor = Color.FromArgb(247, 245, 240);
            this.pnlStatOy.Controls.Add(this.lblBaslikOy);
            this.pnlStatOy.Controls.Add(this.lblSayiOy);
            this.pnlStatOy.Location = new Point(752, 26);
            this.pnlStatOy.Name = "pnlStatOy";
            this.pnlStatOy.Size = new Size(132, 88);
            this.pnlStatOy.TabIndex = 5;

            this.lblSayiOy.Font = new Font("Georgia", 20F, FontStyle.Bold);
            this.lblSayiOy.ForeColor = Color.FromArgb(181, 137, 46);
            this.lblSayiOy.Location = new Point(6, 12);
            this.lblSayiOy.Name = "lblSayiOy";
            this.lblSayiOy.Size = new Size(120, 36);
            this.lblSayiOy.TabIndex = 0;
            this.lblSayiOy.Text = "0";
            this.lblSayiOy.TextAlign = ContentAlignment.MiddleCenter;

            this.lblBaslikOy.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblBaslikOy.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblBaslikOy.Location = new Point(6, 54);
            this.lblBaslikOy.Name = "lblBaslikOy";
            this.lblBaslikOy.Size = new Size(120, 22);
            this.lblBaslikOy.TabIndex = 1;
            this.lblBaslikOy.Text = "Aldığım Toplam Oy";
            this.lblBaslikOy.TextAlign = ContentAlignment.MiddleCenter;

            this.tabGecmis.Controls.Add(this.tabIkilemlerim);
            this.tabGecmis.Controls.Add(this.tabArgumanlarim);
            this.tabGecmis.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.tabGecmis.Location = new Point(20, 162);
            this.tabGecmis.Name = "tabGecmis";
            this.tabGecmis.SelectedIndex = 0;
            this.tabGecmis.Size = new Size(900, 384);
            this.tabGecmis.TabIndex = 1;

            this.tabIkilemlerim.BackColor = Color.White;
            this.tabIkilemlerim.Controls.Add(this.dgvBenimIkilemlerim);
            this.tabIkilemlerim.Location = new Point(4, 26);
            this.tabIkilemlerim.Name = "tabIkilemlerim";
            this.tabIkilemlerim.Padding = new Padding(8);
            this.tabIkilemlerim.Size = new Size(892, 354);
            this.tabIkilemlerim.TabIndex = 0;
            this.tabIkilemlerim.Text = "Açtığım Etik İkilemler";

            this.dgvBenimIkilemlerim.AllowUserToAddRows = false;
            this.dgvBenimIkilemlerim.AllowUserToDeleteRows = false;
            this.dgvBenimIkilemlerim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBenimIkilemlerim.BackgroundColor = Color.White;
            this.dgvBenimIkilemlerim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBenimIkilemlerim.Dock = DockStyle.Fill;
            this.dgvBenimIkilemlerim.Location = new Point(8, 8);
            this.dgvBenimIkilemlerim.MultiSelect = false;
            this.dgvBenimIkilemlerim.Name = "dgvBenimIkilemlerim";
            this.dgvBenimIkilemlerim.ReadOnly = true;
            this.dgvBenimIkilemlerim.RowHeadersVisible = false;
            this.dgvBenimIkilemlerim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBenimIkilemlerim.Size = new Size(876, 338);
            this.dgvBenimIkilemlerim.TabIndex = 0;

            this.tabArgumanlarim.BackColor = Color.White;
            this.tabArgumanlarim.Controls.Add(this.dgvBenimArgumanlarim);
            this.tabArgumanlarim.Location = new Point(4, 26);
            this.tabArgumanlarim.Name = "tabArgumanlarim";
            this.tabArgumanlarim.Padding = new Padding(8);
            this.tabArgumanlarim.Size = new Size(892, 354);
            this.tabArgumanlarim.TabIndex = 1;
            this.tabArgumanlarim.Text = "Yazdığım Felsefi Argümanlar";

            this.dgvBenimArgumanlarim.AllowUserToAddRows = false;
            this.dgvBenimArgumanlarim.AllowUserToDeleteRows = false;
            this.dgvBenimArgumanlarim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBenimArgumanlarim.BackgroundColor = Color.White;
            this.dgvBenimArgumanlarim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBenimArgumanlarim.Dock = DockStyle.Fill;
            this.dgvBenimArgumanlarim.Location = new Point(8, 8);
            this.dgvBenimArgumanlarim.MultiSelect = false;
            this.dgvBenimArgumanlarim.Name = "dgvBenimArgumanlarim";
            this.dgvBenimArgumanlarim.ReadOnly = true;
            this.dgvBenimArgumanlarim.RowHeadersVisible = false;
            this.dgvBenimArgumanlarim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBenimArgumanlarim.Size = new Size(876, 338);
            this.dgvBenimArgumanlarim.TabIndex = 0;

            this.btnKapat.BackColor = Color.FromArgb(30, 36, 48);
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.White;
            this.btnKapat.Location = new Point(760, 558);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(160, 36);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(247, 245, 240);
            this.ClientSize = new Size(940, 610);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.tabGecmis);
            this.Controls.Add(this.grpKullanici);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmProfil";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "SophiaAğı - Kullanıcı Profili";
            this.Load += new EventHandler(this.FrmProfil_Load);
            this.grpKullanici.ResumeLayout(false);
            this.pnlStatOy.ResumeLayout(false);
            this.pnlStatArguman.ResumeLayout(false);
            this.pnlStatIkilem.ResumeLayout(false);
            this.tabGecmis.ResumeLayout(false);
            this.tabIkilemlerim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenimIkilemlerim)).EndInit();
            this.tabArgumanlarim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenimArgumanlarim)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private GroupBox grpKullanici;
        private Label lblAdSoyad;
        private Label lblKullaniciAdi;
        private Label lblYetki;
        private Panel pnlStatIkilem;
        private Label lblSayiIkilem;
        private Label lblBaslikIkilem;
        private Panel pnlStatArguman;
        private Label lblSayiArguman;
        private Label lblBaslikArguman;
        private Panel pnlStatOy;
        private Label lblSayiOy;
        private Label lblBaslikOy;
        private TabControl tabGecmis;
        private TabPage tabIkilemlerim;
        private DataGridView dgvBenimIkilemlerim;
        private TabPage tabArgumanlarim;
        private DataGridView dgvBenimArgumanlarim;
        private Button btnKapat;
    }
}
