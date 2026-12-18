using System.Drawing;
using KitapDongu.Siniflar;

namespace KitapDongu.Arayuz
{
    public partial class FrmYonetici : Form
    {
        private readonly Kullanici aktif;
        private readonly Button[] menuler;

        public FrmYonetici()
        {
            InitializeComponent();
            aktif = Sistem.AktifKullanici!;
            menuler = new Button[] { btnMenuGenel, btnMenuKullanicilar, btnMenuKitaplar, btnMenuTalepler };

            StilVer();

            lblKullaniciAdi.Text = aktif.AdSoyad;
            lblRol.Text = aktif.Rol;

            SayfaGoster(0);
        }

        private void StilVer()
        {
            Gorunum.GridAyarla(dgvKullanicilar);
            Gorunum.GridAyarla(dgvKitaplar);
            Gorunum.GridAyarla(dgvTalepler);

            foreach (Button b in menuler) Gorunum.MenuButonu(b);

            Gorunum.Buton(btnCikis, Color.FromArgb(55, 75, 98));
            Gorunum.Buton(btnKullaniciSil, Gorunum.Tehlike);
            Gorunum.Buton(btnKitapSil, Gorunum.Tehlike);

            Gorunum.Kart(pnlKart1);
            Gorunum.Kart(pnlKart2);
            Gorunum.Kart(pnlKart3);
            Gorunum.Kart(pnlKart4);

            Gorunum.KucukEtiket(lblKartAd1);
            Gorunum.KucukEtiket(lblKartAd2);
            Gorunum.KucukEtiket(lblKartAd3);
            Gorunum.KucukEtiket(lblKartAd4);
        }

        private void SayfaGoster(int no)
        {
            pnlGenel.Visible = (no == 0);
            pnlKullanicilar.Visible = (no == 1);
            pnlKitaplar.Visible = (no == 2);
            pnlTalepler.Visible = (no == 3);

            Gorunum.MenuSec(menuler[no], menuler);

            string[] basliklar = { "Genel Bakış", "Kullanıcılar", "Kitap İlanları", "Takas Talepleri" };
            string[] altlar =
            {
                aktif.KarsilamaMesaji(),    // Polimorfizm: yöneticiye özel mesaj
                "Sisteme kayıtlı kullanıcıları görüntüle ve yönet.",
                "Öğrencilerin yayınladığı kitap ilanlarını denetle.",
                "Sistemdeki tüm takas ve paylaşım taleplerini izle."
            };
            lblSayfaBaslik.Text = basliklar[no];
            lblSayfaAlt.Text = altlar[no];

            Yenile();
        }

        private void Yenile()
        {
            // Kartlar
            lblSayi1.Text = Sistem.Kullanicilar.Count(k => k is Ogrenci).ToString();
            lblSayi2.Text = Sistem.Kitaplar.Count.ToString();
            lblSayi3.Text = Sistem.Talepler.Count(t => t.Durum == "Beklemede").ToString();
            lblSayi4.Text = Sistem.Talepler.Count(t => t.Durum == "Onaylandı").ToString();

            // Polimorfizm: farklı tipler (Kullanici, Kitap, TakasTalebi) IVarlik olarak tek listede
            lstKayitlar.Items.Clear();
            foreach (IVarlik kayit in Sistem.TumKayitlar())
                lstKayitlar.Items.Add(kayit.OzetMetni());

            dgvKullanicilar.DataSource = Sistem.Kullanicilar
                .Select(k => new
                {
                    k.Id,
                    Ad_Soyad = k.AdSoyad,
                    Kullanici_Adi = k.KullaniciAdi,
                    k.Rol,
                    Bolum = k is Ogrenci o ? o.Bolum : "-"
                }).ToList();
            Gorunum.IdGizle(dgvKullanicilar);

            dgvKitaplar.DataSource = Sistem.Kitaplar
                .Select(k => new
                {
                    k.Id,
                    Kitap = k.Ad,
                    k.Yazar,
                    k.Kategori,
                    k.Durum,
                    Tür = k.IslemTuru,
                    Sahibi = Sistem.KullaniciAdiGetir(k.SahipId),
                    Ilan = k.Musait ? "Müsait" : "Takas edildi"
                }).ToList();
            Gorunum.IdGizle(dgvKitaplar);

            dgvTalepler.DataSource = Sistem.Talepler
                .Select(t => new
                {
                    t.Id,
                    Kitap = Sistem.KitapBul(t.KitapId)?.Ad,
                    Isteyen = Sistem.KullaniciAdiGetir(t.TalepEdenId),
                    Sahibi = Sistem.KullaniciAdiGetir(Sistem.KitapBul(t.KitapId)?.SahipId ?? 0),
                    Tarih = t.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    t.Durum
                }).ToList();
            Gorunum.IdGizle(dgvTalepler);
        }

        // ---------- Menü ----------
        private void btnMenuGenel_Click(object sender, EventArgs e) { SayfaGoster(0); }
        private void btnMenuKullanicilar_Click(object sender, EventArgs e) { SayfaGoster(1); }
        private void btnMenuKitaplar_Click(object sender, EventArgs e) { SayfaGoster(2); }
        private void btnMenuTalepler_Click(object sender, EventArgs e) { SayfaGoster(3); }

        // ---------- Silme işlemleri ----------
        private void btnKullaniciSil_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvKullanicilar);
            if (id < 0)
            {
                Gorunum.Uyari("Silmek için bir kullanıcı seç.");
                return;
            }

            if (!Gorunum.Onay("Kullanıcı ve ona ait tüm ilanlar/talepler silinecek. Emin misin?")) return;

            string hata = Sistem.KullaniciSil(id, aktif);
            if (hata != "")
            {
                Gorunum.Uyari(hata);
                return;
            }
            Yenile();
        }

        private void btnKitapSil_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvKitaplar);
            if (id < 0)
            {
                Gorunum.Uyari("Silmek için bir ilan seç.");
                return;
            }

            if (!Gorunum.Onay("Bu kitap ilanı silinsin mi?")) return;

            string hata = Sistem.KitapSil(id, aktif);
            if (hata != "")
            {
                Gorunum.Uyari(hata);
                return;
            }
            Yenile();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}