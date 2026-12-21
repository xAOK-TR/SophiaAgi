using System;
using System.Drawing;
using System.Windows.Forms;

namespace SophiaAgi
{
    partial class FrmYonetimPaneli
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
            this.lblYonetimBaslik = new Label();
            this.lblYonetimAlt = new Label();
            this.tabYonetim = new TabControl();
            this.tabIkilemDenetim = new TabPage();
            this.btnIkilemIncele = new Button();
            this.btnIkilemSil = new Button();
            this.btnIkilemReddet = new Button();
            this.btnIkilemOnayla = new Button();
            this.dgvDenetimIkilemler = new DataGridView();
            this.grpDurumFiltre = new GroupBox();
            this.rbReddedilen = new RadioButton();
            this.rbOnayli = new RadioButton();
            this.rbBekleyen = new RadioButton();
            this.rbTumu = new RadioButton();
            this.tabArgumanDenetim = new TabPage();
            this.btnArgumanSil = new Button();
            this.btnArgumanReddet = new Button();
            this.btnArgumanOnayla = new Button();
            this.dgvDenetimArgumanlar = new DataGridView();
            this.tabKaynakYonetimi = new TabPage();
            this.grpMevcutKaynaklar = new GroupBox();
            this.btnKaynakSil = new Button();
            this.lstYonetimKaynaklar = new ListBox();
            this.grpYeniKaynak = new GroupBox();
            this.btnKaynakTemizle = new Button();
            this.btnKaynakEkle = new Button();
            this.txtAnahtarKavramlar = new TextBox();
            this.lblAnahtarKavramlar = new Label();
            this.txtAhlakiOgreti = new TextBox();
            this.lblAhlakiOgreti = new Label();
            this.cmbKaynakDonem = new ComboBox();
            this.lblKaynakDonem = new Label();
            this.txtYazar = new TextBox();
            this.lblYazar = new Label();
            this.txtEserAdi = new TextBox();
            this.lblEserAdi = new Label();
            this.btnKapat = new Button();
            this.tabYonetim.SuspendLayout();
            this.tabIkilemDenetim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDenetimIkilemler)).BeginInit();
            this.grpDurumFiltre.SuspendLayout();
            this.tabArgumanDenetim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDenetimArgumanlar)).BeginInit();
            this.tabKaynakYonetimi.SuspendLayout();
            this.grpMevcutKaynaklar.SuspendLayout();
            this.grpYeniKaynak.SuspendLayout();
            this.SuspendLayout();

            this.lblYonetimBaslik.AutoSize = true;
            this.lblYonetimBaslik.Font = new Font("Georgia", 15.5F, FontStyle.Bold);
            this.lblYonetimBaslik.ForeColor = Color.FromArgb(30, 36, 48);
            this.lblYonetimBaslik.Location = new Point(20, 14);
            this.lblYonetimBaslik.Name = "lblYonetimBaslik";
            this.lblYonetimBaslik.Size = new Size(445, 25);
            this.lblYonetimBaslik.TabIndex = 0;
            this.lblYonetimBaslik.Text = "Akademik Yönetim ve Etik Denetim Paneli";

            this.lblYonetimAlt.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblYonetimAlt.ForeColor = Color.FromArgb(95, 102, 114);
            this.lblYonetimAlt.Location = new Point(22, 44);
            this.lblYonetimAlt.Name = "lblYonetimAlt";
            this.lblYonetimAlt.Size = new Size(880, 20);
            this.lblYonetimAlt.TabIndex = 1;
            this.lblYonetimAlt.Text = "Tartışmaların felsefi tutarlılığını ve etik uygunluğunu denetleyin; platforma yeni klasik referans kaynaklar ekleyin.";

            this.tabYonetim.Controls.Add(this.tabIkilemDenetim);
            this.tabYonetim.Controls.Add(this.tabArgumanDenetim);
            this.tabYonetim.Controls.Add(this.tabKaynakYonetimi);
            this.tabYonetim.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.tabYonetim.Location = new Point(20, 74);
            this.tabYonetim.Name = "tabYonetim";
            this.tabYonetim.SelectedIndex = 0;
            this.tabYonetim.Size = new Size(1020, 526);
            this.tabYonetim.TabIndex = 2;

            this.tabIkilemDenetim.BackColor = Color.White;
            this.tabIkilemDenetim.Controls.Add(this.btnIkilemIncele);
            this.tabIkilemDenetim.Controls.Add(this.btnIkilemSil);
            this.tabIkilemDenetim.Controls.Add(this.btnIkilemReddet);
            this.tabIkilemDenetim.Controls.Add(this.btnIkilemOnayla);
            this.tabIkilemDenetim.Controls.Add(this.dgvDenetimIkilemler);
            this.tabIkilemDenetim.Controls.Add(this.grpDurumFiltre);
            this.tabIkilemDenetim.Location = new Point(4, 26);
            this.tabIkilemDenetim.Name = "tabIkilemDenetim";
            this.tabIkilemDenetim.Padding = new Padding(3);
            this.tabIkilemDenetim.Size = new Size(1012, 496);
            this.tabIkilemDenetim.TabIndex = 0;
            this.tabIkilemDenetim.Text = "İkilem Denetimi";

            this.grpDurumFiltre.Controls.Add(this.rbReddedilen);
            this.grpDurumFiltre.Controls.Add(this.rbOnayli);
            this.grpDurumFiltre.Controls.Add(this.rbBekleyen);
            this.grpDurumFiltre.Controls.Add(this.rbTumu);
            this.grpDurumFiltre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpDurumFiltre.Location = new Point(12, 10);
            this.grpDurumFiltre.Name = "grpDurumFiltre";
            this.grpDurumFiltre.Size = new Size(988, 52);
            this.grpDurumFiltre.TabIndex = 0;
            this.grpDurumFiltre.TabStop = false;
            this.grpDurumFiltre.Text = "Onay Durumuna Göre Listele";

            this.rbTumu.AutoSize = true;
            this.rbTumu.Checked = true;
            this.rbTumu.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbTumu.Location = new Point(20, 22);
            this.rbTumu.Name = "rbTumu";
            this.rbTumu.Size = new Size(64, 19);
            this.rbTumu.TabIndex = 0;
            this.rbTumu.TabStop = true;
            this.rbTumu.Text = "Tümü";
            this.rbTumu.UseVisualStyleBackColor = true;
            this.rbTumu.CheckedChanged += new EventHandler(this.rbFiltre_CheckedChanged);

            this.rbBekleyen.AutoSize = true;
            this.rbBekleyen.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbBekleyen.Location = new Point(124, 22);
            this.rbBekleyen.Name = "rbBekleyen";
            this.rbBekleyen.Size = new Size(116, 19);
            this.rbBekleyen.TabIndex = 1;
            this.rbBekleyen.Text = "Onay Bekleyenler";
            this.rbBekleyen.UseVisualStyleBackColor = true;
            this.rbBekleyen.CheckedChanged += new EventHandler(this.rbFiltre_CheckedChanged);

            this.rbOnayli.AutoSize = true;
            this.rbOnayli.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbOnayli.Location = new Point(276, 22);
            this.rbOnayli.Name = "rbOnayli";
            this.rbOnayli.Size = new Size(98, 19);
            this.rbOnayli.TabIndex = 2;
            this.rbOnayli.Text = "Onaylananlar";
            this.rbOnayli.UseVisualStyleBackColor = true;
            this.rbOnayli.CheckedChanged += new EventHandler(this.rbFiltre_CheckedChanged);

            this.rbReddedilen.AutoSize = true;
            this.rbReddedilen.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbReddedilen.Location = new Point(408, 22);
            this.rbReddedilen.Name = "rbReddedilen";
            this.rbReddedilen.Size = new Size(98, 19);
            this.rbReddedilen.TabIndex = 3;
            this.rbReddedilen.Text = "Reddedilenler";
            this.rbReddedilen.UseVisualStyleBackColor = true;
            this.rbReddedilen.CheckedChanged += new EventHandler(this.rbFiltre_CheckedChanged);

            this.dgvDenetimIkilemler.AllowUserToAddRows = false;
            this.dgvDenetimIkilemler.AllowUserToDeleteRows = false;
            this.dgvDenetimIkilemler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDenetimIkilemler.BackgroundColor = Color.FromArgb(247, 245, 240);
            this.dgvDenetimIkilemler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDenetimIkilemler.Location = new Point(12, 72);
            this.dgvDenetimIkilemler.MultiSelect = false;
            this.dgvDenetimIkilemler.Name = "dgvDenetimIkilemler";
            this.dgvDenetimIkilemler.ReadOnly = true;
            this.dgvDenetimIkilemler.RowHeadersVisible = false;
            this.dgvDenetimIkilemler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDenetimIkilemler.Size = new Size(988, 358);
            this.dgvDenetimIkilemler.TabIndex = 1;

            this.btnIkilemOnayla.BackColor = Color.FromArgb(46, 107, 98);
            this.btnIkilemOnayla.FlatStyle = FlatStyle.Flat;
            this.btnIkilemOnayla.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnIkilemOnayla.ForeColor = Color.White;
            this.btnIkilemOnayla.Location = new Point(12, 444);
            this.btnIkilemOnayla.Name = "btnIkilemOnayla";
            this.btnIkilemOnayla.Size = new Size(176, 38);
            this.btnIkilemOnayla.TabIndex = 2;
            this.btnIkilemOnayla.Text = "Seçili İkilemi Onayla";
            this.btnIkilemOnayla.UseVisualStyleBackColor = false;
            this.btnIkilemOnayla.Click += new EventHandler(this.btnIkilemOnayla_Click);

            this.btnIkilemReddet.BackColor = Color.FromArgb(181, 137, 46);
            this.btnIkilemReddet.FlatStyle = FlatStyle.Flat;
            this.btnIkilemReddet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnIkilemReddet.ForeColor = Color.White;
            this.btnIkilemReddet.Location = new Point(200, 444);
            this.btnIkilemReddet.Name = "btnIkilemReddet";
            this.btnIkilemReddet.Size = new Size(176, 38);
            this.btnIkilemReddet.TabIndex = 3;
            this.btnIkilemReddet.Text = "Seçili İkilemi Reddet";
            this.btnIkilemReddet.UseVisualStyleBackColor = false;
            this.btnIkilemReddet.Click += new EventHandler(this.btnIkilemReddet_Click);

            this.btnIkilemSil.BackColor = Color.FromArgb(155, 44, 44);
            this.btnIkilemSil.FlatStyle = FlatStyle.Flat;
            this.btnIkilemSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnIkilemSil.ForeColor = Color.White;
            this.btnIkilemSil.Location = new Point(388, 444);
            this.btnIkilemSil.Name = "btnIkilemSil";
            this.btnIkilemSil.Size = new Size(156, 38);
            this.btnIkilemSil.TabIndex = 4;
            this.btnIkilemSil.Text = "Kalıcı Olarak Sil";
            this.btnIkilemSil.UseVisualStyleBackColor = false;
            this.btnIkilemSil.Click += new EventHandler(this.btnIkilemSil_Click);

            this.btnIkilemIncele.BackColor = Color.FromArgb(61, 78, 122);
            this.btnIkilemIncele.FlatStyle = FlatStyle.Flat;
            this.btnIkilemIncele.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnIkilemIncele.ForeColor = Color.White;
            this.btnIkilemIncele.Location = new Point(802, 444);
            this.btnIkilemIncele.Name = "btnIkilemIncele";
            this.btnIkilemIncele.Size = new Size(198, 38);
            this.btnIkilemIncele.TabIndex = 5;
            this.btnIkilemIncele.Text = "İçeriği Ayrıntılı İncele";
            this.btnIkilemIncele.UseVisualStyleBackColor = false;
            this.btnIkilemIncele.Click += new EventHandler(this.btnIkilemIncele_Click);

            this.tabArgumanDenetim.BackColor = Color.White;
            this.tabArgumanDenetim.Controls.Add(this.btnArgumanSil);
            this.tabArgumanDenetim.Controls.Add(this.btnArgumanReddet);
            this.tabArgumanDenetim.Controls.Add(this.btnArgumanOnayla);
            this.tabArgumanDenetim.Controls.Add(this.dgvDenetimArgumanlar);
            this.tabArgumanDenetim.Location = new Point(4, 26);
            this.tabArgumanDenetim.Name = "tabArgumanDenetim";
            this.tabArgumanDenetim.Padding = new Padding(3);
            this.tabArgumanDenetim.Size = new Size(1012, 496);
            this.tabArgumanDenetim.TabIndex = 1;
            this.tabArgumanDenetim.Text = "Argüman Denetimi";

            this.dgvDenetimArgumanlar.AllowUserToAddRows = false;
            this.dgvDenetimArgumanlar.AllowUserToDeleteRows = false;
            this.dgvDenetimArgumanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDenetimArgumanlar.BackgroundColor = Color.FromArgb(247, 245, 240);
            this.dgvDenetimArgumanlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDenetimArgumanlar.Location = new Point(12, 16);
            this.dgvDenetimArgumanlar.MultiSelect = false;
            this.dgvDenetimArgumanlar.Name = "dgvDenetimArgumanlar";
            this.dgvDenetimArgumanlar.ReadOnly = true;
            this.dgvDenetimArgumanlar.RowHeadersVisible = false;
            this.dgvDenetimArgumanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDenetimArgumanlar.Size = new Size(988, 414);
            this.dgvDenetimArgumanlar.TabIndex = 0;

            this.btnArgumanOnayla.BackColor = Color.FromArgb(46, 107, 98);
            this.btnArgumanOnayla.FlatStyle = FlatStyle.Flat;
            this.btnArgumanOnayla.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnArgumanOnayla.ForeColor = Color.White;
            this.btnArgumanOnayla.Location = new Point(12, 444);
            this.btnArgumanOnayla.Name = "btnArgumanOnayla";
            this.btnArgumanOnayla.Size = new Size(182, 38);
            this.btnArgumanOnayla.TabIndex = 1;
            this.btnArgumanOnayla.Text = "Argümanı Onayla";
            this.btnArgumanOnayla.UseVisualStyleBackColor = false;
            this.btnArgumanOnayla.Click += new EventHandler(this.btnArgumanOnayla_Click);

            this.btnArgumanReddet.BackColor = Color.FromArgb(181, 137, 46);
            this.btnArgumanReddet.FlatStyle = FlatStyle.Flat;
            this.btnArgumanReddet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnArgumanReddet.ForeColor = Color.White;
            this.btnArgumanReddet.Location = new Point(206, 444);
            this.btnArgumanReddet.Name = "btnArgumanReddet";
            this.btnArgumanReddet.Size = new Size(182, 38);
            this.btnArgumanReddet.TabIndex = 2;
            this.btnArgumanReddet.Text = "Argümanı Gizle / Reddet";
            this.btnArgumanReddet.UseVisualStyleBackColor = false;
            this.btnArgumanReddet.Click += new EventHandler(this.btnArgumanReddet_Click);

            this.btnArgumanSil.BackColor = Color.FromArgb(155, 44, 44);
            this.btnArgumanSil.FlatStyle = FlatStyle.Flat;
            this.btnArgumanSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnArgumanSil.ForeColor = Color.White;
            this.btnArgumanSil.Location = new Point(400, 444);
            this.btnArgumanSil.Name = "btnArgumanSil";
            this.btnArgumanSil.Size = new Size(156, 38);
            this.btnArgumanSil.TabIndex = 3;
            this.btnArgumanSil.Text = "Argümanı Sil";
            this.btnArgumanSil.UseVisualStyleBackColor = false;
            this.btnArgumanSil.Click += new EventHandler(this.btnArgumanSil_Click);

            this.tabKaynakYonetimi.BackColor = Color.White;
            this.tabKaynakYonetimi.Controls.Add(this.grpMevcutKaynaklar);
            this.tabKaynakYonetimi.Controls.Add(this.grpYeniKaynak);
            this.tabKaynakYonetimi.Location = new Point(4, 26);
            this.tabKaynakYonetimi.Name = "tabKaynakYonetimi";
            this.tabKaynakYonetimi.Padding = new Padding(3);
            this.tabKaynakYonetimi.Size = new Size(1012, 496);
            this.tabKaynakYonetimi.TabIndex = 2;
            this.tabKaynakYonetimi.Text = "Referans Kaynak Yönetimi";

            this.grpYeniKaynak.Controls.Add(this.btnKaynakTemizle);
            this.grpYeniKaynak.Controls.Add(this.btnKaynakEkle);
            this.grpYeniKaynak.Controls.Add(this.txtAnahtarKavramlar);
            this.grpYeniKaynak.Controls.Add(this.lblAnahtarKavramlar);
            this.grpYeniKaynak.Controls.Add(this.txtAhlakiOgreti);
            this.grpYeniKaynak.Controls.Add(this.lblAhlakiOgreti);
            this.grpYeniKaynak.Controls.Add(this.cmbKaynakDonem);
            this.grpYeniKaynak.Controls.Add(this.lblKaynakDonem);
            this.grpYeniKaynak.Controls.Add(this.txtYazar);
            this.grpYeniKaynak.Controls.Add(this.lblYazar);
            this.grpYeniKaynak.Controls.Add(this.txtEserAdi);
            this.grpYeniKaynak.Controls.Add(this.lblEserAdi);
            this.grpYeniKaynak.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpYeniKaynak.Location = new Point(12, 14);
            this.grpYeniKaynak.Name = "grpYeniKaynak";
            this.grpYeniKaynak.Size = new Size(536, 468);
            this.grpYeniKaynak.TabIndex = 0;
            this.grpYeniKaynak.TabStop = false;
            this.grpYeniKaynak.Text = "Yeni Felsefi / Edebi Referans Kaynak Ekle";

            this.lblEserAdi.AutoSize = true;
            this.lblEserAdi.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEserAdi.Location = new Point(16, 28);
            this.lblEserAdi.Name = "lblEserAdi";
            this.lblEserAdi.Size = new Size(56, 15);
            this.lblEserAdi.TabIndex = 0;
            this.lblEserAdi.Text = "Eser Adı:";

            this.txtEserAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtEserAdi.Location = new Point(16, 48);
            this.txtEserAdi.Name = "txtEserAdi";
            this.txtEserAdi.Size = new Size(502, 24);
            this.txtEserAdi.TabIndex = 1;

            this.lblYazar.AutoSize = true;
            this.lblYazar.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblYazar.Location = new Point(16, 82);
            this.lblYazar.Name = "lblYazar";
            this.lblYazar.Size = new Size(102, 15);
            this.lblYazar.TabIndex = 2;
            this.lblYazar.Text = "Yazar / Düşünür:";

            this.txtYazar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtYazar.Location = new Point(16, 102);
            this.txtYazar.Name = "txtYazar";
            this.txtYazar.Size = new Size(502, 24);
            this.txtYazar.TabIndex = 3;

            this.lblKaynakDonem.AutoSize = true;
            this.lblKaynakDonem.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblKaynakDonem.Location = new Point(16, 136);
            this.lblKaynakDonem.Name = "lblKaynakDonem";
            this.lblKaynakDonem.Size = new Size(116, 15);
            this.lblKaynakDonem.TabIndex = 4;
            this.lblKaynakDonem.Text = "Dönem / Gelenek:";

            this.cmbKaynakDonem.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKaynakDonem.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.cmbKaynakDonem.FormattingEnabled = true;
            this.cmbKaynakDonem.Location = new Point(16, 156);
            this.cmbKaynakDonem.Name = "cmbKaynakDonem";
            this.cmbKaynakDonem.Size = new Size(502, 24);
            this.cmbKaynakDonem.TabIndex = 5;

            this.lblAhlakiOgreti.AutoSize = true;
            this.lblAhlakiOgreti.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblAhlakiOgreti.Location = new Point(16, 190);
            this.lblAhlakiOgreti.Name = "lblAhlakiOgreti";
            this.lblAhlakiOgreti.Size = new Size(156, 15);
            this.lblAhlakiOgreti.TabIndex = 6;
            this.lblAhlakiOgreti.Text = "Ahlaki ve Felsefi Öğretisi:";

            this.txtAhlakiOgreti.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtAhlakiOgreti.Location = new Point(16, 210);
            this.txtAhlakiOgreti.Multiline = true;
            this.txtAhlakiOgreti.Name = "txtAhlakiOgreti";
            this.txtAhlakiOgreti.ScrollBars = ScrollBars.Vertical;
            this.txtAhlakiOgreti.Size = new Size(502, 118);
            this.txtAhlakiOgreti.TabIndex = 7;

            this.lblAnahtarKavramlar.AutoSize = true;
            this.lblAnahtarKavramlar.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblAnahtarKavramlar.Location = new Point(16, 338);
            this.lblAnahtarKavramlar.Name = "lblAnahtarKavramlar";
            this.lblAnahtarKavramlar.Size = new Size(264, 15);
            this.lblAnahtarKavramlar.TabIndex = 8;
            this.lblAnahtarKavramlar.Text = "Anahtar Kavramlar (Virgül ile ayırarak yazınız):";

            this.txtAnahtarKavramlar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtAnahtarKavramlar.Location = new Point(16, 358);
            this.txtAnahtarKavramlar.Name = "txtAnahtarKavramlar";
            this.txtAnahtarKavramlar.Size = new Size(502, 24);
            this.txtAnahtarKavramlar.TabIndex = 9;

            this.btnKaynakEkle.BackColor = Color.FromArgb(46, 107, 98);
            this.btnKaynakEkle.FlatStyle = FlatStyle.Flat;
            this.btnKaynakEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKaynakEkle.ForeColor = Color.White;
            this.btnKaynakEkle.Location = new Point(16, 404);
            this.btnKaynakEkle.Name = "btnKaynakEkle";
            this.btnKaynakEkle.Size = new Size(280, 40);
            this.btnKaynakEkle.TabIndex = 10;
            this.btnKaynakEkle.Text = "Sisteme Yeni Kaynak Ekle";
            this.btnKaynakEkle.UseVisualStyleBackColor = false;
            this.btnKaynakEkle.Click += new EventHandler(this.btnKaynakEkle_Click);

            this.btnKaynakTemizle.BackColor = Color.FromArgb(239, 236, 228);
            this.btnKaynakTemizle.FlatStyle = FlatStyle.Flat;
            this.btnKaynakTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnKaynakTemizle.ForeColor = Color.FromArgb(30, 36, 48);
            this.btnKaynakTemizle.Location = new Point(312, 404);
            this.btnKaynakTemizle.Name = "btnKaynakTemizle";
            this.btnKaynakTemizle.Size = new Size(206, 40);
            this.btnKaynakTemizle.TabIndex = 11;
            this.btnKaynakTemizle.Text = "Formu Temizle";
            this.btnKaynakTemizle.UseVisualStyleBackColor = false;
            this.btnKaynakTemizle.Click += new EventHandler(this.btnKaynakTemizle_Click);

            this.grpMevcutKaynaklar.Controls.Add(this.btnKaynakSil);
            this.grpMevcutKaynaklar.Controls.Add(this.lstYonetimKaynaklar);
            this.grpMevcutKaynaklar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpMevcutKaynaklar.Location = new Point(564, 14);
            this.grpMevcutKaynaklar.Name = "grpMevcutKaynaklar";
            this.grpMevcutKaynaklar.Size = new Size(436, 468);
            this.grpMevcutKaynaklar.TabIndex = 1;
            this.grpMevcutKaynaklar.TabStop = false;
            this.grpMevcutKaynaklar.Text = "Kayıtlı Referans Kaynaklar";

            this.lstYonetimKaynaklar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lstYonetimKaynaklar.FormattingEnabled = true;
            this.lstYonetimKaynaklar.ItemHeight = 20;
            this.lstYonetimKaynaklar.Location = new Point(14, 28);
            this.lstYonetimKaynaklar.Name = "lstYonetimKaynaklar";
            this.lstYonetimKaynaklar.Size = new Size(408, 364);
            this.lstYonetimKaynaklar.TabIndex = 0;

            this.btnKaynakSil.BackColor = Color.FromArgb(155, 44, 44);
            this.btnKaynakSil.FlatStyle = FlatStyle.Flat;
            this.btnKaynakSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKaynakSil.ForeColor = Color.White;
            this.btnKaynakSil.Location = new Point(14, 404);
            this.btnKaynakSil.Name = "btnKaynakSil";
            this.btnKaynakSil.Size = new Size(216, 40);
            this.btnKaynakSil.TabIndex = 1;
            this.btnKaynakSil.Text = "Seçili Kaynağı Sil";
            this.btnKaynakSil.UseVisualStyleBackColor = false;
            this.btnKaynakSil.Click += new EventHandler(this.btnKaynakSil_Click);

            this.btnKapat.BackColor = Color.FromArgb(30, 36, 48);
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.White;
            this.btnKapat.Location = new Point(880, 612);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(160, 36);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(247, 245, 240);
            this.ClientSize = new Size(1060, 660);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.tabYonetim);
            this.Controls.Add(this.lblYonetimAlt);
            this.Controls.Add(this.lblYonetimBaslik);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmYonetimPaneli";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "SophiaAğı - Yönetim ve Denetim Paneli";
            this.Load += new EventHandler(this.FrmYonetimPaneli_Load);
            this.tabYonetim.ResumeLayout(false);
            this.tabIkilemDenetim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDenetimIkilemler)).EndInit();
            this.grpDurumFiltre.ResumeLayout(false);
            this.grpDurumFiltre.PerformLayout();
            this.tabArgumanDenetim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDenetimArgumanlar)).EndInit();
            this.tabKaynakYonetimi.ResumeLayout(false);
            this.grpMevcutKaynaklar.ResumeLayout(false);
            this.grpYeniKaynak.ResumeLayout(false);
            this.grpYeniKaynak.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblYonetimBaslik;
        private Label lblYonetimAlt;
        private TabControl tabYonetim;
        private TabPage tabIkilemDenetim;
        private GroupBox grpDurumFiltre;
        private RadioButton rbTumu;
        private RadioButton rbBekleyen;
        private RadioButton rbOnayli;
        private RadioButton rbReddedilen;
        private DataGridView dgvDenetimIkilemler;
        private Button btnIkilemOnayla;
        private Button btnIkilemReddet;
        private Button btnIkilemSil;
        private Button btnIkilemIncele;
        private TabPage tabArgumanDenetim;
        private DataGridView dgvDenetimArgumanlar;
        private Button btnArgumanOnayla;
        private Button btnArgumanReddet;
        private Button btnArgumanSil;
        private TabPage tabKaynakYonetimi;
        private GroupBox grpYeniKaynak;
        private Label lblEserAdi;
        private TextBox txtEserAdi;
        private Label lblYazar;
        private TextBox txtYazar;
        private Label lblKaynakDonem;
        private ComboBox cmbKaynakDonem;
        private Label lblAhlakiOgreti;
        private TextBox txtAhlakiOgreti;
        private Label lblAnahtarKavramlar;
        private TextBox txtAnahtarKavramlar;
        private Button btnKaynakEkle;
        private Button btnKaynakTemizle;
        private GroupBox grpMevcutKaynaklar;
        private ListBox lstYonetimKaynaklar;
        private Button btnKaynakSil;
        private Button btnKapat;
    }
}
