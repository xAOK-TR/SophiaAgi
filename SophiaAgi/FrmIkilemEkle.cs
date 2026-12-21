using System;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    public partial class FrmIkilemEkle : Form
    {
        public FrmIkilemEkle()
        {
            InitializeComponent();
        }

        private void FrmIkilemEkle_Load(object sender, EventArgs e)
        {
            cmbKategori.Items.Clear();
            foreach (string kat in VeriDeposu.Kategoriler)
            {
                cmbKategori.Items.Add(kat);
            }
            if (cmbKategori.Items.Count > 0)
            {
                cmbKategori.SelectedIndex = 0;
            }

            clbDonemler.Items.Clear();
            foreach (string donem in VeriDeposu.Donemler)
            {
                clbDonemler.Items.Add(donem);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string seciliKategori = "";
                if (cmbKategori.SelectedItem != null)
                {
                    seciliKategori = cmbKategori.SelectedItem.ToString();
                }

                string seciliDonemler = "";
                foreach (object item in clbDonemler.CheckedItems)
                {
                    if (seciliDonemler != "")
                    {
                        seciliDonemler = seciliDonemler + ", ";
                    }
                    seciliDonemler = seciliDonemler + item.ToString();
                }

                EtikIkilem yeniIkilem = new EtikIkilem(
                    VeriDeposu.YeniIkilemIdAl(),
                    txtBaslik.Text,
                    txtAciklama.Text,
                    seciliKategori,
                    seciliDonemler,
                    VeriDeposu.AktifKullanici.KullaniciAdi,
                    VeriDeposu.AktifKullanici.AdSoyad
                );

                if (VeriDeposu.AktifKullanici is Yonetici)
                {
                    yeniIkilem.Onayla();
                    VeriDeposu.Ikilemler.Add(yeniIkilem);
                    MessageBox.Show("Etik ikilem doğrudan onaylanarak ana akışta yayınlandı.",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    VeriDeposu.Ikilemler.Add(yeniIkilem);
                    MessageBox.Show("Etik ikileminiz kaydedildi ve yönetici onayına gönderildi.\nOnaylandığında ana akışta görünecektir (Profilim ekranından durumunu takip edebilirsiniz).",
                        "Onaya Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            foreach (Control nesne in grpForm.Controls)
            {
                if (nesne is TextBox)
                {
                    ((TextBox)nesne).Clear();
                }
            }

            if (cmbKategori.Items.Count > 0)
            {
                cmbKategori.SelectedIndex = 0;
            }

            for (int i = 0; i < clbDonemler.Items.Count; i++)
            {
                clbDonemler.SetItemChecked(i, false);
            }

            txtBaslik.Focus();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
