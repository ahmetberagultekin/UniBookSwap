using System.Drawing;
using KitapDongu.Siniflar;

namespace KitapDongu.Arayuz
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();

            Gorunum.Buton(btnGiris, Gorunum.Ana);
            Gorunum.Girdi(txtKullaniciAdi);
            Gorunum.Girdi(txtSifre);
            Gorunum.KucukEtiket(lblKullanici);
            Gorunum.KucukEtiket(lblSifre);
            Gorunum.KucukEtiket(lblDemo);
            chkGoster.ForeColor = Gorunum.Gri;
            lnkYonetici.LinkColor = Gorunum.Ana;
            lnkOgrenci.LinkColor = Gorunum.Ana;
            Gorunum.Yuvarla(lblSka4, 16);
            Gorunum.Yuvarla(lblSka12, 16);
        }

        private void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkGoster.Checked;
        }

        private void lnkYonetici_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtKullaniciAdi.Text = "admin";
            txtSifre.Text = "1234";
        }

        private void lnkOgrenci_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtKullaniciAdi.Text = "ayse";
            txtSifre.Text = "1234";
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (ad == "" || sifre == "")
            {
                Gorunum.Uyari("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            Kullanici? kullanici = Sistem.GirisYap(ad, sifre);
            if (kullanici == null)
            {
                Gorunum.Uyari("Kullanıcı adı veya şifre hatalı!");
                return;
            }

            Sistem.AktifKullanici = kullanici;

            Form panel;
            if (kullanici is Yonetici)
                panel = new FrmYonetici();
            else
                panel = new FrmOgrenci();

            this.Hide();
            panel.FormClosed += (s, a) =>
            {
                Sistem.AktifKullanici = null;
                txtSifre.Clear();
                this.Show();
            };
            panel.Show();
        }
    }
}