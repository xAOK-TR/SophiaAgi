using System;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    public partial class FrmIkilemDetay : Form
    {
        private EtikIkilem seciliIkilem;

        public FrmIkilemDetay(EtikIkilem ikilem)
        {
            InitializeComponent();
            this.seciliIkilem = ikilem;
        }

        private void FrmIkilemDetay_Load(object sender, EventArgs e)
        {
            TabloSutunlariniHazirla();
            KaynaklariDoldur();
            IkilemBilgileriniGoster();
            ArgumanlariListele();
        }

        private void TabloSutunlariniHazirla()
        {
            dgvArgumanlar.Columns.Clear();
            dgvArgumanlar.Columns.Add("Id", "No");
            dgvArgumanlar.Columns.Add("Yazar", "Yazar");
            dgvArgumanlar.Columns.Add("Kaynak", "Atıf Yapılan Kaynak");
            dgvArgumanlar.Columns.Add("Metin", "Argüman Metni");
            dgvArgumanlar.Columns.Add("Oy", "Oy");

            dgvArgumanlar.Columns["Id"].FillWeight = 28;
            dgvArgumanlar.Columns["Yazar"].FillWeight = 85;
            dgvArgumanlar.Columns["Kaynak"].FillWeight = 140;
            dgvArgumanlar.Columns["Metin"].FillWeight = 210;
            dgvArgumanlar.Columns["Oy"].FillWeight = 32;
        }

        private void KaynaklariDoldur()
        {
            cmbKaynaklar.Items.Clear();
            foreach (ReferansKaynak kaynak in VeriDeposu.Kaynaklar)
            {
                cmbKaynaklar.Items.Add(kaynak);
            }
            if (cmbKaynaklar.Items.Count > 0)
            {
                cmbKaynaklar.SelectedIndex = 0;
            }
        }

        private void IkilemBilgileriniGoster()
        {
            lblBaslik.Text = seciliIkilem.Baslik;
            lblMeta.Text = "Kategori: " + seciliIkilem.Kategori
                         + "   |   Ekleyen: " + seciliIkilem.YazarAdSoyad
                         + "   |   Tarih: " + seciliIkilem.Tarih.ToString("dd.MM.yyyy")
                         + "   |   Dönem: " + seciliIkilem.DonemEtiketleri;
            txtSenaryo.Text = seciliIkilem.Aciklama;

            lblOyBilgi.Text = ((IOylanabilir)seciliIkilem).BilgiYazdir();
            lblDenetimBilgi.Text = ((IDenetlenebilir)seciliIkilem).BilgiYazdir();
        }

        private void ArgumanlariListele()
        {
            dgvArgumanlar.Rows.Clear();
            int sayac = 0;

            foreach (Arguman arg in seciliIkilem.Argumanlar)
            {
                if (arg.OnayDurumu == "Onaylandı")
                {
                    dgvArgumanlar.Rows.Add(
                        arg.Id,
                        arg.YazarAdSoyad,
                        arg.KaynakAdi,
                        arg.Metin,
                        arg.OySayisi
                    );
                    sayac++;
                }
            }

            lblArgumanSayisi.Text = "Bu ikilemde toplam " + sayac + " onaylı felsefi argüman bulunmaktadır.\n\nOkumak veya oy vermek için listeden satır seçiniz.";
        }

        private Arguman SeciliArgumaniGetir()
        {
            if (dgvArgumanlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir argüman seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int seciliId = Convert.ToInt32(dgvArgumanlar.SelectedRows[0].Cells["Id"].Value);

            foreach (Arguman arg in seciliIkilem.Argumanlar)
            {
                if (arg.Id == seciliId)
                {
                    return arg;
                }
            }
            return null;
        }

        private void btnIkilemOyVer_Click(object sender, EventArgs e)
        {
            ((IOylanabilir)seciliIkilem).OyVer();
            IkilemBilgileriniGoster();
            MessageBox.Show("İkileme destek oyunuz eklendi!", "Oylama", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnArgumanOku_Click(object sender, EventArgs e)
        {
            Arguman secili = SeciliArgumaniGetir();
            if (secili != null)
            {
                string detay = "Yazar: " + secili.YazarAdSoyad + "\n"
                             + "Referans Kaynak: " + secili.KaynakAdi + " (" + secili.Donem + ")\n"
                             + ((IOylanabilir)secili).BilgiYazdir() + "\n"
                             + ((IDenetlenebilir)secili).BilgiYazdir() + "\n\n"
                             + "Argüman:\n" + secili.Metin;

                MessageBox.Show(detay, "Argüman Tam Metni", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnArgumanOyVer_Click(object sender, EventArgs e)
        {
            Arguman secili = SeciliArgumaniGetir();
            if (secili != null)
            {
                ((IOylanabilir)secili).OyVer();
                ArgumanlariListele();
                MessageBox.Show("Argümana oyunuz eklendi!\n" + ((IOylanabilir)secili).BilgiYazdir(),
                    "Oylama", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnArgumanEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbKaynaklar.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen felsefi veya edebi bir referans kaynak seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ReferansKaynak seciliKaynak = (ReferansKaynak)cmbKaynaklar.SelectedItem;

                Arguman yeniArguman = new Arguman(
                    VeriDeposu.YeniArgumanIdAl(),
                    seciliIkilem.Id,
                    txtArgumanMetni.Text,
                    seciliKaynak.EserAdi,
                    seciliKaynak.Donem,
                    VeriDeposu.AktifKullanici.KullaniciAdi,
                    VeriDeposu.AktifKullanici.AdSoyad
                );

                yeniArguman.Onayla();
                seciliIkilem.Argumanlar.Add(yeniArguman);

                MessageBox.Show("Felsefi argümanınız tartışmaya eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtArgumanMetni.Clear();
                ArgumanlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnArgumanTemizle_Click(object sender, EventArgs e)
        {
            txtArgumanMetni.Clear();
            txtArgumanMetni.Focus();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
