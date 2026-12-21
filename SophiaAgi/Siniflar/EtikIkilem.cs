using System;
using System.Collections.Generic;

namespace SophiaAgi.Siniflar
{
    public class EtikIkilem : Icerik, IOylanabilir, IDenetlenebilir
    {
        private string baslik;
        private string aciklama;
        private string kategori;
        private string donemEtiketleri;
        private List<Arguman> argumanlar;

        public string Baslik
        {
            get { return baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < VeriDeposu.MIN_BASLIK_UZUNLUK)
                {
                    throw new Exception("İkilem başlığı en az " + VeriDeposu.MIN_BASLIK_UZUNLUK + " karakter olmalıdır.");
                }
                baslik = value.Trim();
            }
        }

        public string Aciklama
        {
            get { return aciklama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < VeriDeposu.MIN_METIN_UZUNLUK)
                {
                    throw new Exception("İkilem senaryosu en az " + VeriDeposu.MIN_METIN_UZUNLUK + " karakter olmalıdır.");
                }
                aciklama = value.Trim();
            }
        }

        public string Kategori
        {
            get { return kategori; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Lütfen bir kategori seçiniz.");
                }
                kategori = value.Trim();
            }
        }

        public string DonemEtiketleri
        {
            get { return donemEtiketleri; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    donemEtiketleri = "Genel Felsefe";
                }
                else
                {
                    donemEtiketleri = value.Trim();
                }
            }
        }

        public List<Arguman> Argumanlar
        {
            get { return argumanlar; }
        }

        public EtikIkilem(int id, string baslik, string aciklama, string kategori, string donemEtiketleri, string yazarKullaniciAdi, string yazarAdSoyad)
            : base(id, yazarKullaniciAdi, yazarAdSoyad)
        {
            this.Baslik = baslik;
            this.Aciklama = aciklama;
            this.Kategori = kategori;
            this.DonemEtiketleri = donemEtiketleri;
            this.argumanlar = new List<Arguman>();
        }

        public int OnayliArgumanSayisi()
        {
            int sayac = 0;
            foreach (Arguman arg in this.argumanlar)
            {
                if (arg.OnayDurumu == "Onaylandı")
                {
                    sayac++;
                }
            }
            return sayac;
        }

        public override string ListeOzetiniGetir()
        {
            return "[" + this.Kategori + "] " + this.Baslik + " (" + this.OySayisi + " Oy)";
        }

        #region IOylanabilir Uyeleri
        public void OyVer()
        {
            this.OySayisi = this.OySayisi + 1;
        }

        string IOylanabilir.BilgiYazdir()
        {
            return "Toplam Destek Oyu: " + this.OySayisi;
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
            return "Akademik Denetim Durumu: " + this.OnayDurumu;
        }
        #endregion

        public override string ToString()
        {
            return this.ListeOzetiniGetir();
        }
    }
}
