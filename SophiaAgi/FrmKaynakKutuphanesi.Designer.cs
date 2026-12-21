using System;
using System.Drawing;
using System.Windows.Forms;

namespace SophiaAgi
{
    partial class FrmKaynakKutuphanesi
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
            this.grpKaynakFiltre = new GroupBox();
            this.btnTemizle = new Button();
            this.btnFiltrele = new Button();
            this.cmbDonem = new ComboBox();
            this.lblDonem = new Label();
            this.txtAra = new TextBox();
            this.lblAra = new Label();
            this.grpListe = new GroupBox();
            this.lstKaynaklar = new ListBox();
            this.grpDetay = new GroupBox();
            this.btnKapat = new Button();
            this.lstKavramlar = new ListBox();
            this.lblKavramBaslik = new Label();
            this.txtOgreti = new TextBox();
            this.lblOgretiBaslik = new Label();
            this.lblYazarDonem = new Label();
            this.lblEserAdi = new Label();
            this.grpKaynakFiltre.SuspendLayout();
            this.grpListe.SuspendLayout();
            this.grpDetay.SuspendLayout();
            this.SuspendLayout();

            this.lblSayfaBaslik.AutoSize = true;
            this.lblSayfaBaslik.Font = new Font("Georgia", 16F, FontStyle.Bold);
            this.lblSayfaBaslik.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblSayfaBaslik.Location = new Point(22, 16);
            this.lblSayfaBaslik.Name = "lblSayfaBaslik";
            this.lblSayfaBaslik.Size = new Size(412, 26);
            this.lblSayfaBaslik.TabIndex = 0;
            this.lblSayfaBaslik.Text = "Felsefi ve Edebi Miras Kütüphanesi";

            this.grpKaynakFiltre.BackColor = Color.White;
            this.grpKaynakFiltre.Controls.Add(this.btnTemizle);
            this.grpKaynakFiltre.Controls.Add(this.btnFiltrele);
            this.grpKaynakFiltre.Controls.Add(this.cmbDonem);
            this.grpKaynakFiltre.Controls.Add(this.lblDonem);
            this.grpKaynakFiltre.Controls.Add(this.txtAra);
            this.grpKaynakFiltre.Controls.Add(this.lblAra);
            this.grpKaynakFiltre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpKaynakFiltre.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpKaynakFiltre.Location = new Point(22, 54);
            this.grpKaynakFiltre.Name = "grpKaynakFiltre";
            this.grpKaynakFiltre.Size = new Size(956, 68);
            this.grpKaynakFiltre.TabIndex = 1;
            this.grpKaynakFiltre.TabStop = false;
            this.grpKaynakFiltre.Text = "Kaynak Ara ve Dönem Filtrele";

            this.lblAra.AutoSize = true;
            this.lblAra.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblAra.Location = new Point(16, 30);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new Size(30, 15);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Ara:";

            this.txtAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtAra.Location = new Point(54, 27);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new Size(260, 24);
            this.txtAra.TabIndex = 1;

            this.lblDonem.AutoSize = true;
            this.lblDonem.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblDonem.Location = new Point(332, 30);
            this.lblDonem.Name = "lblDonem";
            this.lblDonem.Size = new Size(50, 15);
            this.lblDonem.TabIndex = 2;
            this.lblDonem.Text = "Dönem:";

            this.cmbDonem.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDonem.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.cmbDonem.FormattingEnabled = true;
            this.cmbDonem.Location = new Point(390, 27);
            this.cmbDonem.Name = "cmbDonem";
            this.cmbDonem.Size = new Size(254, 24);
            this.cmbDonem.TabIndex = 3;

            this.btnFiltrele.BackColor = Color.FromArgb(46, 107, 98);
            this.btnFiltrele.FlatStyle = FlatStyle.Flat;
            this.btnFiltrele.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnFiltrele.ForeColor = Color.White;
            this.btnFiltrele.Location = new Point(662, 25);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new Size(134, 28);
            this.btnFiltrele.TabIndex = 4;
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new EventHandler(this.btnFiltrele_Click);

            this.btnTemizle.BackColor = Color.FromArgb(239, 236, 228);
            this.btnTemizle.FlatStyle = FlatStyle.Flat;
            this.btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnTemizle.ForeColor = Color.FromArgb(30, 36, 48);
            this.btnTemizle.Location = new Point(808, 25);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new Size(132, 28);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            this.grpListe.BackColor = Color.White;
            this.grpListe.Controls.Add(this.lstKaynaklar);
            this.grpListe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpListe.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpListe.Location = new Point(22, 134);
            this.grpListe.Name = "grpListe";
            this.grpListe.Size = new Size(410, 464);
            this.grpListe.TabIndex = 2;
            this.grpListe.TabStop = false;
            this.grpListe.Text = "Kayıtlı Referans Eserler";

            this.lstKaynaklar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lstKaynaklar.FormattingEnabled = true;
            this.lstKaynaklar.ItemHeight = 20;
            this.lstKaynaklar.Location = new Point(14, 28);
            this.lstKaynaklar.Name = "lstKaynaklar";
            this.lstKaynaklar.Size = new Size(382, 420);
            this.lstKaynaklar.TabIndex = 0;
            this.lstKaynaklar.SelectedIndexChanged += new EventHandler(this.lstKaynaklar_SelectedIndexChanged);

