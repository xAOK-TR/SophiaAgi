using System;
using System.Collections.Generic;
using System.Linq;

namespace SophiaAgi.Siniflar
{
    public static class VeriDeposu
    {
        public const int MIN_SIFRE_UZUNLUK = 4;
        public const int MIN_BASLIK_UZUNLUK = 5;
        public const int MIN_METIN_UZUNLUK = 15;

        public static List<Kullanici> Kullanicilar = new List<Kullanici>();
        public static List<EtikIkilem> Ikilemler = new List<EtikIkilem>();
        public static List<ReferansKaynak> Kaynaklar = new List<ReferansKaynak>();

        public static Kullanici AktifKullanici = null;

        private static int sonIkilemId = 0;
        private static int sonArgumanId = 0;
        private static int sonKaynakId = 0;
        private static bool verilerYuklendi = false;

        public static string[] Kategoriler = new string[]
        {
            "İş Hayatı",
            "Teknoloji ve Yapay Zeka",
            "Toplumsal Adalet",
            "Eğitim ve Akademi",
            "Aile ve Birey"
        };

        public static string[] Donemler = new string[]
        {
            "Dante ve Ortaçağ Ahlakı",
            "16. yy Divan ve Tasavvuf",
            "Klasik Mitoloji",
            "Antik Yunan Felsefesi",
            "Modern Etik"
        };

        public static int YeniIkilemIdAl()
        {
            sonIkilemId++;
            return sonIkilemId;
        }

        public static int YeniArgumanIdAl()
        {
            sonArgumanId++;
            return sonArgumanId;
        }

        public static int YeniKaynakIdAl()
        {
            sonKaynakId++;
            return sonKaynakId;
        }

