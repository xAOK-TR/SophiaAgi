using System;
using System.Drawing;
using System.Windows.Forms;

namespace SophiaAgi
{
    partial class FrmIkilemDetay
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
            this.grpIkilem = new GroupBox();
            this.btnIkilemOyVer = new Button();
            this.lblDenetimBilgi = new Label();
            this.lblOyBilgi = new Label();
            this.txtSenaryo = new TextBox();
            this.lblMeta = new Label();
            this.lblBaslik = new Label();
            this.grpArgumanlar = new GroupBox();
            this.lblArgumanSayisi = new Label();
            this.btnArgumanOyVer = new Button();
            this.btnArgumanOku = new Button();
            this.dgvArgumanlar = new DataGridView();
            this.grpYeniArguman = new GroupBox();
            this.btnKapat = new Button();
            this.btnArgumanTemizle = new Button();
            this.btnArgumanEkle = new Button();
            this.txtArgumanMetni = new TextBox();
            this.lblArgumanMetni = new Label();
            this.cmbKaynaklar = new ComboBox();
            this.lblKaynakSec = new Label();
            this.grpIkilem.SuspendLayout();
            this.grpArgumanlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArgumanlar)).BeginInit();
            this.grpYeniArguman.SuspendLayout();
            this.SuspendLayout();

            this.grpIkilem.BackColor = Color.White;
            this.grpIkilem.Controls.Add(this.btnIkilemOyVer);
            this.grpIkilem.Controls.Add(this.lblDenetimBilgi);
            this.grpIkilem.Controls.Add(this.lblOyBilgi);
            this.grpIkilem.Controls.Add(this.txtSenaryo);
            this.grpIkilem.Controls.Add(this.lblMeta);
            this.grpIkilem.Controls.Add(this.lblBaslik);
            this.grpIkilem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpIkilem.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpIkilem.Location = new Point(20, 14);
            this.grpIkilem.Name = "grpIkilem";
            this.grpIkilem.Size = new Size(980, 188);
            this.grpIkilem.TabIndex = 0;
            this.grpIkilem.TabStop = false;
            this.grpIkilem.Text = "Etik İkilem Detayı";

            this.lblBaslik.Font = new Font("Georgia", 13F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblBaslik.Location = new Point(16, 24);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(740, 28);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "İkilem Başlığı";

            this.lblMeta.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblMeta.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblMeta.Location = new Point(16, 54);
            this.lblMeta.Name = "lblMeta";
            this.lblMeta.Size = new Size(740, 20);
            this.lblMeta.TabIndex = 1;
            this.lblMeta.Text = "Kategori | Ekleyen | Tarih";

            this.txtSenaryo.BackColor = Color.FromArgb(247, 245, 240);
            this.txtSenaryo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtSenaryo.Location = new Point(16, 80);
            this.txtSenaryo.Multiline = true;
            this.txtSenaryo.Name = "txtSenaryo";
            this.txtSenaryo.ReadOnly = true;
            this.txtSenaryo.ScrollBars = ScrollBars.Vertical;
            this.txtSenaryo.Size = new Size(740, 94);
            this.txtSenaryo.TabIndex = 2;

            this.lblOyBilgi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblOyBilgi.ForeColor = Color.FromArgb(181, 137, 46);
            this.lblOyBilgi.Location = new Point(772, 26);
            this.lblOyBilgi.Name = "lblOyBilgi";
            this.lblOyBilgi.Size = new Size(192, 34);
            this.lblOyBilgi.TabIndex = 3;
            this.lblOyBilgi.Text = "Toplam Destek Oyu: 0";

            this.lblDenetimBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblDenetimBilgi.ForeColor = Color.FromArgb(46, 107, 98);
            this.lblDenetimBilgi.Location = new Point(772, 64);
            this.lblDenetimBilgi.Name = "lblDenetimBilgi";
            this.lblDenetimBilgi.Size = new Size(192, 42);
            this.lblDenetimBilgi.TabIndex = 4;
            this.lblDenetimBilgi.Text = "Akademik Denetim Durumu";

            this.btnIkilemOyVer.BackColor = Color.FromArgb(181, 137, 46);
            this.btnIkilemOyVer.FlatStyle = FlatStyle.Flat;
            this.btnIkilemOyVer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnIkilemOyVer.ForeColor = Color.White;
            this.btnIkilemOyVer.Location = new Point(772, 124);
            this.btnIkilemOyVer.Name = "btnIkilemOyVer";
            this.btnIkilemOyVer.Size = new Size(192, 42);
            this.btnIkilemOyVer.TabIndex = 5;
            this.btnIkilemOyVer.Text = "Bu İkileme Oy Ver (+1)";
            this.btnIkilemOyVer.UseVisualStyleBackColor = false;
            this.btnIkilemOyVer.Click += new EventHandler(this.btnIkilemOyVer_Click);

            this.grpArgumanlar.BackColor = Color.White;
            this.grpArgumanlar.Controls.Add(this.lblArgumanSayisi);
            this.grpArgumanlar.Controls.Add(this.btnArgumanOyVer);
            this.grpArgumanlar.Controls.Add(this.btnArgumanOku);
            this.grpArgumanlar.Controls.Add(this.dgvArgumanlar);
            this.grpArgumanlar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpArgumanlar.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpArgumanlar.Location = new Point(20, 212);
            this.grpArgumanlar.Name = "grpArgumanlar";
            this.grpArgumanlar.Size = new Size(980, 230);
            this.grpArgumanlar.TabIndex = 1;
            this.grpArgumanlar.TabStop = false;
            this.grpArgumanlar.Text = "Felsefi ve Edebi Argümanlar";

            this.dgvArgumanlar.AllowUserToAddRows = false;
            this.dgvArgumanlar.AllowUserToDeleteRows = false;
            this.dgvArgumanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArgumanlar.BackgroundColor = Color.FromArgb(247, 245, 240);
            this.dgvArgumanlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArgumanlar.Location = new Point(16, 26);
            this.dgvArgumanlar.MultiSelect = false;
            this.dgvArgumanlar.Name = "dgvArgumanlar";
            this.dgvArgumanlar.ReadOnly = true;
            this.dgvArgumanlar.RowHeadersVisible = false;
            this.dgvArgumanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvArgumanlar.Size = new Size(740, 188);
            this.dgvArgumanlar.TabIndex = 0;

            this.btnArgumanOku.BackColor = Color.FromArgb(61, 78, 122);
            this.btnArgumanOku.FlatStyle = FlatStyle.Flat;
            this.btnArgumanOku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnArgumanOku.ForeColor = Color.White;
            this.btnArgumanOku.Location = new Point(772, 26);
            this.btnArgumanOku.Name = "btnArgumanOku";
            this.btnArgumanOku.Size = new Size(192, 38);
            this.btnArgumanOku.TabIndex = 1;
            this.btnArgumanOku.Text = "Seçili Argümanı Oku";
            this.btnArgumanOku.UseVisualStyleBackColor = false;
            this.btnArgumanOku.Click += new EventHandler(this.btnArgumanOku_Click);

            this.btnArgumanOyVer.BackColor = Color.FromArgb(181, 137, 46);
            this.btnArgumanOyVer.FlatStyle = FlatStyle.Flat;
            this.btnArgumanOyVer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnArgumanOyVer.ForeColor = Color.White;
            this.btnArgumanOyVer.Location = new Point(772, 74);
            this.btnArgumanOyVer.Name = "btnArgumanOyVer";
            this.btnArgumanOyVer.Size = new Size(192, 38);
            this.btnArgumanOyVer.TabIndex = 2;
            this.btnArgumanOyVer.Text = "Argümana Oy Ver (+1)";
            this.btnArgumanOyVer.UseVisualStyleBackColor = false;
            this.btnArgumanOyVer.Click += new EventHandler(this.btnArgumanOyVer_Click);

            this.lblArgumanSayisi.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblArgumanSayisi.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblArgumanSayisi.Location = new Point(772, 128);
            this.lblArgumanSayisi.Name = "lblArgumanSayisi";
            this.lblArgumanSayisi.Size = new Size(192, 74);
            this.lblArgumanSayisi.TabIndex = 3;
            this.lblArgumanSayisi.Text = "Argüman özeti";

            this.grpYeniArguman.BackColor = Color.White;
            this.grpYeniArguman.Controls.Add(this.btnKapat);
            this.grpYeniArguman.Controls.Add(this.btnArgumanTemizle);
            this.grpYeniArguman.Controls.Add(this.btnArgumanEkle);
            this.grpYeniArguman.Controls.Add(this.txtArgumanMetni);
            this.grpYeniArguman.Controls.Add(this.lblArgumanMetni);
            this.grpYeniArguman.Controls.Add(this.cmbKaynaklar);
            this.grpYeniArguman.Controls.Add(this.lblKaynakSec);
            this.grpYeniArguman.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpYeniArguman.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpYeniArguman.Location = new Point(20, 452);
            this.grpYeniArguman.Name = "grpYeniArguman";
            this.grpYeniArguman.Size = new Size(980, 212);
            this.grpYeniArguman.TabIndex = 2;
            this.grpYeniArguman.TabStop = false;
            this.grpYeniArguman.Text = "Yeni Felsefi / Edebi Argüman Ekle";

            this.lblKaynakSec.AutoSize = true;
            this.lblKaynakSec.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblKaynakSec.Location = new Point(16, 32);
            this.lblKaynakSec.Name = "lblKaynakSec";
            this.lblKaynakSec.Size = new Size(102, 15);
            this.lblKaynakSec.TabIndex = 0;
            this.lblKaynakSec.Text = "Referans Kaynak:";

            this.cmbKaynaklar.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKaynaklar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.cmbKaynaklar.FormattingEnabled = true;
            this.cmbKaynaklar.Location = new Point(130, 28);
            this.cmbKaynaklar.Name = "cmbKaynaklar";
            this.cmbKaynaklar.Size = new Size(626, 24);
            this.cmbKaynaklar.TabIndex = 1;

            this.lblArgumanMetni.AutoSize = true;
            this.lblArgumanMetni.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblArgumanMetni.Location = new Point(16, 68);
            this.lblArgumanMetni.Name = "lblArgumanMetni";
            this.lblArgumanMetni.Size = new Size(88, 15);
            this.lblArgumanMetni.TabIndex = 2;
            this.lblArgumanMetni.Text = "Argümanınız:";

            this.txtArgumanMetni.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtArgumanMetni.Location = new Point(130, 64);
            this.txtArgumanMetni.Multiline = true;
            this.txtArgumanMetni.Name = "txtArgumanMetni";
            this.txtArgumanMetni.ScrollBars = ScrollBars.Vertical;
            this.txtArgumanMetni.Size = new Size(626, 128);
            this.txtArgumanMetni.TabIndex = 3;

            this.btnArgumanEkle.BackColor = Color.FromArgb(46, 107, 98);
            this.btnArgumanEkle.FlatStyle = FlatStyle.Flat;
            this.btnArgumanEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnArgumanEkle.ForeColor = Color.White;
            this.btnArgumanEkle.Location = new Point(772, 64);
            this.btnArgumanEkle.Name = "btnArgumanEkle";
            this.btnArgumanEkle.Size = new Size(192, 42);
            this.btnArgumanEkle.TabIndex = 4;
            this.btnArgumanEkle.Text = "Argümanı Ekle";
            this.btnArgumanEkle.UseVisualStyleBackColor = false;
            this.btnArgumanEkle.Click += new EventHandler(this.btnArgumanEkle_Click);

            this.btnArgumanTemizle.BackColor = Color.FromArgb(239, 236, 228);
            this.btnArgumanTemizle.FlatStyle = FlatStyle.Flat;
            this.btnArgumanTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnArgumanTemizle.ForeColor = Color.FromArgb(30, 36, 48);
            this.btnArgumanTemizle.Location = new Point(772, 116);
            this.btnArgumanTemizle.Name = "btnArgumanTemizle";
            this.btnArgumanTemizle.Size = new Size(192, 34);
            this.btnArgumanTemizle.TabIndex = 5;
            this.btnArgumanTemizle.Text = "Temizle";
            this.btnArgumanTemizle.UseVisualStyleBackColor = false;
            this.btnArgumanTemizle.Click += new EventHandler(this.btnArgumanTemizle_Click);

            this.btnKapat.BackColor = Color.FromArgb(30, 36, 48);
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.White;
            this.btnKapat.Location = new Point(772, 158);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(192, 34);
            this.btnKapat.TabIndex = 6;
            this.btnKapat.Text = "Geri Dön";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(247, 245, 240);
            this.ClientSize = new Size(1020, 680);
            this.Controls.Add(this.grpYeniArguman);
            this.Controls.Add(this.grpArgumanlar);
            this.Controls.Add(this.grpIkilem);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmIkilemDetay";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "SophiaAğı - Etik İkilem Tartışma Detayı";
            this.Load += new EventHandler(this.FrmIkilemDetay_Load);
            this.grpIkilem.ResumeLayout(false);
            this.grpIkilem.PerformLayout();
            this.grpArgumanlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArgumanlar)).EndInit();
            this.grpYeniArguman.ResumeLayout(false);
            this.grpYeniArguman.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private GroupBox grpIkilem;
        private Label lblBaslik;
        private Label lblMeta;
        private TextBox txtSenaryo;
        private Label lblOyBilgi;
        private Label lblDenetimBilgi;
        private Button btnIkilemOyVer;
        private GroupBox grpArgumanlar;
        private DataGridView dgvArgumanlar;
        private Button btnArgumanOku;
        private Button btnArgumanOyVer;
        private Label lblArgumanSayisi;
        private GroupBox grpYeniArguman;
        private Label lblKaynakSec;
        private ComboBox cmbKaynaklar;
        private Label lblArgumanMetni;
        private TextBox txtArgumanMetni;
        private Button btnArgumanEkle;
        private Button btnArgumanTemizle;
        private Button btnKapat;
    }
}
