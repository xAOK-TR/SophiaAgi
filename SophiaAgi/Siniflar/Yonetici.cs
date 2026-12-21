using System;

namespace SophiaAgi.Siniflar
{
    public sealed class Yonetici : Kullanici
    {
        private string akademikUnvan;

        public string AkademikUnvan
        {
            get { return akademikUnvan; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Akademik unvan alanı boş bırakılamaz.");
                }
                akademikUnvan = value.Trim();
            }
        }

        public Yonetici(string adSoyad, string kullaniciAdi, string sifre, string akademikUnvan)
            : base(adSoyad, kullaniciAdi, sifre)
        {
            this.AkademikUnvan = akademikUnvan;
        }

        public sealed override string YetkiBilgisiGetir()
        {
            return "Üst Düzey Yönetici / Denetmen (" + this.AkademikUnvan + ")";
        }

        public override string CikisMesajiVer()
        {
            return base.CikisMesajiVer() + " Akademik denetim oturumunuz sonlandırıldı.";
        }
    }
}
