using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class KoyuButon : TiklanabilirKontrol
    {
        private string ikon = "";
        private bool ikonSagda;
        private float ikonBoyutu = 10f;
        private Color dolgu = Color.Transparent;
        private Color uzerindeDolgu = Color.Empty;
        private Color kenar = Color.Empty;
        private Color ikonRengi = Color.Empty;
        private int yaricap = -1;
        private bool solaYasla;
        private int icBosluk = 14;

        [DefaultValue("")]
        public string Ikon
        {
            get { return ikon; }
            set
            {
                ikon = value ?? "";
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool IkonSagda
        {
            get { return ikonSagda; }
            set
            {
                ikonSagda = value;
                Invalidate();
            }
        }

        [DefaultValue(10f)]
        public float IkonBoyutu
        {
            get { return ikonBoyutu; }
            set
            {
                ikonBoyutu = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "Transparent")]
        public Color Dolgu
        {
            get { return dolgu; }
            set
            {
                dolgu = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "")]
        public Color UzerindeDolgu
        {
            get { return uzerindeDolgu; }
            set
            {
                uzerindeDolgu = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "")]
        public Color Kenar
        {
            get { return kenar; }
            set
            {
                kenar = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "")]
        public Color IkonRengi
        {
            get { return ikonRengi; }
            set
            {
                ikonRengi = value;
                Invalidate();
            }
        }

        [DefaultValue(-1)]
        public int Yaricap
        {
            get { return yaricap; }
            set
            {
                yaricap = value;
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool SolaYasla
        {
            get { return solaYasla; }
            set
            {
                solaYasla = value;
                Invalidate();
            }
        }

        [DefaultValue(14)]
        public int IcBosluk
        {
            get { return icBosluk; }
            set
            {
                icBosluk = value;
                Invalidate();
            }
        }

        public int IstenenGenislik()
        {
            int yazi = string.IsNullOrEmpty(Text) ? 0 : TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
            int ikonGenislik = string.IsNullOrEmpty(ikon) ? 0 : (int)Math.Ceiling(ikonBoyutu * DeviceDpi / 72f);
            int bosluk = yazi > 0 && ikonGenislik > 0 ? Tema.Olcekle(this, 8) : 0;
            return yazi + ikonGenislik + bosluk + Tema.Olcekle(this, icBosluk) * 2;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float r = yaricap < 0 ? alan.Height / 2f : Tema.Olcekle(this, yaricap);

            Color zemin = dolgu;
            if (Enabled && Basili)
            {
                zemin = Tema.Karistir(UzerindeRengi(), Color.Black, 0.25f);
            }
            else if (Enabled && Uzerinde)
            {
                zemin = UzerindeRengi();
            }

            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, r))
            {
                if (zemin.A > 0)
                {
                    using (SolidBrush firca = new SolidBrush(Soluklastir(zemin)))
                    {
                        g.FillPath(firca, yol);
                    }
                }
                if (!kenar.IsEmpty && kenar.A > 0)
                {
                    using (Pen kalem = new Pen(Soluklastir(Uzerinde && Enabled ? Tema.Karistir(kenar, Color.White, 0.12f) : kenar), 1f))
                    {
                        g.DrawPath(kalem, yol);
                    }
                }
                OdakCiz(g, yol);
            }

            IcerigiCiz(g);
        }

        private Color UzerindeRengi()
        {
            if (!uzerindeDolgu.IsEmpty)
            {
                return uzerindeDolgu;
            }
            if (dolgu.A == 0)
            {
                return Tema.Uzerinde;
            }
            return Tema.Karistir(dolgu, Color.White, 0.08f);
        }

        private void IcerigiCiz(Graphics g)
        {
            TextFormatFlags bicim = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
            Size yaziBoyutu = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(g, Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int ikonGenislik = string.IsNullOrEmpty(ikon) ? 0 : (int)Math.Ceiling(ikonBoyutu * DeviceDpi / 72f);
            int bosluk = yaziBoyutu.Width > 0 && ikonGenislik > 0 ? Tema.Olcekle(this, 8) : 0;
            int toplam = yaziBoyutu.Width + ikonGenislik + bosluk;
            int pay = Tema.Olcekle(this, icBosluk);
            int x = solaYasla ? pay : (Width - toplam) / 2;
            int enFazlaYazi = Math.Max(0, Width - pay * 2 - ikonGenislik - bosluk);
            int yaziGenislik = Math.Min(yaziBoyutu.Width, enFazlaYazi);

            Color yaziRengi = Soluklastir(ForeColor);
            Color ikonRenk = Soluklastir(ikonRengi.IsEmpty ? ForeColor : ikonRengi);

            if (ikonGenislik > 0 && !ikonSagda)
            {
                Tema.IkonCiz(g, ikon, ikonBoyutu, ikonRenk, new Rectangle(x, 0, ikonGenislik, Height));
                x += ikonGenislik + bosluk;
            }
            if (yaziGenislik > 0)
            {
                TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, yaziGenislik, Height), yaziRengi, bicim);
                x += yaziGenislik + bosluk;
            }
            if (ikonGenislik > 0 && ikonSagda)
            {
                Tema.IkonCiz(g, ikon, ikonBoyutu, ikonRenk, new Rectangle(x, 0, ikonGenislik, Height));
            }
        }
    }
}
