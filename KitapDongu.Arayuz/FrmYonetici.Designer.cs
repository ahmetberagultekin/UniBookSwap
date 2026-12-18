using System.Drawing;
using System.Windows.Forms;

namespace KitapDongu.Arayuz
{
    partial class FrmYonetici
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            lblLogo = new Label();
            lblAltLogo = new Label();
            lblKullaniciAdi = new Label();
            lblRol = new Label();
            btnMenuGenel = new Button();
            btnMenuKullanicilar = new Button();
            btnMenuKitaplar = new Button();
            btnMenuTalepler = new Button();
            btnCikis = new Button();
            pnlIcerik = new Panel();
            pnlBaslik = new Panel();
            lblSayfaBaslik = new Label();
            lblSayfaAlt = new Label();
            pnlGenel = new Panel();
            pnlKart1 = new Panel();
            lblSayi1 = new Label();
            lblKartAd1 = new Label();
            pnlKart2 = new Panel();
            lblSayi2 = new Label();
            lblKartAd2 = new Label();
            pnlKart3 = new Panel();
            lblSayi3 = new Label();
            lblKartAd3 = new Label();
            pnlKart4 = new Panel();
            lblSayi4 = new Label();
            lblKartAd4 = new Label();
            lblKayitlar = new Label();
            lstKayitlar = new ListBox();
            pnlKullanicilar = new Panel();
            dgvKullanicilar = new DataGridView();
            pnlKullaniciAlt = new Panel();
            btnKullaniciSil = new Button();
            pnlKitaplar = new Panel();
            dgvKitaplar = new DataGridView();
            pnlKitapAlt = new Panel();
            btnKitapSil = new Button();
            pnlTalepler = new Panel();
            dgvTalepler = new DataGridView();
            SuspendLayout();
            //
            // pnlMenu
            //
            pnlMenu.BackColor = Color.FromArgb(21, 34, 50);
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Controls.Add(lblAltLogo);
            pnlMenu.Controls.Add(lblKullaniciAdi);
            pnlMenu.Controls.Add(lblRol);
            pnlMenu.Controls.Add(btnMenuGenel);
            pnlMenu.Controls.Add(btnMenuKullanicilar);
            pnlMenu.Controls.Add(btnMenuKitaplar);
            pnlMenu.Controls.Add(btnMenuTalepler);
            pnlMenu.Controls.Add(btnCikis);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(230, 680);
            //
            // lblLogo
            //
            lblLogo.AutoSize = false;
            lblLogo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(22, 28);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(195, 36);
            lblLogo.Text = "KitapDöngü";
            //
            // lblAltLogo
            //
            lblAltLogo.AutoSize = false;
            lblAltLogo.Font = new Font("Segoe UI", 9F);
            lblAltLogo.ForeColor = Color.FromArgb(140, 160, 180);
            lblAltLogo.Location = new Point(24, 64);
            lblAltLogo.Name = "lblAltLogo";
            lblAltLogo.Size = new Size(190, 20);
            lblAltLogo.Text = "Kampüs Paylaşım Ağı";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = false;
            lblKullaniciAdi.Font = new Font("Segoe UI Semibold", 11F);
            lblKullaniciAdi.ForeColor = Color.White;
            lblKullaniciAdi.Location = new Point(24, 115);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(195, 24);
            lblKullaniciAdi.Text = "Kullanıcı";
            //
            // lblRol
            //
            lblRol.AutoSize = false;
            lblRol.Font = new Font("Segoe UI", 9F);
            lblRol.ForeColor = Color.FromArgb(74, 201, 140);
            lblRol.Location = new Point(24, 140);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(190, 20);
            lblRol.Text = "Yönetici";
            //
            // btnMenuGenel
            //
            btnMenuGenel.Location = new Point(0, 195);
            btnMenuGenel.Name = "btnMenuGenel";
            btnMenuGenel.Size = new Size(230, 46);
            btnMenuGenel.Text = "Genel Bakış";
            btnMenuGenel.Click += new System.EventHandler(btnMenuGenel_Click);
            //
            // btnMenuKullanicilar
            //
            btnMenuKullanicilar.Location = new Point(0, 245);
            btnMenuKullanicilar.Name = "btnMenuKullanicilar";
            btnMenuKullanicilar.Size = new Size(230, 46);
            btnMenuKullanicilar.Text = "Kullanıcılar";
            btnMenuKullanicilar.Click += new System.EventHandler(btnMenuKullanicilar_Click);
            //
            // btnMenuKitaplar
            //
            btnMenuKitaplar.Location = new Point(0, 295);
            btnMenuKitaplar.Name = "btnMenuKitaplar";
            btnMenuKitaplar.Size = new Size(230, 46);
            btnMenuKitaplar.Text = "Kitap İlanları";
            btnMenuKitaplar.Click += new System.EventHandler(btnMenuKitaplar_Click);
            //
            // btnMenuTalepler
            //
            btnMenuTalepler.Location = new Point(0, 345);
            btnMenuTalepler.Name = "btnMenuTalepler";
            btnMenuTalepler.Size = new Size(230, 46);
            btnMenuTalepler.Text = "Takas Talepleri";
            btnMenuTalepler.Click += new System.EventHandler(btnMenuTalepler_Click);
            //
            // btnCikis
            //
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCikis.Location = new Point(20, 620);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(190, 40);
            btnCikis.Text = "Çıkış Yap";
            btnCikis.Click += new System.EventHandler(btnCikis_Click);
            //
            // pnlIcerik
            //
            pnlIcerik.BackColor = Color.FromArgb(244, 246, 249);
            pnlIcerik.Controls.Add(pnlGenel);
            pnlIcerik.Controls.Add(pnlKullanicilar);
            pnlIcerik.Controls.Add(pnlKitaplar);
            pnlIcerik.Controls.Add(pnlTalepler);
            pnlIcerik.Controls.Add(pnlBaslik);
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Name = "pnlIcerik";
            //
            // pnlBaslik
            //
            pnlBaslik.BackColor = Color.White;
            pnlBaslik.Controls.Add(lblSayfaBaslik);
            pnlBaslik.Controls.Add(lblSayfaAlt);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(870, 84);
            //
            // lblSayfaBaslik
            //
            lblSayfaBaslik.AutoSize = false;
            lblSayfaBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblSayfaBaslik.ForeColor = Color.FromArgb(44, 62, 80);
            lblSayfaBaslik.Location = new Point(26, 12);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(700, 36);
            lblSayfaBaslik.Text = "Sayfa";
            //
            // lblSayfaAlt
            //
            lblSayfaAlt.AutoSize = false;
            lblSayfaAlt.Font = new Font("Segoe UI", 9.5F);
            lblSayfaAlt.ForeColor = Color.FromArgb(120, 130, 145);
            lblSayfaAlt.Location = new Point(28, 50);
            lblSayfaAlt.Name = "lblSayfaAlt";
            lblSayfaAlt.Size = new Size(800, 22);
            lblSayfaAlt.Text = "Açıklama";
            //
            // pnlGenel
            //
            pnlGenel.Controls.Add(pnlKart1);
            pnlGenel.Controls.Add(pnlKart2);
            pnlGenel.Controls.Add(pnlKart3);
            pnlGenel.Controls.Add(pnlKart4);
            pnlGenel.Controls.Add(lblKayitlar);
            pnlGenel.Controls.Add(lstKayitlar);
            pnlGenel.Dock = DockStyle.Fill;
            pnlGenel.Name = "pnlGenel";
            //
            // pnlKart1
            //
            pnlKart1.Controls.Add(lblSayi1);
            pnlKart1.Controls.Add(lblKartAd1);
            pnlKart1.Location = new Point(20, 20);
            pnlKart1.Name = "pnlKart1";
            pnlKart1.Size = new Size(190, 100);
            //
            // lblSayi1
            //
            lblSayi1.AutoSize = false;
            lblSayi1.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblSayi1.ForeColor = Color.FromArgb(34, 139, 94);
            lblSayi1.Location = new Point(16, 12);
            lblSayi1.Name = "lblSayi1";
            lblSayi1.Size = new Size(160, 46);
            lblSayi1.Text = "0";
            //
            // lblKartAd1
            //
            lblKartAd1.AutoSize = false;
            lblKartAd1.Location = new Point(18, 64);
            lblKartAd1.Name = "lblKartAd1";
            lblKartAd1.Size = new Size(160, 22);
            lblKartAd1.Text = "Kayıtlı Öğrenci";
            //
            // pnlKart2
            //
            pnlKart2.Controls.Add(lblSayi2);
            pnlKart2.Controls.Add(lblKartAd2);
            pnlKart2.Location = new Point(225, 20);
            pnlKart2.Name = "pnlKart2";
            pnlKart2.Size = new Size(190, 100);
            //
            // lblSayi2
            //
            lblSayi2.AutoSize = false;
            lblSayi2.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblSayi2.ForeColor = Color.FromArgb(34, 139, 94);
            lblSayi2.Location = new Point(16, 12);
            lblSayi2.Name = "lblSayi2";
            lblSayi2.Size = new Size(160, 46);
            lblSayi2.Text = "0";
            //
            // lblKartAd2
            //
            lblKartAd2.AutoSize = false;
            lblKartAd2.Location = new Point(18, 64);
            lblKartAd2.Name = "lblKartAd2";
            lblKartAd2.Size = new Size(160, 22);
            lblKartAd2.Text = "Kitap İlanı";
            //
            // pnlKart3
            //
            pnlKart3.Controls.Add(lblSayi3);
            pnlKart3.Controls.Add(lblKartAd3);
            pnlKart3.Location = new Point(430, 20);
            pnlKart3.Name = "pnlKart3";
            pnlKart3.Size = new Size(190, 100);
            //
            // lblSayi3
            //
            lblSayi3.AutoSize = false;
            lblSayi3.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblSayi3.ForeColor = Color.FromArgb(214, 137, 16);
            lblSayi3.Location = new Point(16, 12);
            lblSayi3.Name = "lblSayi3";
            lblSayi3.Size = new Size(160, 46);
            lblSayi3.Text = "0";
            //
            // lblKartAd3
            //
            lblKartAd3.AutoSize = false;
            lblKartAd3.Location = new Point(18, 64);
            lblKartAd3.Name = "lblKartAd3";
            lblKartAd3.Size = new Size(160, 22);
            lblKartAd3.Text = "Bekleyen Talep";
            //
            // pnlKart4
            //
            pnlKart4.Controls.Add(lblSayi4);
            pnlKart4.Controls.Add(lblKartAd4);
            pnlKart4.Location = new Point(635, 20);
            pnlKart4.Name = "pnlKart4";
            pnlKart4.Size = new Size(190, 100);
            //
            // lblSayi4
            //
            lblSayi4.AutoSize = false;
            lblSayi4.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblSayi4.ForeColor = Color.FromArgb(34, 139, 94);
            lblSayi4.Location = new Point(16, 12);
            lblSayi4.Name = "lblSayi4";
            lblSayi4.Size = new Size(160, 46);
            lblSayi4.Text = "0";
            //
            // lblKartAd4
            //
            lblKartAd4.AutoSize = false;
            lblKartAd4.Location = new Point(18, 64);
            lblKartAd4.Name = "lblKartAd4";
            lblKartAd4.Size = new Size(160, 22);
            lblKartAd4.Text = "Tamamlanan Takas";
            //
            // lblKayitlar
            //
            lblKayitlar.AutoSize = true;
            lblKayitlar.Font = new Font("Segoe UI Semibold", 11F);
            lblKayitlar.ForeColor = Color.FromArgb(44, 62, 80);
            lblKayitlar.Location = new Point(20, 142);
            lblKayitlar.Name = "lblKayitlar";
            lblKayitlar.Text = "Sistem Kayıtları";
            //
            // lstKayitlar
            //
            lstKayitlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKayitlar.BorderStyle = BorderStyle.FixedSingle;
            lstKayitlar.Font = new Font("Segoe UI", 10F);
            lstKayitlar.IntegralHeight = false;
            lstKayitlar.ItemHeight = 23;
            lstKayitlar.Location = new Point(20, 172);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(830, 380);
            //
            // pnlKullanicilar
            //
            pnlKullanicilar.Controls.Add(dgvKullanicilar);
            pnlKullanicilar.Controls.Add(pnlKullaniciAlt);
            pnlKullanicilar.Dock = DockStyle.Fill;
            pnlKullanicilar.Name = "pnlKullanicilar";
            pnlKullanicilar.Padding = new Padding(20);
            //
            // dgvKullanicilar
            //
            dgvKullanicilar.Dock = DockStyle.Fill;
            dgvKullanicilar.Name = "dgvKullanicilar";
            //
            // pnlKullaniciAlt
            //
            pnlKullaniciAlt.Controls.Add(btnKullaniciSil);
            pnlKullaniciAlt.Dock = DockStyle.Bottom;
            pnlKullaniciAlt.Name = "pnlKullaniciAlt";
            pnlKullaniciAlt.Size = new Size(830, 60);
            //
            // btnKullaniciSil
            //
            btnKullaniciSil.Location = new Point(0, 12);
            btnKullaniciSil.Name = "btnKullaniciSil";
            btnKullaniciSil.Size = new Size(210, 40);
            btnKullaniciSil.Text = "Seçili Kullanıcıyı Sil";
            btnKullaniciSil.Click += new System.EventHandler(btnKullaniciSil_Click);
            //
            // pnlKitaplar
            //
            pnlKitaplar.Controls.Add(dgvKitaplar);
            pnlKitaplar.Controls.Add(pnlKitapAlt);
            pnlKitaplar.Dock = DockStyle.Fill;
            pnlKitaplar.Name = "pnlKitaplar";
            pnlKitaplar.Padding = new Padding(20);
            //
            // dgvKitaplar
            //
            dgvKitaplar.Dock = DockStyle.Fill;
            dgvKitaplar.Name = "dgvKitaplar";
            //
            // pnlKitapAlt
            //
            pnlKitapAlt.Controls.Add(btnKitapSil);
            pnlKitapAlt.Dock = DockStyle.Bottom;
            pnlKitapAlt.Name = "pnlKitapAlt";
            pnlKitapAlt.Size = new Size(830, 60);
            //
            // btnKitapSil
            //
            btnKitapSil.Location = new Point(0, 12);
            btnKitapSil.Name = "btnKitapSil";
            btnKitapSil.Size = new Size(210, 40);
            btnKitapSil.Text = "Seçili İlanı Sil";
            btnKitapSil.Click += new System.EventHandler(btnKitapSil_Click);
            //
            // pnlTalepler
            //
            pnlTalepler.Controls.Add(dgvTalepler);
            pnlTalepler.Dock = DockStyle.Fill;
            pnlTalepler.Name = "pnlTalepler";
            pnlTalepler.Padding = new Padding(20);
            //
            // dgvTalepler
            //
            dgvTalepler.Dock = DockStyle.Fill;
            dgvTalepler.Name = "dgvTalepler";
            //
            // FrmYonetici
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1000, 640);
            Name = "FrmYonetici";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KitapDöngü - Yönetici Paneli";
            ResumeLayout(false);
        }

        private Panel pnlMenu;
        private Label lblLogo;
        private Label lblAltLogo;
        private Label lblKullaniciAdi;
        private Label lblRol;
        private Button btnMenuGenel;
        private Button btnMenuKullanicilar;
        private Button btnMenuKitaplar;
        private Button btnMenuTalepler;
        private Button btnCikis;
        private Panel pnlIcerik;
        private Panel pnlBaslik;
        private Label lblSayfaBaslik;
        private Label lblSayfaAlt;
        private Panel pnlGenel;
        private Panel pnlKart1;
        private Label lblSayi1;
        private Label lblKartAd1;
        private Panel pnlKart2;
        private Label lblSayi2;
        private Label lblKartAd2;
        private Panel pnlKart3;
        private Label lblSayi3;
        private Label lblKartAd3;
        private Panel pnlKart4;
        private Label lblSayi4;
        private Label lblKartAd4;
        private Label lblKayitlar;
        private ListBox lstKayitlar;
        private Panel pnlKullanicilar;
        private DataGridView dgvKullanicilar;
        private Panel pnlKullaniciAlt;
        private Button btnKullaniciSil;
        private Panel pnlKitaplar;
        private DataGridView dgvKitaplar;
        private Panel pnlKitapAlt;
        private Button btnKitapSil;
        private Panel pnlTalepler;
        private DataGridView dgvTalepler;
    }
}