        public static void BaslangicVerileriniYukle()
        {
            if (verilerYuklendi)
            {
                return;
            }
            verilerYuklendi = true;

            Kullanicilar.Add(new StandartKullanici("Zeynep Kaya", "zeynep", "1234"));
            Kullanicilar.Add(new StandartKullanici("Ahmet Demir", "ahmet", "1234"));
            Kullanicilar.Add(new Yonetici("Prof. Dr. Selim Aydın", "selim", "1234", "Felsefe ve Etik Kurulu Başkanı"));

            Kaynaklar.Add(new ReferansKaynak(
                YeniKaynakIdAl(),
                "İlahi Komedya - Cehennem (Kokitos ve Cudecca)",
                "Dante Alighieri",
                "Dante ve Ortaçağ Ahlakı",
                "Dante, Cehennem'in dokuzuncu ve en derin katmanı olan donmuş Kokitos gölünü ihanet edenlere ayırır. En dipte yer alan Cudecca bölgesi ise kendisine güvenen iyilikseverlere ve toplumsal emanete ihanet edenlerin ahlaki sorumluluğunu simgeler.",
                "İhanet, Emanet, Cudecca, Kokitos, Güven, Vicdan"
            ));

            Kaynaklar.Add(new ReferansKaynak(
                YeniKaynakIdAl(),
                "Divan ve Leylâ vü Mecnûn (Tasavvufi Öğretiler)",
                "Fuzûlî",
                "16. yy Divan ve Tasavvuf",
                "16. yüzyıl Divan edebiyatının zirve ismi Fuzûlî, nefsani çıkar ve kibir yerine ilahi adalet, kanaat, sadakat ve hakikate bağlılığı merkeze alır. Kısa vadeli dünyevi menfaat uğruna doğruluktan sapmayı ahlaki çöküş olarak görür.",
                "Tasavvuf, Kanaat, Hakikat, Nefis Terbiyesi, Adalet, Sadakat"
            ));

            Kaynaklar.Add(new ReferansKaynak(
                YeniKaynakIdAl(),
                "Antigone",
                "Sofokles",
                "Klasik Mitoloji",
                "Kral Kreon'un yazılı devlet yasaları ile Antigone'nin savunduğu evrensel ahlak yasaları arasındaki çatışmayı işler. Güç sahibi otoritenin haksız emirleri karşısında bireysel vicdanın ve adaletin üstünlüğünü sorgular.",
                "Vicdan, Doğal Hukuk, Otorite, Adalet, Sivil Sorumluluk"
            ));

            Kaynaklar.Add(new ReferansKaynak(
                YeniKaynakIdAl(),
                "Nikomakhos'a Etik",
                "Aristoteles",
                "Antik Yunan Felsefesi",
                "Erdemin iki aşırılık arasındaki 'altın orta' (ölçülülük) olduğunu ve adaletin toplumun temel taşı sayıldığını savunur. İyi bir insan olmak teorik bilgiyle değil, sürekli erdemli eylemler yapmakla kazanılır.",
                "Altın Orta, Erdem Etiği, Ölçülülük, Toplumsal Adalet, Bilgelik"
            ));

            Kaynaklar.Add(new ReferansKaynak(
                YeniKaynakIdAl(),
                "Şikâyetnâme ve 16. yy Ahlak Eleştirisi",
                "Fuzûlî",
                "16. yy Divan ve Tasavvuf",
                "Fuzûlî, bürokrasideki rüşvet ve hak gaspını 'Selam verdim rüşvet değildir deyü almadılar' sözüyle hicveder. Kurumlarda liyakat, dürüstlük ve emanetin ehline verilmesinin toplumsal barış için şart olduğunu vurgular.",
                "Liyakat, Kurumsal Etik, Rüşvet Eleştirisi, Hakkaniyet, Emanet"
            ));

            EtikIkilem ikilem1 = new EtikIkilem(
                YeniIkilemIdAl(),
                "İş Yerinde Haksız Terfi ve Sessiz Kalma İkilemi",
                "Çalıştığınız şirkette emek veren ve liyakat sahibi bir arkadaşınız yerine, yöneticiye yakın başka bir kişi terfi ettiriliyor. Bu haksızlığa itiraz ederseniz kendi kariyeriniz risk altına girecek; sessiz kalırsanız adaletsizliğe ortak olacaksınız. Nasıl davranılmalıdır?",
                "İş Hayatı",
                "Dante ve Ortaçağ Ahlakı, 16. yy Divan ve Tasavvuf",
                "zeynep",
                "Zeynep Kaya"
            );
            ikilem1.Onayla();
            ikilem1.OySayisi = 14;
            ikilem1.Tarih = DateTime.Now.AddDays(-3);

            Arguman arg1 = new Arguman(
                YeniArgumanIdAl(),
                ikilem1.Id,
                "Dante'nin Cehennem'inde güvene ve emanete ihanet en ağır ahlaki sorumluluk olarak Kokitos katmanında tasvir edilir. Kurumsal emaneti liyakatsiz biçimde dağıtmak ve buna çıkar uğruna göz yummak, çalışma barışının temelini zedeler.",
                "İlahi Komedya - Cehennem (Kokitos ve Cudecca)",
                "Dante ve Ortaçağ Ahlakı",
                "ahmet",
                "Ahmet Demir"
            );
            arg1.Onayla();
            arg1.OySayisi = 9;
            ikilem1.Argumanlar.Add(arg1);

            Arguman arg2 = new Arguman(
                YeniArgumanIdAl(),
                ikilem1.Id,
                "Fuzûlî'nin 16. yüzyılda Şikâyetnâme'de eleştirdiği liyakatsizlik düzeni bugün iş hayatında farklı biçimlerde sürüyor. Tasavvufi ahlak açısından geçici makam korkusuyla hakikatten vazgeçmemek, ölçülü ama net bir dille hakkı savunmak gerekir.",
                "Şikâyetnâme ve 16. yy Ahlak Eleştirisi",
                "16. yy Divan ve Tasavvuf",
                "selim",
                "Prof. Dr. Selim Aydın"
            );
            arg2.Onayla();
            arg2.OySayisi = 12;
            ikilem1.Argumanlar.Add(arg2);

            Ikilemler.Add(ikilem1);

            EtikIkilem ikilem2 = new EtikIkilem(
                YeniIkilemIdAl(),
                "Yapay Zeka Kararlarının Şeffaflığı ve İnsan Sorumluluğu",
                "Bir belediye, sosyal yardım başvurularını hızlandırmak için yapay zeka algoritması kullanmaya başlıyor. Ancak sistem bazı dar gelirli aileleri açıklanamayan nedenlerle reddediyor. Verimlilik mi yoksa şeffaf adalet mi öncelikli olmalıdır?",
                "Teknoloji ve Yapay Zeka",
                "Antik Yunan Felsefesi, Klasik Mitoloji",
                "ahmet",
                "Ahmet Demir"
            );
            ikilem2.Onayla();
            ikilem2.OySayisi = 11;
            ikilem2.Tarih = DateTime.Now.AddDays(-2);

            Arguman arg3 = new Arguman(
                YeniArgumanIdAl(),
                ikilem2.Id,
                "Aristoteles'in Nikomakhos'a Etik eserinde belirttiği gibi adalet yalnızca mekanik kurallarla değil, somut durumu kavrayan hakkaniyetle sağlanır. Yapay zeka yardımcı araç olabilir fakat nihai etik sorumluluk insanda kalmalıdır.",
                "Nikomakhos'a Etik",
                "Antik Yunan Felsefesi",
                "zeynep",
                "Zeynep Kaya"
            );
            arg3.Onayla();
            arg3.OySayisi = 7;
            ikilem2.Argumanlar.Add(arg3);

            Ikilemler.Add(ikilem2);

            EtikIkilem ikilem3 = new EtikIkilem(
                YeniIkilemIdAl(),
                "Üniversite Grup Ödevinde Emek Vermeyen Arkadaşı Bildirmek",
                "Dört kişilik dönem projesi grubunda bir arkadaşınız kişisel sorunlarını öne sürerek hiçbir katkı sunmuyor. Adını rapordan çıkarırsanız dersten kalacak; tutarsanız diğer grup üyelerinin emeğine haksızlık edilmiş olacak.",
                "Eğitim ve Akademi",
                "16. yy Divan ve Tasavvuf, Antik Yunan Felsefesi",
                "zeynep",
                "Zeynep Kaya"
            );
            ikilem3.Onayla();
            ikilem3.OySayisi = 8;
            ikilem3.Tarih = DateTime.Now.AddDays(-1);

            Arguman arg4 = new Arguman(
                YeniArgumanIdAl(),
                ikilem3.Id,
                "Sofokles'in Antigone oyunundaki vicdan-kural dengesi burada da düşünülebilir. Önce arkadaşımıza telafi edebileceği gerçekçi bir görev vermek, yine sorumluluk almazsa gerçeği hocayla dürüstçe paylaşmak hem merhameti hem adaleti korur.",
                "Antigone",
                "Klasik Mitoloji",
                "ahmet",
                "Ahmet Demir"
            );
            arg4.Onayla();
            arg4.OySayisi = 5;
            ikilem3.Argumanlar.Add(arg4);

            Ikilemler.Add(ikilem3);

            EtikIkilem ikilem4 = new EtikIkilem(
                YeniIkilemIdAl(),
                "Mahalledeki Ortak Yeşil Alanın Otoparka Dönüştürülmesi",
                "Mahallede araç park sorunu büyüdüğü için çocukların oynadığı tek parkın yarısının otoparka dönüştürülmesi öneriliyor. Çoğunluğun günlük kolaylığı mı yoksa gelecek neslin yaşam alanı mı korunmalıdır?",
                "Toplumsal Adalet",
                "Klasik Mitoloji, Modern Etik",
                "ahmet",
                "Ahmet Demir"
            );
            ikilem4.OySayisi = 2;
            Ikilemler.Add(ikilem4);
        }

