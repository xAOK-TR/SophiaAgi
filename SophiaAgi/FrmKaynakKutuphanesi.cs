using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    public partial class FrmKaynakKutuphanesi : Form
    {
        public FrmKaynakKutuphanesi()
        {
            InitializeComponent();
        }

        private void FrmKaynakKutuphanesi_Load(object sender, EventArgs e)
        {
            cmbDonem.Items.Clear();
            cmbDonem.Items.Add("Tümü");
            foreach (string d in VeriDeposu.Donemler)
            {
                cmbDonem.Items.Add(d);
            }
            cmbDonem.SelectedIndex = 0;

            KaynaklariListele();
        }

        private void KaynaklariListele()
        {
            string seciliDonem = "Tümü";
            if (cmbDonem.SelectedItem != null)
            {
                seciliDonem = cmbDonem.SelectedItem.ToString();
            }

            List<ReferansKaynak> sonuc = VeriDeposu.KaynakFiltrele(txtAra.Text, seciliDonem);

            lstKaynaklar.Items.Clear();
            foreach (ReferansKaynak kaynak in sonuc)
            {
                lstKaynaklar.Items.Add(kaynak);
            }

            if (lstKaynaklar.Items.Count > 0)
            {
                lstKaynaklar.SelectedIndex = 0;
            }
            else
            {
                DetayTemizle();
            }
        }

        private void DetayTemizle()
        {
            lblEserAdi.Text = "Kayıt bulunamadı";
            lblYazarDonem.Text = "-";
            txtOgreti.Clear();
            lstKavramlar.Items.Clear();
        }

        private void lstKaynaklar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstKaynaklar.SelectedItem == null)
            {
                return;
            }

            ReferansKaynak secili = (ReferansKaynak)lstKaynaklar.SelectedItem;
            lblEserAdi.Text = secili.EserAdi;
            lblYazarDonem.Text = secili.Yazar + "   |   " + secili.Donem;
            txtOgreti.Text = secili.AhlakiOgreti;

            lstKavramlar.Items.Clear();
            string[] kavramlar = secili.KavramlariAyir();
            foreach (string kavram in kavramlar)
            {
                if (!string.IsNullOrWhiteSpace(kavram))
                {
                    lstKavramlar.Items.Add("• " + kavram.Trim());
                }
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            KaynaklariListele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            cmbDonem.SelectedIndex = 0;
            KaynaklariListele();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
