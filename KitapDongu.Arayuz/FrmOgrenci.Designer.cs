using System.Drawing;
using System.Windows.Forms;

namespace KitapDongu.Arayuz
{
    partial class FrmOgrenci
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
            btnMenuKitaplar = new Button();
            btnMenuKitaplarim = new Button();
            btnMenuTalepler = new Button();
            btnCikis = new Button();
            pnlIcerik = new Panel();
            pnlBaslik = new Panel();
            lblSayfaBaslik = new Label();
            lblSayfaAlt = new Label();
            pnlKitaplar = new Panel();
            pnlAraBar = new Panel();
            txtAra = new TextBox();
            btnTalepGonder = new Button();
            dgvKitaplar = new DataGridView();
            pnlKitaplarim = new Panel();
            pnlKitapForm = new Panel();
            lblAd = new Label();
            txtAd = new TextBox();
            lblYazar = new Label();
            txtYazar = new TextBox();
            lblKategori = new Label();
            txtKategori = new TextBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            lblTur = new Label();
            cmbTur = new ComboBox();
            btnKitapEkle = new Button();
            pnlKitaplarimAlt = new Panel();
            btnKitapSil = new Button();
            dgvKitaplarim = new DataGridView();
            pnlTalepler = new Panel();
            pnlGelen = new Panel();
            lblGelen = new Label();
            dgvGelen = new DataGridView();
            pnlGelenAlt = new Panel();
            btnOnayla = new Button();
            btnReddet = new Button();
            lblGiden = new Label();
            dgvGiden = new DataGridView();
            SuspendLayout();
            //
            // pnlMenu
            //
            pnlMenu.BackColor = Color.FromArgb(21, 34, 50);
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Controls.Add(lblAltLogo);
            pnlMenu.Controls.Add(lblKullaniciAdi);
            pnlMenu.Controls.Add(lblRol);
            pnlMenu.Controls.Add(btnMenuKitaplar);
            pnlMenu.Controls.Add(btnMenuKitaplarim);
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
            lblRol.Text = "Öğrenci";
            //
            // btnMenuKitaplar
            //
            btnMenuKitaplar.Location = new Point(0, 195);
            btnMenuKitaplar.Name = "btnMenuKitaplar";
            btnMenuKitaplar.Size = new Size(230, 46);
            btnMenuKitaplar.Text = "Kitapları Keşfet";
            btnMenuKitaplar.Click += new System.EventHandler(btnMenuKitaplar_Click);
            //
            // btnMenuKitaplarim
            //
            btnMenuKitaplarim.Location = new Point(0, 245);
            btnMenuKitaplarim.Name = "btnMenuKitaplarim";
            btnMenuKitaplarim.Size = new Size(230, 46);
            btnMenuKitaplarim.Text = "Kitaplarım";
            btnMenuKitaplarim.Click += new System.EventHandler(btnMenuKitaplarim_Click);
            //
            // btnMenuTalepler
            //
            btnMenuTalepler.Location = new Point(0, 295);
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
            pnlIcerik.Controls.Add(pnlKitaplar);
            pnlIcerik.Controls.Add(pnlKitaplarim);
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
            // pnlKitaplar
            //
            pnlKitaplar.Controls.Add(dgvKitaplar);
            pnlKitaplar.Controls.Add(pnlAraBar);
            pnlKitaplar.Dock = DockStyle.Fill;
            pnlKitaplar.Name = "pnlKitaplar";
            pnlKitaplar.Padding = new Padding(20);
            //
            // pnlAraBar
            //
            pnlAraBar.Controls.Add(txtAra);
            pnlAraBar.Controls.Add(btnTalepGonder);
            pnlAraBar.Dock = DockStyle.Top;
            pnlAraBar.Name = "pnlAraBar";
            pnlAraBar.Size = new Size(830, 60);
            //
            // txtAra
            //
            txtAra.Location = new Point(0, 14);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Kitap, yazar veya kategori ara...";
            txtAra.Size = new Size(380, 27);
            txtAra.TextChanged += new System.EventHandler(txtAra_TextChanged);
            //
            // btnTalepGonder
            //
            btnTalepGonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTalepGonder.Location = new Point(620, 8);
            btnTalepGonder.Name = "btnTalepGonder";
            btnTalepGonder.Size = new Size(210, 40);
            btnTalepGonder.Text = "Takas Talebi Gönder";
            btnTalepGonder.Click += new System.EventHandler(btnTalepGonder_Click);
            //
            // dgvKitaplar
            //
            dgvKitaplar.Dock = DockStyle.Fill;
            dgvKitaplar.Name = "dgvKitaplar";
            //
            // pnlKitaplarim
            //
            pnlKitaplarim.Controls.Add(dgvKitaplarim);
            pnlKitaplarim.Controls.Add(pnlKitaplarimAlt);
            pnlKitaplarim.Controls.Add(pnlKitapForm);
            pnlKitaplarim.Dock = DockStyle.Fill;
            pnlKitaplarim.Name = "pnlKitaplarim";
            pnlKitaplarim.Padding = new Padding(20);
            //
            // pnlKitapForm
            //
            pnlKitapForm.Controls.Add(lblAd);
            pnlKitapForm.Controls.Add(txtAd);
            pnlKitapForm.Controls.Add(lblYazar);
            pnlKitapForm.Controls.Add(txtYazar);
            pnlKitapForm.Controls.Add(lblKategori);
            pnlKitapForm.Controls.Add(txtKategori);
            pnlKitapForm.Controls.Add(lblDurum);
            pnlKitapForm.Controls.Add(cmbDurum);
            pnlKitapForm.Controls.Add(lblTur);
            pnlKitapForm.Controls.Add(cmbTur);
            pnlKitapForm.Controls.Add(btnKitapEkle);
            pnlKitapForm.Dock = DockStyle.Top;
            pnlKitapForm.Name = "pnlKitapForm";
            pnlKitapForm.Size = new Size(830, 150);
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(20, 14);
            lblAd.Name = "lblAd";
            lblAd.Text = "KİTAP ADI";
            //
            // txtAd
            //
            txtAd.Location = new Point(20, 36);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(250, 27);
            //
            // lblYazar
            //
            lblYazar.AutoSize = true;
            lblYazar.Location = new Point(290, 14);
            lblYazar.Name = "lblYazar";
            lblYazar.Text = "YAZAR";
            //
            // txtYazar
            //
            txtYazar.Location = new Point(290, 36);
            txtYazar.Name = "txtYazar";
            txtYazar.Size = new Size(250, 27);
            //
            // lblKategori
            //
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(560, 14);
            lblKategori.Name = "lblKategori";
            lblKategori.Text = "KATEGORİ";
            //
            // txtKategori
            //
            txtKategori.Location = new Point(560, 36);
            txtKategori.Name = "txtKategori";
            txtKategori.Size = new Size(250, 27);
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(20, 82);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "KİTABIN DURUMU";
            //
            // cmbDurum
            //
            cmbDurum.Location = new Point(20, 104);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(250, 28);
            //
            // lblTur
            //
            lblTur.AutoSize = true;
            lblTur.Location = new Point(290, 82);
            lblTur.Name = "lblTur";
            lblTur.Text = "İLAN TÜRÜ";
            //
            // cmbTur
            //
            cmbTur.Location = new Point(290, 104);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(250, 28);
            //
            // btnKitapEkle
            //
            btnKitapEkle.Location = new Point(560, 98);
            btnKitapEkle.Name = "btnKitapEkle";
            btnKitapEkle.Size = new Size(250, 40);
            btnKitapEkle.Text = "İlanı Yayınla";
            btnKitapEkle.Click += new System.EventHandler(btnKitapEkle_Click);
            //
            // pnlKitaplarimAlt
            //
            pnlKitaplarimAlt.Controls.Add(btnKitapSil);
            pnlKitaplarimAlt.Dock = DockStyle.Bottom;
            pnlKitaplarimAlt.Name = "pnlKitaplarimAlt";
            pnlKitaplarimAlt.Size = new Size(830, 60);
            //
            // btnKitapSil
            //
            btnKitapSil.Location = new Point(0, 12);
            btnKitapSil.Name = "btnKitapSil";
            btnKitapSil.Size = new Size(200, 40);
            btnKitapSil.Text = "Seçili İlanı Sil";
            btnKitapSil.Click += new System.EventHandler(btnKitapSil_Click);
            //
            // dgvKitaplarim
            //
            dgvKitaplarim.Dock = DockStyle.Fill;
            dgvKitaplarim.Name = "dgvKitaplarim";
            //
            // pnlTalepler
            //
            pnlTalepler.Controls.Add(dgvGiden);
            pnlTalepler.Controls.Add(lblGiden);
            pnlTalepler.Controls.Add(pnlGelen);
            pnlTalepler.Dock = DockStyle.Fill;
            pnlTalepler.Name = "pnlTalepler";
            pnlTalepler.Padding = new Padding(20);
            //
            // pnlGelen
            //
            pnlGelen.Controls.Add(dgvGelen);
            pnlGelen.Controls.Add(pnlGelenAlt);
            pnlGelen.Controls.Add(lblGelen);
            pnlGelen.Dock = DockStyle.Top;
            pnlGelen.Name = "pnlGelen";
            pnlGelen.Padding = new Padding(1);
            pnlGelen.Size = new Size(830, 300);
            //
            // lblGelen
            //
            lblGelen.AutoSize = false;
            lblGelen.BackColor = Color.White;
            lblGelen.Dock = DockStyle.Top;
            lblGelen.Font = new Font("Segoe UI Semibold", 11F);
            lblGelen.ForeColor = Color.FromArgb(44, 62, 80);
            lblGelen.Name = "lblGelen";
            lblGelen.Padding = new Padding(14, 0, 0, 0);
            lblGelen.Size = new Size(828, 42);
            lblGelen.Text = "Gelen Talepler (kitaplarım için)";
            lblGelen.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dgvGelen
            //
            dgvGelen.Dock = DockStyle.Fill;
            dgvGelen.Name = "dgvGelen";
            //
            // pnlGelenAlt
            //
            pnlGelenAlt.BackColor = Color.White;
            pnlGelenAlt.Controls.Add(btnOnayla);
            pnlGelenAlt.Controls.Add(btnReddet);
            pnlGelenAlt.Dock = DockStyle.Bottom;
            pnlGelenAlt.Name = "pnlGelenAlt";
            pnlGelenAlt.Size = new Size(828, 56);
            //
            // btnOnayla
            //
            btnOnayla.Location = new Point(14, 9);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(130, 38);
            btnOnayla.Text = "Onayla";
            btnOnayla.Click += new System.EventHandler(btnOnayla_Click);
            //
            // btnReddet
            //
            btnReddet.Location = new Point(154, 9);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(130, 38);
            btnReddet.Text = "Reddet";
            btnReddet.Click += new System.EventHandler(btnReddet_Click);
            //
            // lblGiden
            //
            lblGiden.AutoSize = false;
            lblGiden.Dock = DockStyle.Top;
            lblGiden.Font = new Font("Segoe UI Semibold", 11F);
            lblGiden.ForeColor = Color.FromArgb(44, 62, 80);
            lblGiden.Name = "lblGiden";
            lblGiden.Size = new Size(830, 48);
            lblGiden.Text = "Gönderdiğim Talepler";
            lblGiden.TextAlign = ContentAlignment.BottomLeft;
            //
            // dgvGiden
            //
            dgvGiden.Dock = DockStyle.Fill;
            dgvGiden.Name = "dgvGiden";
            //
            // FrmOgrenci
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1000, 640);
            Name = "FrmOgrenci";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KitapDöngü - Öğrenci Paneli";
            ResumeLayout(false);
        }

        private Panel pnlMenu;
        private Label lblLogo;
        private Label lblAltLogo;
        private Label lblKullaniciAdi;
        private Label lblRol;
        private Button btnMenuKitaplar;
        private Button btnMenuKitaplarim;
        private Button btnMenuTalepler;
        private Button btnCikis;
        private Panel pnlIcerik;
        private Panel pnlBaslik;
        private Label lblSayfaBaslik;
        private Label lblSayfaAlt;
        private Panel pnlKitaplar;
        private Panel pnlAraBar;
        private TextBox txtAra;
        private Button btnTalepGonder;
        private DataGridView dgvKitaplar;
        private Panel pnlKitaplarim;
        private Panel pnlKitapForm;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblYazar;
        private TextBox txtYazar;
        private Label lblKategori;
        private TextBox txtKategori;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Label lblTur;
        private ComboBox cmbTur;
        private Button btnKitapEkle;
        private Panel pnlKitaplarimAlt;
        private Button btnKitapSil;
        private DataGridView dgvKitaplarim;
        private Panel pnlTalepler;
        private Panel pnlGelen;
        private Label lblGelen;
        private DataGridView dgvGelen;
        private Panel pnlGelenAlt;
        private Button btnOnayla;
        private Button btnReddet;
        private Label lblGiden;
        private DataGridView dgvGiden;
    }
}