        public static Kullanici KullaniciGirisKontrol(string kullaniciAdi, string sifre)
        {
            foreach (Kullanici k in Kullanicilar)
            {
                if (string.Compare(k.KullaniciAdi, kullaniciAdi.Trim(), true) == 0 && k.Sifre == sifre)
                {
                    return k;
                }
            }
            return null;
        }

        public static bool KullaniciAdiVarMi(string kullaniciAdi)
        {
            IEnumerable<Kullanici> sonuc = from k in Kullanicilar
                                           where k.KullaniciAdi.ToUpper() == kullaniciAdi.Trim().ToUpper()
                                           select k;

            foreach (Kullanici k in sonuc)
            {
                return true;
            }
            return false;
        }

        public static List<EtikIkilem> IkilemFiltrele(string aramaMetni, string kategori, bool sadeceOnayli)
        {
            string aranan = "";
            if (aramaMetni != null)
            {
                aranan = aramaMetni.Trim().ToUpper();
            }

            IEnumerable<EtikIkilem> sorgu = from ik in Ikilemler
                                            where (!sadeceOnayli || ik.OnayDurumu == "Onaylandı")
                                               && (kategori == "Tümü" || string.IsNullOrEmpty(kategori) || ik.Kategori == kategori)
                                               && (aranan == ""
                                                   || ik.Baslik.ToUpper().Contains(aranan)
                                                   || ik.Aciklama.ToUpper().Contains(aranan)
                                                   || ik.DonemEtiketleri.ToUpper().Contains(aranan))
                                            select ik;

            List<EtikIkilem> sonucListesi = new List<EtikIkilem>();
            foreach (EtikIkilem item in sorgu)
            {
                sonucListesi.Add(item);
            }
            return sonucListesi;
        }

