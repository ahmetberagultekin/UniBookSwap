using System;
using System.Collections.Generic;
using System.Linq;

namespace KitapDongu.Siniflar
{
    public static class Sistem
    {
        public static List<Kullanici> Kullanicilar { get; } = new List<Kullanici>();
        public static List<Kitap> Kitaplar { get; } = new List<Kitap>();
        public static List<TakasTalebi> Talepler { get; } = new List<TakasTalebi>();

        public static Kullanici? AktifKullanici { get; set; }

        private static int kullaniciSayac = 1;
        private static int kitapSayac = 1;
        private static int talepSayac = 1;

        static Sistem()
        {
            Kullanicilar.Add(new Yonetici { Id = kullaniciSayac++, AdSoyad = "Sistem Yöneticisi", KullaniciAdi = "admin", Sifre = "1234" });
            Kullanicilar.Add(new Ogrenci { Id = kullaniciSayac++, AdSoyad = "Ayşe Yılmaz", KullaniciAdi = "ayse", Sifre = "1234", OgrenciNo = "2021001", Bolum = "Bilgisayar Mühendisliği" });
            Kullanicilar.Add(new Ogrenci { Id = kullaniciSayac++, AdSoyad = "Mehmet Demir", KullaniciAdi = "mehmet", Sifre = "1234", OgrenciNo = "2021002", Bolum = "İşletme" });
            Kullanicilar.Add(new Ogrenci { Id = kullaniciSayac++, AdSoyad = "Zeynep Kaya", KullaniciAdi = "zeynep", Sifre = "1234", OgrenciNo = "2021003", Bolum = "Hukuk" });

            KitapKaydet(new TakasKitabi { Ad = "Algoritmalara Giriş", Yazar = "Thomas H. Cormen", Kategori = "Bilgisayar", Durum = "İyi", SahipId = 2 });
            KitapKaydet(new PaylasimKitabi { Ad = "Temel İktisat", Yazar = "N. Gregory Mankiw", Kategori = "İktisat", Durum = "Yeni", SahipId = 3 });
            KitapKaydet(new TakasKitabi { Ad = "Medeni Hukuk", Yazar = "Kemal Oğuzman", Kategori = "Hukuk", Durum = "Orta", SahipId = 4 });
            KitapKaydet(new PaylasimKitabi { Ad = "Sefiller", Yazar = "Victor Hugo", Kategori = "Roman", Durum = "İyi", SahipId = 2 });
        }

        // ---------- Kullanıcı işlemleri ----------
        public static Kullanici? GirisYap(string kullaniciAdi, string sifre)
        {
            return Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == kullaniciAdi && k.Sifre == sifre);
        }

        public static Kullanici? KullaniciBul(int id)
        {
            return Kullanicilar.FirstOrDefault(k => k.Id == id);
        }

        public static string KullaniciAdiGetir(int id)
        {
            Kullanici? k = KullaniciBul(id);
            return k == null ? "-" : k.AdSoyad;
        }

        // Boş string = başarılı, dolu string = hata mesajı
        public static string KullaniciSil(int id, Kullanici islemYapan)
        {
            if (!islemYapan.YetkiVarMi(Islemler.KullaniciSil)) return "Kullanıcı silme yetkin yok.";

            Kullanici? k = KullaniciBul(id);
            if (k == null) return "Kullanıcı bulunamadı.";
            if (k is Yonetici) return "Yönetici hesabı silinemez.";

            List<int> kitapIdleri = Kitaplar.Where(x => x.SahipId == id).Select(x => x.Id).ToList();
            foreach (int kid in kitapIdleri) KitapKaldir(kid);

            Talepler.RemoveAll(t => t.TalepEdenId == id);
            Kullanicilar.Remove(k);
            return "";
        }

        // ---------- Kitap işlemleri ----------
        public static Kitap? KitapBul(int id)
        {
            return Kitaplar.FirstOrDefault(k => k.Id == id);
        }

