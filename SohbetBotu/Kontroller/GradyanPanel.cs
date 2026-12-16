using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class GradyanPanel : Panel
    {
        private Bitmap onbellek;
        private int yaricap = 18;

        public GradyanPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Tema.AnaKoyu;
        }

        [DefaultValue(18)]
        public int Yaricap
        {
            get { return yaricap; }
            set
            {
                yaricap = value;
                OnbellegiTemizle();
                Invalidate();
            }
        }

        protected override void OnSizeChanged(System.EventArgs e)
        {
            OnbellegiTemizle();
            base.OnSizeChanged(e);
        }

        private void OnbellegiTemizle()
        {
            if (onbellek != null)
            {
                onbellek.Dispose();
                onbellek = null;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0)
            {
                return;
            }
            if (onbellek == null)
            {
                onbellek = new Bitmap(Width, Height);
                using (Graphics g = Graphics.FromImage(onbellek))
                {
                    ArkaplaniCiz(g);
                }
            }
            e.Graphics.DrawImageUnscaled(onbellek, 0, 0);
        }

        private void ArkaplaniCiz(Graphics g)
        {
            Tema.Yumusat(g);
            Color dis = Parent != null ? Parent.BackColor : Tema.Pencere;
            g.Clear(dis);

            RectangleF alan = new RectangleF(0, 0, Width, Height);
            using (GraphicsPath sekil = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, yaricap)))
            {
                using (LinearGradientBrush taban = new LinearGradientBrush(alan, Tema.AnaOrta, Tema.AnaKoyu, 75f))
                {
                    Blend gecis = new Blend(3);
                    gecis.Positions = new[] { 0f, 0.45f, 1f };
                    gecis.Factors = new[] { 0f, 0.55f, 1f };
                    taban.Blend = gecis;
                    g.FillPath(taban, sekil);
                }

                GraphicsState durum = g.Save();
                g.SetClip(sekil, CombineMode.Intersect);
                IsikCiz(g, new PointF(Width * 0.98f, Height * 0.02f), Width * 0.62f, Height * 0.7f, Color.FromArgb(150, Tema.AnaIsik));
                IsikCiz(g, new PointF(Width * 0.5f, Height * 0.24f), Width * 0.42f, Height * 0.34f, Color.FromArgb(60, 70, 34, 80));
                g.Restore(durum);
            }
        }

        private static void IsikCiz(Graphics g, PointF merkez, float rx, float ry, Color renk)
        {
            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddEllipse(merkez.X - rx, merkez.Y - ry, rx * 2, ry * 2);
                using (PathGradientBrush firca = new PathGradientBrush(yol))
                {
                    firca.CenterPoint = merkez;
                    firca.CenterColor = renk;
                    firca.SurroundColors = new[] { Color.FromArgb(0, renk) };
                    Blend yumusak = new Blend(3);
                    yumusak.Positions = new[] { 0f, 0.5f, 1f };
                    yumusak.Factors = new[] { 0f, 0.35f, 1f };
                    firca.Blend = yumusak;
                    g.FillPath(firca, yol);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                OnbellegiTemizle();
            }
            base.Dispose(disposing);
        }
    }
}