        public static List<ReferansKaynak> KaynakFiltrele(string aramaMetni, string donem)
        {
            string aranan = "";
            if (aramaMetni != null)
            {
                aranan = aramaMetni.Trim().ToUpper();
            }

            IEnumerable<ReferansKaynak> sorgu = from k in Kaynaklar
                                                where (donem == "Tümü" || string.IsNullOrEmpty(donem) || k.Donem == donem)
                                                   && (aranan == ""
                                                       || k.EserAdi.ToUpper().Contains(aranan)
                                                       || k.Yazar.ToUpper().Contains(aranan)
                                                       || k.AnahtarKavramlar.ToUpper().Contains(aranan))
                                                select k;

            List<ReferansKaynak> sonucListesi = new List<ReferansKaynak>();
            foreach (ReferansKaynak item in sorgu)
            {
                sonucListesi.Add(item);
            }
            return sonucListesi;
        }

        public static EtikIkilem IkilemBul(int id)
        {
            IEnumerable<EtikIkilem> sorgu = from ik in Ikilemler
                                            where ik.Id == id
                                            select ik;

            foreach (EtikIkilem item in sorgu)
            {
                return item;
            }
            return null;
        }

        public static List<EtikIkilem> KullanicininIkilemleri(string kullaniciAdi)
        {
            IEnumerable<EtikIkilem> sorgu = from ik in Ikilemler
                                            where ik.YazarKullaniciAdi == kullaniciAdi
                                            select ik;

            List<EtikIkilem> liste = new List<EtikIkilem>();
            foreach (EtikIkilem item in sorgu)
            {
                liste.Add(item);
            }
            return liste;
        }

        public static List<Arguman> KullanicininArgumanlari(string kullaniciAdi)
        {
            List<Arguman> liste = new List<Arguman>();
            foreach (EtikIkilem ik in Ikilemler)
            {
                foreach (Arguman arg in ik.Argumanlar)
                {
                    if (arg.YazarKullaniciAdi == kullaniciAdi)
                    {
                        liste.Add(arg);
                    }
                }
            }
            return liste;
        }
    }
}
