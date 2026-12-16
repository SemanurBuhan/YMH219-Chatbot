using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public enum BaglantiDurumu
    {
        Kontrol,
        Bagli,
        Kapali
    }

    public class DurumKarti : Control
    {
        private readonly KoyuButon btnIslem = new KoyuButon();
        private string ikon = "";
        private string aciklama = "";
        private BaglantiDurumu durum = BaglantiDurumu.Kontrol;

        public event EventHandler IslemTiklandi;

        public DurumKarti()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Tema.MetinBirincil;
            Font = Tema.Yazi(10f, true);

            btnIslem.Dolgu = Tema.YanKartButon;
            btnIslem.Yaricap = 8;
            btnIslem.Font = Tema.Yazi(9.5f);
            btnIslem.Text = "Yeniden bağlan";
            btnIslem.Click += (s, e) => IslemTiklandi?.Invoke(this, EventArgs.Empty);
            Controls.Add(btnIslem);
        }

        [DefaultValue("")]
        public string Ikon
        {
            get { return ikon; }
            set
            {
                ikon = value ?? "";
                Invalidate();
            }
        }

        [DefaultValue("")]
        public string Aciklama
        {
            get { return aciklama; }
            set
            {
                aciklama = value ?? "";
                Invalidate();
            }
        }

        [DefaultValue("Yeniden bağlan")]
        public string ButonYazisi
        {
            get { return btnIslem.Text; }
            set { btnIslem.Text = value; }
        }

        [DefaultValue(BaglantiDurumu.Kontrol)]
        public BaglantiDurumu Durum
        {
            get { return durum; }
            set
            {
                durum = value;
                btnIslem.Enabled = durum != BaglantiDurumu.Kontrol;
                Invalidate();
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            AccessibleName = Text;
            Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int pay = Tema.Olcekle(this, 12);
            int yukseklik = Tema.Olcekle(this, 34);
            btnIslem.SetBounds(pay, Height - pay - yukseklik, Width - pay * 2, yukseklik);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 14)))
            using (SolidBrush firca = new SolidBrush(Tema.YanKart))
            {
                g.FillPath(firca, yol);
            }

            int cap = Tema.Olcekle(this, 32);
            RectangleF daire = new RectangleF((Width - cap) / 2f, Tema.Olcekle(this, 16), cap, cap);
            using (Pen kalem = new Pen(Color.FromArgb(70, 64, 74), 1f))
            {
                g.DrawEllipse(kalem, daire);
            }
            Tema.IkonCiz(g, ikon, 10.5f, Tema.MetinIkincil, Rectangle.Round(daire));

            Color nokta = durum == BaglantiDurumu.Bagli ? Tema.Basari : durum == BaglantiDurumu.Kapali ? Tema.Tehlike : Tema.Uyari;
            float n = Tema.Olcekle(this, 9);
            using (SolidBrush firca = new SolidBrush(nokta))
            using (Pen cerceve = new Pen(Tema.YanKart, 2f))
            {
                RectangleF noktaAlani = new RectangleF(daire.Right - n + 1, daire.Bottom - n + 1, n, n);
                g.FillEllipse(firca, noktaAlani);
                g.DrawEllipse(cerceve, noktaAlani);
            }

            int baslikY = (int)daire.Bottom + Tema.Olcekle(this, 10);
            int baslikH = TextRenderer.MeasureText(g, "Ag", Font).Height;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, baslikY, Width, baslikH), ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            int aciklamaY = baslikY + baslikH + Tema.Olcekle(this, 4);
            int pay = Tema.Olcekle(this, 14);
            TextRenderer.DrawText(g, aciklama, Tema.Yazi(8.5f), new Rectangle(pay, aciklamaY, Width - pay * 2, btnIslem.Top - aciklamaY - Tema.Olcekle(this, 6)),
                Tema.MetinSoluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }
}
