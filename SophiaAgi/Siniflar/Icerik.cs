using System;

namespace SophiaAgi.Siniflar
{
    public abstract class Icerik
    {
        protected int id;
        protected string yazarKullaniciAdi;
        protected string yazarAdSoyad;
        protected DateTime tarih;
        protected string onayDurumu;
        protected int oySayisi;

        public int Id
        {
            get { return id; }
            set
            {
                if (value <= 0)
                {
                    throw new Exception("İçerik numarası sıfırdan büyük olmalıdır.");
                }
                id = value;
            }
        }

        public string YazarKullaniciAdi
        {
            get { return yazarKullaniciAdi; }
            set { yazarKullaniciAdi = value; }
        }

        public string YazarAdSoyad
        {
            get { return yazarAdSoyad; }
            set { yazarAdSoyad = value; }
        }

        public DateTime Tarih
        {
            get { return tarih; }
            set { tarih = value; }
        }

        public string OnayDurumu
        {
            get { return onayDurumu; }
            set
            {
                if (value != "Bekliyor" && value != "Onaylandı" && value != "Reddedildi")
                {
                    throw new Exception("Geçersiz onay durumu değeri.");
                }
                onayDurumu = value;
            }
        }

        public int OySayisi
        {
            get { return oySayisi; }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Oy sayısı negatif olamaz.");
                }
                oySayisi = value;
            }
        }

        protected Icerik(int id, string yazarKullaniciAdi, string yazarAdSoyad)
        {
            this.Id = id;
            this.YazarKullaniciAdi = yazarKullaniciAdi;
            this.YazarAdSoyad = yazarAdSoyad;
            this.Tarih = DateTime.Now;
            this.OnayDurumu = "Bekliyor";
            this.OySayisi = 0;
        }

        public abstract string ListeOzetiniGetir();

        public virtual void DurumGuncelle(string yeniDurum)
        {
            this.OnayDurumu = yeniDurum;
        }
    }
}
