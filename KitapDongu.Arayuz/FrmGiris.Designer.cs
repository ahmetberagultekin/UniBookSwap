using System.Drawing;
using System.Windows.Forms;

namespace KitapDongu.Arayuz
{
    partial class FrmGiris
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
            pnlSol = new Panel();
            lblMarka = new Label();
            lblAltMarka = new Label();
            lblSlogan = new Label();
            lblSka4 = new Label();
            lblSka12 = new Label();
            pnlSag = new Panel();
            lblGirisBaslik = new Label();
            lblGirisAlt = new Label();
            lblKullanici = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            chkGoster = new CheckBox();
            btnGiris = new Button();
            lblDemo = new Label();
            lnkYonetici = new LinkLabel();
            lnkOgrenci = new LinkLabel();
            SuspendLayout();
            //
            // pnlSol
            //
            pnlSol.BackColor = Color.FromArgb(21, 34, 50);
            pnlSol.Controls.Add(lblMarka);
            pnlSol.Controls.Add(lblAltMarka);
            pnlSol.Controls.Add(lblSlogan);
            pnlSol.Controls.Add(lblSka4);
            pnlSol.Controls.Add(lblSka12);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(400, 560);
            //
            // lblMarka
            //
            lblMarka.AutoSize = false;
            lblMarka.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblMarka.ForeColor = Color.White;
            lblMarka.Location = new Point(36, 140);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(340, 56);
            lblMarka.Text = "KitapDöngü";
            //
            // lblAltMarka
            //
            lblAltMarka.AutoSize = false;
            lblAltMarka.Font = new Font("Segoe UI", 11F);
            lblAltMarka.ForeColor = Color.FromArgb(74, 201, 140);
            lblAltMarka.Location = new Point(40, 198);
            lblAltMarka.Name = "lblAltMarka";
            lblAltMarka.Size = new Size(340, 24);
            lblAltMarka.Text = "Kampüs Paylaşım Ağı";
            //
            // lblSlogan
            //
            lblSlogan.AutoSize = false;
            lblSlogan.Font = new Font("Segoe UI", 12F);
            lblSlogan.ForeColor = Color.FromArgb(190, 205, 220);
            lblSlogan.Location = new Point(40, 245);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(320, 70);
            lblSlogan.Text = "Okuduğun kitap, başkasının yeni kitabı olsun. Paylaş, takas et, döngüye kat.";
            //
            // lblSka4
            //
            lblSka4.AutoSize = false;
            lblSka4.BackColor = Color.FromArgb(34, 139, 94);
            lblSka4.Font = new Font("Segoe UI Semibold", 9.5F);
            lblSka4.ForeColor = Color.White;
            lblSka4.Location = new Point(40, 340);
            lblSka4.Name = "lblSka4";
            lblSka4.Size = new Size(270, 34);
            lblSka4.Text = "SKA 4  •  Nitelikli Eğitim";
            lblSka4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSka12
            //
            lblSka12.AutoSize = false;
            lblSka12.BackColor = Color.FromArgb(34, 139, 94);
            lblSka12.Font = new Font("Segoe UI Semibold", 9.5F);
            lblSka12.ForeColor = Color.White;
            lblSka12.Location = new Point(40, 386);
            lblSka12.Name = "lblSka12";
            lblSka12.Size = new Size(320, 34);
            lblSka12.Text = "SKA 12  •  Sorumlu Üretim ve Tüketim";
            lblSka12.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlSag
            //
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(lblGirisBaslik);
            pnlSag.Controls.Add(lblGirisAlt);
            pnlSag.Controls.Add(lblKullanici);
            pnlSag.Controls.Add(txtKullaniciAdi);
            pnlSag.Controls.Add(lblSifre);
            pnlSag.Controls.Add(txtSifre);
            pnlSag.Controls.Add(chkGoster);
            pnlSag.Controls.Add(btnGiris);
            pnlSag.Controls.Add(lblDemo);
            pnlSag.Controls.Add(lnkYonetici);
            pnlSag.Controls.Add(lnkOgrenci);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Name = "pnlSag";
            //
            // lblGirisBaslik
            //
            lblGirisBaslik.AutoSize = false;
            lblGirisBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGirisBaslik.ForeColor = Color.FromArgb(44, 62, 80);
            lblGirisBaslik.Location = new Point(80, 105);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(340, 42);
            lblGirisBaslik.Text = "Tekrar hoş geldin";
            //
            // lblGirisAlt
            //
            lblGirisAlt.AutoSize = false;
            lblGirisAlt.Font = new Font("Segoe UI", 10F);
            lblGirisAlt.ForeColor = Color.FromArgb(120, 130, 145);
            lblGirisAlt.Location = new Point(82, 150);
            lblGirisAlt.Name = "lblGirisAlt";
            lblGirisAlt.Size = new Size(340, 40);
            lblGirisAlt.Text = "Hesabına giriş yap, kitap paylaşmaya başla.";
            //
            // lblKullanici
            //
            lblKullanici.AutoSize = true;
            lblKullanici.Location = new Point(82, 212);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Text = "KULLANICI ADI";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new Point(82, 236);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(340, 27);
            txtKullaniciAdi.TabIndex = 0;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(82, 285);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "ŞİFRE";
            //
            // txtSifre
            //
            txtSifre.Location = new Point(82, 309);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(340, 27);
            txtSifre.TabIndex = 1;
            txtSifre.UseSystemPasswordChar = true;
            //
            // chkGoster
            //
            chkGoster.AutoSize = true;
            chkGoster.Location = new Point(82, 348);
            chkGoster.Name = "chkGoster";
            chkGoster.Text = "Şifreyi göster";
            chkGoster.CheckedChanged += new System.EventHandler(chkGoster_CheckedChanged);
            //
            // btnGiris
            //
            btnGiris.Location = new Point(82, 392);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(340, 46);
            btnGiris.TabIndex = 2;
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += new System.EventHandler(btnGiris_Click);
            //
            // lblDemo
            //
            lblDemo.AutoSize = true;
            lblDemo.Location = new Point(82, 470);
            lblDemo.Name = "lblDemo";
            lblDemo.Text = "Hızlı doldur:";
            //
            // lnkYonetici
            //
            lnkYonetici.AutoSize = true;
            lnkYonetici.Location = new Point(165, 470);
            lnkYonetici.Name = "lnkYonetici";
            lnkYonetici.Text = "Yönetici";
            lnkYonetici.LinkClicked += new LinkLabelLinkClickedEventHandler(lnkYonetici_LinkClicked);
            //
            // lnkOgrenci
            //
            lnkOgrenci.AutoSize = true;
            lnkOgrenci.Location = new Point(230, 470);
            lnkOgrenci.Name = "lnkOgrenci";
            lnkOgrenci.Text = "Öğrenci";
            lnkOgrenci.LinkClicked += new LinkLabelLinkClickedEventHandler(lnkOgrenci_LinkClicked);
            //
            // FrmGiris
            //
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(pnlSag);
            Controls.Add(pnlSol);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KitapDöngü - Giriş";
            ResumeLayout(false);
        }

        private Panel pnlSol;
        private Label lblMarka;
        private Label lblAltMarka;
        private Label lblSlogan;
        private Label lblSka4;
        private Label lblSka12;
        private Panel pnlSag;
        private Label lblGirisBaslik;
        private Label lblGirisAlt;
        private Label lblKullanici;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private CheckBox chkGoster;
        private Button btnGiris;
        private Label lblDemo;
        private LinkLabel lnkYonetici;
        private LinkLabel lnkOgrenci;
    }
}