using System.Drawing;
using KitapDongu.Siniflar;

namespace KitapDongu.Arayuz
{
    public partial class FrmOgrenci : Form
    {
        private readonly Kullanici aktif;
        private readonly Button[] menuler;

        public FrmOgrenci()
        {
            InitializeComponent();
            aktif = Sistem.AktifKullanici!;
            menuler = new Button[] { btnMenuKitaplar, btnMenuKitaplarim, btnMenuTalepler };

            StilVer();

            cmbDurum.Items.AddRange(new object[] { "Yeni", "İyi", "Orta", "Eski" });
            cmbDurum.SelectedIndex = 1;
            cmbTur.Items.AddRange(new object[] { "Takas", "Paylaşım" });
            cmbTur.SelectedIndex = 0;

            lblKullaniciAdi.Text = aktif.AdSoyad;
            lblRol.Text = aktif.Rol;

            SayfaGoster(0);
        }

        private void StilVer()
        {
            Gorunum.GridAyarla(dgvKitaplar);
            Gorunum.GridAyarla(dgvKitaplarim);
            Gorunum.GridAyarla(dgvGelen);
            Gorunum.GridAyarla(dgvGiden);

            Gorunum.MenuButonu(btnMenuKitaplar);
            Gorunum.MenuButonu(btnMenuKitaplarim);
            Gorunum.MenuButonu(btnMenuTalepler);

            Gorunum.Buton(btnCikis, Color.FromArgb(55, 75, 98));
            Gorunum.Buton(btnTalepGonder, Gorunum.Ana);
            Gorunum.Buton(btnKitapEkle, Gorunum.Ana);
            Gorunum.Buton(btnKitapSil, Gorunum.Tehlike);
            Gorunum.Buton(btnOnayla, Gorunum.Ana);
            Gorunum.Buton(btnReddet, Gorunum.Tehlike);

            Gorunum.Kart(pnlKitapForm);
            Gorunum.Kart(pnlGelen);

            Gorunum.Girdi(txtAra);
            Gorunum.Girdi(txtAd);
            Gorunum.Girdi(txtYazar);
            Gorunum.Girdi(txtKategori);
            Gorunum.Girdi(cmbDurum);
            Gorunum.Girdi(cmbTur);

            Gorunum.KucukEtiket(lblAd);
            Gorunum.KucukEtiket(lblYazar);
            Gorunum.KucukEtiket(lblKategori);
            Gorunum.KucukEtiket(lblDurum);
            Gorunum.KucukEtiket(lblTur);
        }

        private void SayfaGoster(int no)
        {
            pnlKitaplar.Visible = (no == 0);
            pnlKitaplarim.Visible = (no == 1);
            pnlTalepler.Visible = (no == 2);

            Gorunum.MenuSec(menuler[no], menuler);

            string[] basliklar = { "Kitapları Keşfet", "Kitaplarım", "Takas Talepleri" };
            string[] altlar =
            {
                aktif.KarsilamaMesaji(),    // Polimorfizm: öğrenciye özel mesaj
                "Kendi kitap ilanlarını ekle ve yönet.",
                "Gelen talepleri yanıtla, gönderdiklerini takip et."
            };
            lblSayfaBaslik.Text = basliklar[no];
            lblSayfaAlt.Text = altlar[no];

            Yenile();
        }

        private void Yenile()
        {
            TumKitaplariListele();
            KitaplarimiListele();
            TalepleriListele();
        }

        private void TumKitaplariListele()
        {
            string ara = txtAra.Text.Trim();

            dgvKitaplar.DataSource = Sistem.Kitaplar
                .Where(k => k.SahipId != aktif.Id && k.Musait)
                .Where(k => ara == ""
                    || k.Ad.Contains(ara, StringComparison.CurrentCultureIgnoreCase)
                    || k.Yazar.Contains(ara, StringComparison.CurrentCultureIgnoreCase)
                    || k.Kategori.Contains(ara, StringComparison.CurrentCultureIgnoreCase))
                .Select(k => new
                {
                    k.Id,
                    Kitap = k.Ad,
                    k.Yazar,
                    k.Kategori,
                    k.Durum,
                    Tür = k.IslemTuru,
                    Sahibi = Sistem.KullaniciAdiGetir(k.SahipId)
                }).ToList();

            Gorunum.IdGizle(dgvKitaplar);
        }

