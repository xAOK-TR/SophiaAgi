using System;

namespace SophiaAgi.Siniflar
{
    public abstract class Kullanici
    {
        protected string adSoyad;
        protected string kullaniciAdi;
        protected string sifre;

        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                {
                    throw new Exception("Ad Soyad alanı boş bırakılamaz ve en az 3 karakter olmalıdır.");
                }
                adSoyad = value.Trim();
            }
        }

        public string KullaniciAdi
        {
            get { return kullaniciAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                {
                    throw new Exception("Kullanıcı adı en az 3 karakter olmalıdır.");
                }
                if (value.Trim().Contains(" "))
                {
                    throw new Exception("Kullanıcı adı boşluk içeremez.");
                }
                kullaniciAdi = value.Trim();
            }
        }

        public string Sifre
        {
            get { return sifre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < VeriDeposu.MIN_SIFRE_UZUNLUK)
                {
                    throw new Exception("Şifre en az " + VeriDeposu.MIN_SIFRE_UZUNLUK + " karakter olmalıdır.");
                }
                sifre = value;
            }
        }

        protected Kullanici(string adSoyad, string kullaniciAdi, string sifre)
        {
            this.AdSoyad = adSoyad;
            this.KullaniciAdi = kullaniciAdi;
            this.Sifre = sifre;
        }

        public abstract string YetkiBilgisiGetir();

        public virtual string CikisMesajiVer()
        {
            return "Sayın " + this.AdSoyad + ", SophiaAğı oturumunuz kapatıldı.";
        }

        public override string ToString()
        {
            return this.AdSoyad + " (" + this.KullaniciAdi + ")";
        }
    }
}
