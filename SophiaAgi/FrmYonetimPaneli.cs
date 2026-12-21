using System;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    public partial class FrmYonetimPaneli : Form
    {
        public FrmYonetimPaneli()
        {
            InitializeComponent();
        }

        private void FrmYonetimPaneli_Load(object sender, EventArgs e)
        {
            if (!(VeriDeposu.AktifKullanici is Yonetici))
            {
                MessageBox.Show("Yetkisiz erişim!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            DonemleriDoldur();
            TabloSutunlariniHazirla();
            IkilemleriListele();
            ArgumanlariListele();
            KaynaklariListele();
        }

        private void DonemleriDoldur()
        {
            cmbKaynakDonem.Items.Clear();
            foreach (string d in VeriDeposu.Donemler)
            {
                cmbKaynakDonem.Items.Add(d);
            }
            if (cmbKaynakDonem.Items.Count > 0)
            {
                cmbKaynakDonem.SelectedIndex = 0;
            }
        }

        private void TabloSutunlariniHazirla()
        {
            dgvDenetimIkilemler.Columns.Clear();
            dgvDenetimIkilemler.Columns.Add("Id", "No");
            dgvDenetimIkilemler.Columns.Add("Baslik", "İkilem Başlığı");
            dgvDenetimIkilemler.Columns.Add("Kategori", "Kategori");
            dgvDenetimIkilemler.Columns.Add("Yazar", "Ekleyen");
            dgvDenetimIkilemler.Columns.Add("Durum", "Durum");
            dgvDenetimIkilemler.Columns.Add("DenetimBilgi", "Denetim Özeti");
            dgvDenetimIkilemler.Columns.Add("Oy", "Oy");

            dgvDenetimIkilemler.Columns["Id"].FillWeight = 28;
            dgvDenetimIkilemler.Columns["Baslik"].FillWeight = 185;
            dgvDenetimIkilemler.Columns["Kategori"].FillWeight = 85;
            dgvDenetimIkilemler.Columns["Yazar"].FillWeight = 85;
            dgvDenetimIkilemler.Columns["Durum"].FillWeight = 65;
            dgvDenetimIkilemler.Columns["DenetimBilgi"].FillWeight = 135;
            dgvDenetimIkilemler.Columns["Oy"].FillWeight = 32;

            dgvDenetimArgumanlar.Columns.Clear();
            dgvDenetimArgumanlar.Columns.Add("ArgId", "No");
            dgvDenetimArgumanlar.Columns.Add("IkilemId", "İkilem No");
            dgvDenetimArgumanlar.Columns.Add("Yazar", "Yazar");
            dgvDenetimArgumanlar.Columns.Add("Kaynak", "Referans Kaynak");
            dgvDenetimArgumanlar.Columns.Add("Metin", "Argüman Metni");
            dgvDenetimArgumanlar.Columns.Add("Durum", "Durum");
            dgvDenetimArgumanlar.Columns.Add("Oy", "Oy");

            dgvDenetimArgumanlar.Columns["ArgId"].FillWeight = 28;
            dgvDenetimArgumanlar.Columns["IkilemId"].FillWeight = 45;
            dgvDenetimArgumanlar.Columns["Yazar"].FillWeight = 85;
            dgvDenetimArgumanlar.Columns["Kaynak"].FillWeight = 135;
            dgvDenetimArgumanlar.Columns["Metin"].FillWeight = 185;
            dgvDenetimArgumanlar.Columns["Durum"].FillWeight = 65;
            dgvDenetimArgumanlar.Columns["Oy"].FillWeight = 32;
        }

        private void IkilemleriListele()
        {
            dgvDenetimIkilemler.Rows.Clear();

            foreach (EtikIkilem ik in VeriDeposu.Ikilemler)
            {
                bool ekle = false;

                if (rbTumu.Checked)
                {
                    ekle = true;
                }
                else if (rbBekleyen.Checked && ik.OnayDurumu == "Bekliyor")
                {
                    ekle = true;
                }
                else if (rbOnayli.Checked && ik.OnayDurumu == "Onaylandı")
                {
                    ekle = true;
                }
                else if (rbReddedilen.Checked && ik.OnayDurumu == "Reddedildi")
                {
                    ekle = true;
                }

                if (ekle)
                {
                    string denetimMetni = ((IDenetlenebilir)ik).BilgiYazdir();
                    dgvDenetimIkilemler.Rows.Add(
                        ik.Id,
                        ik.Baslik,
                        ik.Kategori,
                        ik.YazarAdSoyad,
                        ik.OnayDurumu,
                        denetimMetni,
                        ik.OySayisi
                    );
                }
            }
        }

        private void ArgumanlariListele()
        {
            dgvDenetimArgumanlar.Rows.Clear();

            foreach (EtikIkilem ik in VeriDeposu.Ikilemler)
            {
                foreach (Arguman arg in ik.Argumanlar)
                {
                    dgvDenetimArgumanlar.Rows.Add(
                        arg.Id,
                        ik.Id,
                        arg.YazarAdSoyad,
                        arg.KaynakAdi,
                        arg.Metin,
                        arg.OnayDurumu,
                        arg.OySayisi
                    );
                }
            }
        }

        private void KaynaklariListele()
        {
            lstYonetimKaynaklar.Items.Clear();
            foreach (ReferansKaynak kaynak in VeriDeposu.Kaynaklar)
            {
                lstYonetimKaynaklar.Items.Add(kaynak);
            }
        }

        private EtikIkilem SeciliIkilemiGetir()
        {
            if (dgvDenetimIkilemler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir ikilem seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int id = Convert.ToInt32(dgvDenetimIkilemler.SelectedRows[0].Cells["Id"].Value);
            return VeriDeposu.IkilemBul(id);
        }

        private void rbFiltre_CheckedChanged(object sender, EventArgs e)
        {
            IkilemleriListele();
        }

        private void btnIkilemOnayla_Click(object sender, EventArgs e)
        {
            EtikIkilem secili = SeciliIkilemiGetir();
            if (secili != null)
            {
                IDenetlenebilir denetimNesnesi = secili;
                denetimNesnesi.Onayla();
                MessageBox.Show("İkilem onaylandı.\n" + denetimNesnesi.BilgiYazdir(),
                    "Onaylandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                IkilemleriListele();
            }
        }

        private void btnIkilemReddet_Click(object sender, EventArgs e)
        {
            EtikIkilem secili = SeciliIkilemiGetir();
            if (secili != null)
            {
                IDenetlenebilir denetimNesnesi = secili;
                denetimNesnesi.Reddet();
                MessageBox.Show("İkilem reddedildi.\n" + denetimNesnesi.BilgiYazdir(),
                    "Reddedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                IkilemleriListele();
            }
        }

        private void btnIkilemSil_Click(object sender, EventArgs e)
        {
            EtikIkilem secili = SeciliIkilemiGetir();
            if (secili != null)
            {
                DialogResult karar = MessageBox.Show(
                    "'" + secili.Baslik + "' başlıklı ikilemi ve tüm argümanlarını kalıcı olarak silmek istiyor musunuz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (karar == DialogResult.Yes)
                {
                    VeriDeposu.Ikilemler.Remove(secili);
                    IkilemleriListele();
                    ArgumanlariListele();
                    MessageBox.Show("İkilem sistemden silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnIkilemIncele_Click(object sender, EventArgs e)
        {
            EtikIkilem secili = SeciliIkilemiGetir();
            if (secili != null)
            {
                FrmIkilemDetay detayForm = new FrmIkilemDetay(secili);
                detayForm.ShowDialog();
                IkilemleriListele();
                ArgumanlariListele();
            }
        }

        private bool SeciliArgumaniBul(out EtikIkilem bagliIkilem, out Arguman bulunanArguman)
        {
            bagliIkilem = null;
            bulunanArguman = null;

            if (dgvDenetimArgumanlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir argüman seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int argId = Convert.ToInt32(dgvDenetimArgumanlar.SelectedRows[0].Cells["ArgId"].Value);
            int ikilemId = Convert.ToInt32(dgvDenetimArgumanlar.SelectedRows[0].Cells["IkilemId"].Value);

            EtikIkilem ik = VeriDeposu.IkilemBul(ikilemId);
            if (ik != null)
            {
                foreach (Arguman arg in ik.Argumanlar)
                {
                    if (arg.Id == argId)
                    {
                        bagliIkilem = ik;
                        bulunanArguman = arg;
                        return true;
                    }
                }
            }
            return false;
        }

        private void btnArgumanOnayla_Click(object sender, EventArgs e)
        {
            EtikIkilem ik;
            Arguman arg;
            if (SeciliArgumaniBul(out ik, out arg))
            {
                ((IDenetlenebilir)arg).Onayla();
                ArgumanlariListele();
                MessageBox.Show("Argüman onaylandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnArgumanReddet_Click(object sender, EventArgs e)
        {
            EtikIkilem ik;
            Arguman arg;
            if (SeciliArgumaniBul(out ik, out arg))
            {
                ((IDenetlenebilir)arg).Reddet();
                ArgumanlariListele();
                MessageBox.Show("Argüman reddedildi (tartışma görünümünden gizlendi).", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnArgumanSil_Click(object sender, EventArgs e)
        {
            EtikIkilem ik;
            Arguman arg;
            if (SeciliArgumaniBul(out ik, out arg))
            {
                DialogResult karar = MessageBox.Show("Seçili argümanı kalıcı olarak silmek istiyor musunuz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (karar == DialogResult.Yes)
                {
                    ik.Argumanlar.Remove(arg);
                    ArgumanlariListele();
                    MessageBox.Show("Argüman silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnKaynakEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string seciliDonem = "";
                if (cmbKaynakDonem.SelectedItem != null)
                {
                    seciliDonem = cmbKaynakDonem.SelectedItem.ToString();
                }

                ReferansKaynak yeniKaynak = new ReferansKaynak(
                    VeriDeposu.YeniKaynakIdAl(),
                    txtEserAdi.Text,
                    txtYazar.Text,
                    seciliDonem,
                    txtAhlakiOgreti.Text,
                    txtAnahtarKavramlar.Text
                );

                VeriDeposu.Kaynaklar.Add(yeniKaynak);
                KaynaklariListele();
                KaynakFormunuTemizle();

                MessageBox.Show("Yeni referans kaynak başarıyla kütüphaneye eklendi!",
                    "Kaynak Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKaynakTemizle_Click(object sender, EventArgs e)
        {
            KaynakFormunuTemizle();
        }

        private void KaynakFormunuTemizle()
        {
            foreach (Control nesne in grpYeniKaynak.Controls)
            {
                if (nesne is TextBox)
                {
                    ((TextBox)nesne).Clear();
                }
            }
            if (cmbKaynakDonem.Items.Count > 0)
            {
                cmbKaynakDonem.SelectedIndex = 0;
            }
            txtEserAdi.Focus();
        }

        private void btnKaynakSil_Click(object sender, EventArgs e)
        {
            if (lstYonetimKaynaklar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek için bir referans kaynak seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ReferansKaynak secili = (ReferansKaynak)lstYonetimKaynaklar.SelectedItem;

            DialogResult karar = MessageBox.Show("'" + secili.EserAdi + "' kaynağını kütüphaneden silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (karar == DialogResult.Yes)
            {
                VeriDeposu.Kaynaklar.Remove(secili);
                KaynaklariListele();
                MessageBox.Show("Referans kaynak silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
