using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KitapDongu.Arayuz
{
    public static class Gorunum
    {
        public static readonly Color Ana = Color.FromArgb(34, 139, 94);
        public static readonly Color Koyu = Color.FromArgb(21, 34, 50);
        public static readonly Color MenuAktif = Color.FromArgb(38, 58, 80);
        public static readonly Color Arka = Color.FromArgb(244, 246, 249);
        public static readonly Color Tehlike = Color.FromArgb(214, 69, 65);
        public static readonly Color Yazi = Color.FromArgb(44, 62, 80);
        public static readonly Color Gri = Color.FromArgb(120, 130, 145);
        public static readonly Color Cizgi = Color.FromArgb(225, 230, 236);

        private static readonly Font KalinYazi = new Font("Segoe UI", 10F, FontStyle.Bold);

        // Kontrolün köşelerini yuvarlar
        public static void Yuvarla(Control c, int yaricap)
        {
            void Uygula()
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                int d = yaricap * 2;
                GraphicsPath yol = new GraphicsPath();
                yol.AddArc(0, 0, d, d, 180, 90);
                yol.AddArc(c.Width - d, 0, d, d, 270, 90);
                yol.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                yol.AddArc(0, c.Height - d, d, d, 90, 90);
                yol.CloseFigure();
                c.Region = new Region(yol);
            }
            Uygula();
            c.SizeChanged += (s, e) => Uygula();
        }

        public static void Buton(Button b, Color renk)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = renk;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI Semibold", 10F);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            Yuvarla(b, 8);
        }

        public static void MenuButonu(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = MenuAktif;
            b.FlatAppearance.MouseDownBackColor = MenuAktif;
            b.BackColor = Koyu;
            b.ForeColor = Color.Gainsboro;
            b.Font = new Font("Segoe UI", 10.5F);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(26, 0, 0, 0);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        public static void MenuSec(Button aktif, params Button[] hepsi)
        {
            foreach (Button b in hepsi)
            {
                b.BackColor = Koyu;
                b.ForeColor = Color.Gainsboro;
                b.Font = new Font("Segoe UI", 10.5F);
            }
            aktif.BackColor = MenuAktif;
            aktif.ForeColor = Color.White;
            aktif.Font = new Font("Segoe UI Semibold", 10.5F);
        }

        public static void Girdi(Control c)
        {
            c.Font = new Font("Segoe UI", 10.5F);
            if (c is TextBox t) t.BorderStyle = BorderStyle.FixedSingle;
            if (c is ComboBox cb)
            {
                cb.DropDownStyle = ComboBoxStyle.DropDownList;
                cb.FlatStyle = FlatStyle.Flat;
                cb.BackColor = Color.White;
            }
        }

        public static void KucukEtiket(Label l)
        {
            l.Font = new Font("Segoe UI Semibold", 9F);
            l.ForeColor = Gri;
        }

        // Beyaz kart görünümü (ince çerçeveli)
        public static void Kart(Panel p)
        {
            p.BackColor = Color.White;
            p.Paint += (s, e) =>
            {
                using (Pen kalem = new Pen(Cizgi))
                    e.Graphics.DrawRectangle(kalem, 0, 0, p.Width - 1, p.Height - 1);
            };
            p.Resize += (s, e) => p.Invalidate();
        }

        public static void GridAyarla(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Cizgi;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Yazi;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 246);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Yazi;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            g.RowTemplate.Height = 38;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            g.DefaultCellStyle.ForeColor = Yazi;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 243, 233);
            g.DefaultCellStyle.SelectionForeColor = Yazi;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 252);

            // Durum sütunlarını renklendir
            g.CellFormatting += (s, e) =>
            {
                if (e.Value == null || e.ColumnIndex < 0) return;
                string kolon = g.Columns[e.ColumnIndex].Name;
                if (kolon != "Durum" && kolon != "Ilan") return;

                switch (e.Value.ToString())
                {
                    case "Onaylandı":
                    case "Müsait":
                        e.CellStyle.ForeColor = Ana; e.CellStyle.Font = KalinYazi; break;
                    case "Reddedildi":
                        e.CellStyle.ForeColor = Tehlike; e.CellStyle.Font = KalinYazi; break;
                    case "Beklemede":
                        e.CellStyle.ForeColor = Color.FromArgb(214, 137, 16); e.CellStyle.Font = KalinYazi; break;
                    case "Takas edildi":
                        e.CellStyle.ForeColor = Gri; e.CellStyle.Font = KalinYazi; break;
                }
            };
        }

        public static void IdGizle(DataGridView g)
        {
            if (g.Columns.Contains("Id")) g.Columns["Id"].Visible = false;
        }

        public static int SeciliId(DataGridView g)
        {
            if (g.CurrentRow == null) return -1;
            return System.Convert.ToInt32(g.CurrentRow.Cells["Id"].Value);
        }

        public static void Uyari(string mesaj)
        {
            MessageBox.Show(mesaj, "KitapDöngü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Bilgi(string mesaj)
        {
            MessageBox.Show(mesaj, "KitapDöngü", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Onay(string mesaj)
        {
            return MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}