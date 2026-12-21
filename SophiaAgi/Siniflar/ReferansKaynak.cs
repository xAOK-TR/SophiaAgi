using System;

namespace SophiaAgi.Siniflar
{
    public class ReferansKaynak
    {
        private int id;
        private string eserAdi;
        private string yazar;
        private string donem;
        private string ahlakiOgreti;
        private string anahtarKavramlar;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string EserAdi
        {
            get { return eserAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                {
                    throw new Exception("Eser adı en az 3 karakter olmalıdır.");
                }
                eserAdi = value.Trim();
            }
        }

        public string Yazar
        {
            get { return yazar; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                {
                    throw new Exception("Yazar / Düşünür adı en az 3 karakter olmalıdır.");
                }
                yazar = value.Trim();
            }
        }

        public string Donem
        {
            get { return donem; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Lütfen bir dönem veya gelenek seçiniz.");
                }
                donem = value.Trim();
            }
        }

        public string AhlakiOgreti
        {
            get { return ahlakiOgreti; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < VeriDeposu.MIN_METIN_UZUNLUK)
                {
                    throw new Exception("Ahlaki öğreti açıklaması en az " + VeriDeposu.MIN_METIN_UZUNLUK + " karakter olmalıdır.");
                }
                ahlakiOgreti = value.Trim();
            }
        }

        public string AnahtarKavramlar
        {
            get { return anahtarKavramlar; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    anahtarKavramlar = "Etik, Adalet";
                }
                else
                {
                    anahtarKavramlar = value.Trim();
                }
            }
        }

        public ReferansKaynak(int id, string eserAdi, string yazar, string donem, string ahlakiOgreti, string anahtarKavramlar)
        {
            this.Id = id;
            this.EserAdi = eserAdi;
            this.Yazar = yazar;
            this.Donem = donem;
            this.AhlakiOgreti = ahlakiOgreti;
            this.AnahtarKavramlar = anahtarKavramlar;
        }

        public string[] KavramlariAyir()
        {
            return this.AnahtarKavramlar.Split(',');
        }

        public override string ToString()
        {
            return this.EserAdi + " - " + this.Yazar + " (" + this.Donem + ")";
        }
    }
}
