using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            KullaniciBilgileriniYukle();
            KategorileriDoldur();
            TabloSutunlariniHazirla();
            IkilemleriListele();
        }

        private void KullaniciBilgileriniYukle()
        {
            if (VeriDeposu.AktifKullanici != null)
            {
                lblAktifAd.Text = VeriDeposu.AktifKullanici.AdSoyad;
                lblAktifYetki.Text = VeriDeposu.AktifKullanici.YetkiBilgisiGetir();
                btnMenuYonetim.Visible = (VeriDeposu.AktifKullanici is Yonetici);
            }
        }

        private void KategorileriDoldur()
        {
            cmbKategori.Items.Clear();
            cmbKategori.Items.Add("Tümü");
            foreach (string kat in VeriDeposu.Kategoriler)
            {
                cmbKategori.Items.Add(kat);
            }
            cmbKategori.SelectedIndex = 0;
        }

        private void TabloSutunlariniHazirla()
        {
            dgvIkilemler.Columns.Clear();
            dgvIkilemler.Columns.Add("Id", "No");
            dgvIkilemler.Columns.Add("Baslik", "Etik İkilem Başlığı");
            dgvIkilemler.Columns.Add("Kategori", "Kategori");
            dgvIkilemler.Columns.Add("Donemler", "Felsefi / Edebi Dönemler");
            dgvIkilemler.Columns.Add("Yazar", "Ekleyen");
            dgvIkilemler.Columns.Add("ArgumanSayisi", "Argüman");
            dgvIkilemler.Columns.Add("OySayisi", "Oy");
            dgvIkilemler.Columns.Add("Tarih", "Tarih");

            dgvIkilemler.Columns["Id"].FillWeight = 28;
            dgvIkilemler.Columns["Baslik"].FillWeight = 165;
            dgvIkilemler.Columns["Kategori"].FillWeight = 85;
            dgvIkilemler.Columns["Donemler"].FillWeight = 115;
            dgvIkilemler.Columns["Yazar"].FillWeight = 75;
            dgvIkilemler.Columns["ArgumanSayisi"].FillWeight = 48;
            dgvIkilemler.Columns["OySayisi"].FillWeight = 35;
            dgvIkilemler.Columns["Tarih"].FillWeight = 55;
        }

        private void IkilemleriListele()
        {
            string seciliKategori = "Tümü";
            if (cmbKategori.SelectedItem != null)
            {
                seciliKategori = cmbKategori.SelectedItem.ToString();
            }

            List<EtikIkilem> liste = VeriDeposu.IkilemFiltrele(txtArama.Text, seciliKategori, true);

            dgvIkilemler.Rows.Clear();
            foreach (EtikIkilem ik in liste)
            {
                dgvIkilemler.Rows.Add(
                    ik.Id,
                    ik.Baslik,
                    ik.Kategori,
                    ik.DonemEtiketleri,
                    ik.YazarAdSoyad,
                    ik.OnayliArgumanSayisi(),
                    ik.OySayisi,
                    ik.Tarih.ToString("dd.MM.yyyy")
                );
            }

            OzetBilgiyiGuncelle();
        }

        private void OzetBilgiyiGuncelle()
        {
            int onayliIkilem = 0;
            int bekleyenIkilem = 0;
            int toplamArguman = 0;

            foreach (EtikIkilem ik in VeriDeposu.Ikilemler)
            {
                if (ik.OnayDurumu == "Onaylandı")
                {
                    onayliIkilem++;
                }
                else if (ik.OnayDurumu == "Bekliyor")
                {
                    bekleyenIkilem++;
                }
                toplamArguman = toplamArguman + ik.OnayliArgumanSayisi();
            }

            string ozet = "Onaylı İkilem: " + onayliIkilem
                        + "   |   Toplam Argüman: " + toplamArguman
                        + "   |   Referans Kaynak: " + VeriDeposu.Kaynaklar.Count;

            if (VeriDeposu.AktifKullanici is Yonetici)
            {
                ozet = ozet + "   |   Onay Bekleyen: " + bekleyenIkilem;
            }

            lblOzetBilgi.Text = ozet;
        }

        private EtikIkilem SeciliIkilemiGetir()
        {
            if (dgvIkilemler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir etik ikilem seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int seciliId = Convert.ToInt32(dgvIkilemler.SelectedRows[0].Cells["Id"].Value);
            return VeriDeposu.IkilemBul(seciliId);
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            IkilemleriListele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtArama.Clear();
            cmbKategori.SelectedIndex = 0;
            IkilemleriListele();
        }

        private void btnDetayGor_Click(object sender, EventArgs e)
        {
            SeciliIkilemiAc();
        }

        private void dgvIkilemler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SeciliIkilemiAc();
            }
        }

        private void SeciliIkilemiAc()
        {
            EtikIkilem secili = SeciliIkilemiGetir();
            if (secili != null)
            {
                FrmIkilemDetay detayForm = new FrmIkilemDetay(secili);
                detayForm.ShowDialog();
                IkilemleriListele();
            }
        }

        private void btnHizliOyVer_Click(object sender, EventArgs e)
        {
            EtikIkilem secili = SeciliIkilemiGetir();
            if (secili != null)
            {
                IOylanabilir oylanabilirNesne = secili;
                oylanabilirNesne.OyVer();

                MessageBox.Show("Oyunuz kaydedildi!\n" + oylanabilirNesne.BilgiYazdir(),
                    "Oylama", MessageBoxButtons.OK, MessageBoxIcon.Information);

                IkilemleriListele();
            }
        }

        private void btnYeniIkilem_Click(object sender, EventArgs e)
        {
            YeniIkilemEkraniAc();
        }

        private void btnMenuAkis_Click(object sender, EventArgs e)
        {
            IkilemleriListele();
        }

        private void btnMenuIkilemEkle_Click(object sender, EventArgs e)
        {
            YeniIkilemEkraniAc();
        }

        private void YeniIkilemEkraniAc()
        {
            FrmIkilemEkle ekleForm = new FrmIkilemEkle();
            ekleForm.ShowDialog();
            IkilemleriListele();
        }

        private void btnMenuKutuphane_Click(object sender, EventArgs e)
        {
            FrmKaynakKutuphanesi kutuphaneForm = new FrmKaynakKutuphanesi();
            kutuphaneForm.ShowDialog();
            IkilemleriListele();
        }

        private void btnMenuProfil_Click(object sender, EventArgs e)
        {
            FrmProfil profilForm = new FrmProfil();
            profilForm.ShowDialog();
            IkilemleriListele();
        }

        private void btnMenuYonetim_Click(object sender, EventArgs e)
        {
            if (!(VeriDeposu.AktifKullanici is Yonetici))
            {
                MessageBox.Show("Bu alana yalnızca üst düzey yöneticiler erişebilir.", "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FrmYonetimPaneli yonetimForm = new FrmYonetimPaneli();
            yonetimForm.ShowDialog();
            IkilemleriListele();
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            DialogResult karar = MessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?",
                "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (karar == DialogResult.Yes)
            {
                string mesaj = VeriDeposu.AktifKullanici.CikisMesajiVer();
                MessageBox.Show(mesaj, "Güle Güle", MessageBoxButtons.OK, MessageBoxIcon.Information);

                VeriDeposu.AktifKullanici = null;
                this.Close();
            }
        }
    }
}