        // Polimorfizm: seçilen türe göre farklı alt sınıf üretilir
        public static Kitap KitapOlustur(string tur)
        {
            if (tur == "Paylaşım") return new PaylasimKitabi();
            return new TakasKitabi();
        }

        public static string KitapEkle(Kitap kitap, Kullanici ekleyen)
        {
            if (!ekleyen.YetkiVarMi(Islemler.KitapEkle)) return "Kitap ekleme yetkin yok.";
            kitap.SahipId = ekleyen.Id;
            KitapKaydet(kitap);
            return "";
        }

        public static string KitapSil(int id, Kullanici islemYapan)
        {
            Kitap? kitap = KitapBul(id);
            if (kitap == null) return "Kitap bulunamadı.";

            bool sahibi = kitap.SahipId == islemYapan.Id && islemYapan.YetkiVarMi(Islemler.KitapEkle);
            bool yonetici = islemYapan.YetkiVarMi(Islemler.IlanSil);
            if (!sahibi && !yonetici) return "Bu ilanı silme yetkin yok.";

            KitapKaldir(id);
            return "";
        }

        private static void KitapKaydet(Kitap kitap)
        {
            kitap.Id = kitapSayac++;
            Kitaplar.Add(kitap);
        }

        private static void KitapKaldir(int id)
        {
            Kitaplar.RemoveAll(k => k.Id == id);
            Talepler.RemoveAll(t => t.KitapId == id);
        }

        // ---------- Talep işlemleri ----------
        public static string TalepOlustur(int kitapId, Kullanici talepEden)
        {
            if (!talepEden.YetkiVarMi(Islemler.TalepGonder)) return "Talep gönderme yetkin yok.";

            Kitap? kitap = KitapBul(kitapId);
            if (kitap == null) return "Kitap bulunamadı.";

            ITakasEdilebilir ilan = kitap;
            if (!ilan.Musait) return "Bu kitap artık müsait değil.";
            if (kitap.SahipId == talepEden.Id) return "Kendi kitabına talep gönderemezsin.";

            bool zatenVar = Talepler.Any(t => t.KitapId == kitapId && t.TalepEdenId == talepEden.Id && t.Durum == "Beklemede");
            if (zatenVar) return "Bu kitap için zaten bekleyen bir talebin var.";

            Talepler.Add(new TakasTalebi { Id = talepSayac++, KitapId = kitapId, TalepEdenId = talepEden.Id });
            return "";
        }

        public static string TalepKarar(int talepId, Kullanici kararVeren, bool onayla)
        {
            if (!kararVeren.YetkiVarMi(Islemler.TalepKarar)) return "Talepleri yanıtlama yetkin yok.";

            TakasTalebi? talep = Talepler.FirstOrDefault(t => t.Id == talepId);
            if (talep == null) return "Talep bulunamadı.";

            Kitap? kitap = KitapBul(talep.KitapId);
            if (kitap == null || kitap.SahipId != kararVeren.Id) return "Bu talep senin kitabına ait değil.";
            if (talep.Durum != "Beklemede") return "Bu talep zaten sonuçlandırılmış.";

            if (!onayla)
            {
                talep.Durum = "Reddedildi";
                return "";
            }

            talep.Durum = "Onaylandı";
            kitap.TakasTamamlandi();

            foreach (TakasTalebi diger in Talepler.Where(t => t.KitapId == kitap.Id && t.Id != talep.Id && t.Durum == "Beklemede"))
                diger.Durum = "Reddedildi";

            return "";
        }

        // ---------- Polimorfik liste: farklı tipler tek listede ----------
        public static List<IVarlik> TumKayitlar()
        {
            List<IVarlik> liste = new List<IVarlik>();
            liste.AddRange(Kullanicilar);
            liste.AddRange(Kitaplar);
            liste.AddRange(Talepler);
            return liste;
        }
    }
}