        private void KitaplarimiListele()
        {
            dgvKitaplarim.DataSource = Sistem.Kitaplar
                .Where(k => k.SahipId == aktif.Id)
                .Select(k => new
                {
                    k.Id,
                    Kitap = k.Ad,
                    k.Yazar,
                    k.Kategori,
                    k.Durum,
                    Tür = k.IslemTuru,
                    Ilan = k.Musait ? "Müsait" : "Takas edildi"
                }).ToList();

            Gorunum.IdGizle(dgvKitaplarim);
        }

        private void TalepleriListele()
        {
            dgvGelen.DataSource = Sistem.Talepler
                .Where(t => Sistem.KitapBul(t.KitapId)?.SahipId == aktif.Id)
                .Select(t => new
                {
                    t.Id,
                    Kitap = Sistem.KitapBul(t.KitapId)?.Ad,
                    Isteyen = Sistem.KullaniciAdiGetir(t.TalepEdenId),
                    Tarih = t.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    t.Durum
                }).ToList();
            Gorunum.IdGizle(dgvGelen);

            dgvGiden.DataSource = Sistem.Talepler
                .Where(t => t.TalepEdenId == aktif.Id)
                .Select(t => new
                {
                    t.Id,
                    Kitap = Sistem.KitapBul(t.KitapId)?.Ad,
                    Sahibi = Sistem.KullaniciAdiGetir(Sistem.KitapBul(t.KitapId)?.SahipId ?? 0),
                    Tarih = t.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    t.Durum
                }).ToList();
            Gorunum.IdGizle(dgvGiden);
        }

        // ---------- Menü ----------
        private void btnMenuKitaplar_Click(object sender, EventArgs e) { SayfaGoster(0); }
        private void btnMenuKitaplarim_Click(object sender, EventArgs e) { SayfaGoster(1); }
        private void btnMenuTalepler_Click(object sender, EventArgs e) { SayfaGoster(2); }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            TumKitaplariListele();
        }

        // ---------- Talep gönder ----------
        private void btnTalepGonder_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvKitaplar);
            if (id < 0)
            {
                Gorunum.Uyari("Önce listeden bir kitap seç.");
                return;
            }

            string hata = Sistem.TalepOlustur(id, aktif);
            if (hata != "")
            {
                Gorunum.Uyari(hata);
                return;
            }

            // Polimorfizm: Takas veya Paylaşım kitabına göre farklı mesaj
            Kitap? kitap = Sistem.KitapBul(id);
            Gorunum.Bilgi("Talebin gönderildi.\n\n" + kitap?.TalepMesaji());
            Yenile();
        }

        // ---------- Kitap ekle / sil ----------
        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "" || txtYazar.Text.Trim() == "" || txtKategori.Text.Trim() == "")
            {
                Gorunum.Uyari("Kitap adı, yazar ve kategori boş bırakılamaz.");
                return;
            }

            Kitap kitap = Sistem.KitapOlustur(cmbTur.Text);   // TakasKitabi veya PaylasimKitabi
            kitap.Ad = txtAd.Text.Trim();
            kitap.Yazar = txtYazar.Text.Trim();
            kitap.Kategori = txtKategori.Text.Trim();
            kitap.Durum = cmbDurum.Text;

            string hata = Sistem.KitapEkle(kitap, aktif);
            if (hata != "")
            {
                Gorunum.Uyari(hata);
                return;
            }

            txtAd.Clear();
            txtYazar.Clear();
            txtKategori.Clear();
            Gorunum.Bilgi("İlanın yayınlandı.");
            Yenile();
        }

        private void btnKitapSil_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvKitaplarim);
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

        // ---------- Gelen talepleri yanıtla ----------
        private void btnOnayla_Click(object sender, EventArgs e) { TalepKarari(true); }
        private void btnReddet_Click(object sender, EventArgs e) { TalepKarari(false); }

        private void TalepKarari(bool onayla)
        {
            int id = Gorunum.SeciliId(dgvGelen);
            if (id < 0)
            {
                Gorunum.Uyari("Önce gelen talepler listesinden bir talep seç.");
                return;
            }

            string hata = Sistem.TalepKarar(id, aktif, onayla);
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