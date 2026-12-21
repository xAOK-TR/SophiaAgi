using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    public partial class FrmProfil : Form
    {
        public FrmProfil()
        {
            InitializeComponent();
        }

        private void FrmProfil_Load(object sender, EventArgs e)
        {
            TablolariHazirla();
            ProfilVerileriniYukle();
        }

        private void TablolariHazirla()
        {
            dgvBenimIkilemlerim.Columns.Clear();
            dgvBenimIkilemlerim.Columns.Add("Id", "No");
            dgvBenimIkilemlerim.Columns.Add("Baslik", "İkilem Başlığı");
            dgvBenimIkilemlerim.Columns.Add("Kategori", "Kategori");
            dgvBenimIkilemlerim.Columns.Add("Durum", "Denetim Durumu");
            dgvBenimIkilemlerim.Columns.Add("Oy", "Oy");
            dgvBenimIkilemlerim.Columns.Add("Tarih", "Tarih");

            dgvBenimIkilemlerim.Columns["Id"].FillWeight = 30;
            dgvBenimIkilemlerim.Columns["Baslik"].FillWeight = 200;
            dgvBenimIkilemlerim.Columns["Kategori"].FillWeight = 95;
            dgvBenimIkilemlerim.Columns["Durum"].FillWeight = 80;
            dgvBenimIkilemlerim.Columns["Oy"].FillWeight = 38;
            dgvBenimIkilemlerim.Columns["Tarih"].FillWeight = 62;

            dgvBenimArgumanlarim.Columns.Clear();
            dgvBenimArgumanlarim.Columns.Add("Id", "No");
            dgvBenimArgumanlarim.Columns.Add("Kaynak", "Referans Kaynak");
            dgvBenimArgumanlarim.Columns.Add("Donem", "Dönem");
            dgvBenimArgumanlarim.Columns.Add("Metin", "Argüman Metni");
            dgvBenimArgumanlarim.Columns.Add("Durum", "Durum");
            dgvBenimArgumanlarim.Columns.Add("Oy", "Oy");

            dgvBenimArgumanlarim.Columns["Id"].FillWeight = 30;
            dgvBenimArgumanlarim.Columns["Kaynak"].FillWeight = 130;
            dgvBenimArgumanlarim.Columns["Donem"].FillWeight = 95;
            dgvBenimArgumanlarim.Columns["Metin"].FillWeight = 190;
            dgvBenimArgumanlarim.Columns["Durum"].FillWeight = 65;
            dgvBenimArgumanlarim.Columns["Oy"].FillWeight = 35;
        }

        private void ProfilVerileriniYukle()
        {
            Kullanici aktif = VeriDeposu.AktifKullanici;
            if (aktif == null)
            {
                return;
            }

            lblAdSoyad.Text = aktif.AdSoyad;
            lblKullaniciAdi.Text = "Kullanıcı Adı: @" + aktif.KullaniciAdi;
            lblYetki.Text = aktif.YetkiBilgisiGetir();

            List<EtikIkilem> benimIkilemler = VeriDeposu.KullanicininIkilemleri(aktif.KullaniciAdi);
            List<Arguman> benimArgumanlar = VeriDeposu.KullanicininArgumanlari(aktif.KullaniciAdi);

            int toplamOy = 0;

            dgvBenimIkilemlerim.Rows.Clear();
            foreach (EtikIkilem ik in benimIkilemler)
            {
                dgvBenimIkilemlerim.Rows.Add(
                    ik.Id,
                    ik.Baslik,
                    ik.Kategori,
                    ik.OnayDurumu,
                    ik.OySayisi,
                    ik.Tarih.ToString("dd.MM.yyyy")
                );
                toplamOy = toplamOy + ik.OySayisi;
            }

            dgvBenimArgumanlarim.Rows.Clear();
            foreach (Arguman arg in benimArgumanlar)
            {
                dgvBenimArgumanlarim.Rows.Add(
                    arg.Id,
                    arg.KaynakAdi,
                    arg.Donem,
                    arg.Metin,
                    arg.OnayDurumu,
                    arg.OySayisi
                );
                toplamOy = toplamOy + arg.OySayisi;
            }

            lblSayiIkilem.Text = benimIkilemler.Count.ToString();
            lblSayiArguman.Text = benimArgumanlar.Count.ToString();
            lblSayiOy.Text = toplamOy.ToString();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
