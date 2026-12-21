using System;

namespace SophiaAgi.Siniflar
{
    public class Arguman : Icerik, IOylanabilir, IDenetlenebilir
    {
        private int ikilemId;
        private string metin;
        private string kaynakAdi;
        private string donem;

        public int IkilemId
        {
            get { return ikilemId; }
            set { ikilemId = value; }
        }

        public string Metin
        {
            get { return metin; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < VeriDeposu.MIN_METIN_UZUNLUK)
                {
                    throw new Exception("Argüman metni en az " + VeriDeposu.MIN_METIN_UZUNLUK + " karakter olmalıdır.");
                }
                metin = value.Trim();
            }
        }

        public string KaynakAdi
        {
            get { return kaynakAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Argüman için mutlaka bir felsefi veya edebi kaynak seçmelisiniz.");
                }
                kaynakAdi = value.Trim();
            }
        }

        public string Donem
        {
            get { return donem; }
            set { donem = value; }
        }

        public Arguman(int id, int ikilemId, string metin, string kaynakAdi, string donem, string yazarKullaniciAdi, string yazarAdSoyad)
            : base(id, yazarKullaniciAdi, yazarAdSoyad)
        {
            this.IkilemId = ikilemId;
            this.Metin = metin;
            this.KaynakAdi = kaynakAdi;
            this.Donem = donem;
        }

        public override string ListeOzetiniGetir()
        {
            string kisaMetin = this.Metin;
            if (kisaMetin.Length > 70)
            {
                kisaMetin = kisaMetin.Substring(0, 70) + "...";
            }
            return this.YazarAdSoyad + " [" + this.KaynakAdi + "]: " + kisaMetin;
        }

        #region IOylanabilir Uyeleri
        public void OyVer()
        {
            this.OySayisi = this.OySayisi + 1;
        }

        string IOylanabilir.BilgiYazdir()
        {
            return "Argüman Oyu: " + this.OySayisi;
        }
        #endregion

        #region IDenetlenebilir Uyeleri
        public void Onayla()
        {
            this.DurumGuncelle("Onaylandı");
        }

        public void Reddet()
        {
            this.DurumGuncelle("Reddedildi");
        }

        string IDenetlenebilir.BilgiYazdir()
        {
            return "Argüman Denetim Durumu: " + this.OnayDurumu;
        }
        #endregion

        public override string ToString()
        {
            return this.ListeOzetiniGetir();
        }
    }
}
