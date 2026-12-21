using System;

namespace SophiaAgi.Siniflar
{
    public class StandartKullanici : Kullanici
    {
        public StandartKullanici(string adSoyad, string kullaniciAdi, string sifre)
            : base(adSoyad, kullaniciAdi, sifre)
        {
        }

        public override string YetkiBilgisiGetir()
        {
            return "Standart Üye (İkilem ve Argüman Ekleyebilir)";
        }

        public override string CikisMesajiVer()
        {
            return base.CikisMesajiVer() + " Felsefi tartışmalara katkınız için teşekkürler.";
        }
    }
}