            this.grpDetay.BackColor = Color.White;
            this.grpDetay.Controls.Add(this.btnKapat);
            this.grpDetay.Controls.Add(this.lstKavramlar);
            this.grpDetay.Controls.Add(this.lblKavramBaslik);
            this.grpDetay.Controls.Add(this.txtOgreti);
            this.grpDetay.Controls.Add(this.lblOgretiBaslik);
            this.grpDetay.Controls.Add(this.lblYazarDonem);
            this.grpDetay.Controls.Add(this.lblEserAdi);
            this.grpDetay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpDetay.ForeColor = Color.FromArgb(30, 36, 48);
            this.grpDetay.Location = new Point(448, 134);
            this.grpDetay.Name = "grpDetay";
            this.grpDetay.Size = new Size(530, 464);
            this.grpDetay.TabIndex = 3;
            this.grpDetay.TabStop = false;
            this.grpDetay.Text = "Seçili Eserin Ahlaki Öğretisi";

            this.lblEserAdi.Font = new Font("Georgia", 13F, FontStyle.Bold);
            this.lblEserAdi.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblEserAdi.Location = new Point(18, 28);
            this.lblEserAdi.Name = "lblEserAdi";
            this.lblEserAdi.Size = new Size(494, 34);
            this.lblEserAdi.TabIndex = 0;
            this.lblEserAdi.Text = "Bir eser seçiniz";

            this.lblYazarDonem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblYazarDonem.ForeColor = Color.FromArgb(181, 137, 46);
            this.lblYazarDonem.Location = new Point(18, 66);
            this.lblYazarDonem.Name = "lblYazarDonem";
            this.lblYazarDonem.Size = new Size(494, 22);
            this.lblYazarDonem.TabIndex = 1;
            this.lblYazarDonem.Text = "Yazar | Dönem";

            this.lblOgretiBaslik.AutoSize = true;
            this.lblOgretiBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblOgretiBaslik.Location = new Point(18, 100);
            this.lblOgretiBaslik.Name = "lblOgretiBaslik";
            this.lblOgretiBaslik.Size = new Size(192, 15);
            this.lblOgretiBaslik.TabIndex = 2;
            this.lblOgretiBaslik.Text = "Temel Ahlaki ve Felsefi Öğreti:";

            this.txtOgreti.BackColor = Color.FromArgb(247, 245, 240);
            this.txtOgreti.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtOgreti.Location = new Point(18, 122);
            this.txtOgreti.Multiline = true;
            this.txtOgreti.Name = "txtOgreti";
            this.txtOgreti.ReadOnly = true;
            this.txtOgreti.ScrollBars = ScrollBars.Vertical;
            this.txtOgreti.Size = new Size(494, 152);
            this.txtOgreti.TabIndex = 3;

            this.lblKavramBaslik.AutoSize = true;
            this.lblKavramBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblKavramBaslik.Location = new Point(18, 286);
            this.lblKavramBaslik.Name = "lblKavramBaslik";
            this.lblKavramBaslik.Size = new Size(146, 15);
            this.lblKavramBaslik.TabIndex = 4;
            this.lblKavramBaslik.Text = "Anahtar Kavramlar:";

            this.lstKavramlar.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lstKavramlar.FormattingEnabled = true;
            this.lstKavramlar.ItemHeight = 16;
            this.lstKavramlar.Location = new Point(18, 308);
            this.lstKavramlar.Name = "lstKavramlar";
            this.lstKavramlar.Size = new Size(494, 92);
            this.lstKavramlar.TabIndex = 5;

            this.btnKapat.BackColor = Color.FromArgb(30, 36, 48);
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.White;
            this.btnKapat.Location = new Point(362, 414);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(150, 36);
            this.btnKapat.TabIndex = 6;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(247, 245, 240);
            this.ClientSize = new Size(1000, 620);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.grpListe);
            this.Controls.Add(this.grpKaynakFiltre);
            this.Controls.Add(this.lblSayfaBaslik);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmKaynakKutuphanesi";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "SophiaAğı - Felsefi Miras Kütüphanesi";
            this.Load += new EventHandler(this.FrmKaynakKutuphanesi_Load);
            this.grpKaynakFiltre.ResumeLayout(false);
            this.grpKaynakFiltre.PerformLayout();
            this.grpListe.ResumeLayout(false);
            this.grpDetay.ResumeLayout(false);
            this.grpDetay.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblSayfaBaslik;
        private GroupBox grpKaynakFiltre;
        private Label lblAra;
        private TextBox txtAra;
        private Label lblDonem;
        private ComboBox cmbDonem;
        private Button btnFiltrele;
        private Button btnTemizle;
        private GroupBox grpListe;
        private ListBox lstKaynaklar;
        private GroupBox grpDetay;
        private Label lblEserAdi;
        private Label lblYazarDonem;
        private Label lblOgretiBaslik;
        private TextBox txtOgreti;
        private Label lblKavramBaslik;
        private ListBox lstKavramlar;
        private Button btnKapat;
    }
}
