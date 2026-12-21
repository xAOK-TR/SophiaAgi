using System;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtGirisSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kAdi = txtGirisKullanici.Text.Trim();
            string sifre = txtGirisSifre.Text;

            if (string.IsNullOrWhiteSpace(kAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kullanici bulunan = VeriDeposu.KullaniciGirisKontrol(kAdi, sifre);

            if (bulunan == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VeriDeposu.AktifKullanici = bulunan;

            MessageBox.Show("Hoş geldiniz, " + bulunan.AdSoyad + "\nYetki: " + bulunan.YetkiBilgisiGetir(),
                "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtGirisSifre.Clear();

            FrmAnaSayfa anaSayfa = new FrmAnaSayfa();
            this.Hide();
            anaSayfa.ShowDialog();

            if (VeriDeposu.AktifKullanici == null)
            {
                this.Show();
                txtGirisKullanici.Focus();
            }
            else
            {
                Application.Exit();
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            try
            {
                if (VeriDeposu.KullaniciAdiVarMi(txtKayitKullanici.Text))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış. Lütfen farklı bir kullanıcı adı seçiniz.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                StandartKullanici yeniUye = new StandartKullanici(
                    txtKayitAdSoyad.Text,
                    txtKayitKullanici.Text,
                    txtKayitSifre.Text
                );

                VeriDeposu.Kullanicilar.Add(yeniUye);

                MessageBox.Show("Kaydınız başarıyla oluşturuldu!\nŞimdi kullanıcı adınız ve şifrenizle giriş yapabilirsiniz.",
                    "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtGirisKullanici.Text = yeniUye.KullaniciAdi;
                txtGirisSifre.Clear();
                KayitAlanlariniTemizle();
                tabGirisKayit.SelectedTab = tabGiris;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKayitTemizle_Click(object sender, EventArgs e)
        {
            KayitAlanlariniTemizle();
        }

        private void KayitAlanlariniTemizle()
        {
            foreach (Control nesne in tabKayit.Controls)
            {
                if (nesne is TextBox)
                {
                    ((TextBox)nesne).Clear();
                }
            }
            txtKayitAdSoyad.Focus();
        }
    }
}
