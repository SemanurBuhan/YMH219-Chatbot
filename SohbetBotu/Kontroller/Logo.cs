using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class Logo : Control
    {
        public Logo()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Tema.MetinBirincil;
            Font = Tema.Yazi(13f, true);
            AccessibleRole = AccessibleRole.Graphic;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            AccessibleName = Text;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            int boyut = Tema.Olcekle(this, 32);
            RectangleF kutu = new RectangleF(1, (Height - boyut) / 2f, boyut, boyut);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(kutu, boyut * 0.28f))
            {
                using (LinearGradientBrush zemin = new LinearGradientBrush(kutu, Color.FromArgb(40, 16, 46), Color.FromArgb(14, 8, 16), LinearGradientMode.Vertical))
                {
                    g.FillPath(zemin, yol);
                }
                using (Pen kenar = new Pen(Color.FromArgb(70, 52, 78), 1f))
                {
                    g.DrawPath(kenar, yol);
                }
            }

            RectangleF sembol = new RectangleF(kutu.X + boyut * 0.1f, kutu.Y + boyut * 0.08f, boyut * 0.82f, boyut * 0.82f);
            OglakCiz(g, sembol, true);

            int yaziX = (int)kutu.Right + Tema.Olcekle(this, 10);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(yaziX, 0, Width - yaziX, Height), ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        public static void OglakCiz(Graphics g, RectangleF alan, bool parilti)
        {
            float olcek = Math.Min(alan.Width, alan.Height) / 100f;
            using (GraphicsPath yol = OglakYolu(alan.X, alan.Y, olcek))
            {
                if (parilti)
                {
                    float[] genislikler = { 2.6f, 2f, 1.5f };
                    int[] saydamliklar = { 20, 32, 46 };
                    for (int i = 0; i < genislikler.Length; i++)
                    {
                        using (Pen isik = new Pen(Color.FromArgb(saydamliklar[i], 170, 96, 236), 8.5f * olcek * genislikler[i]))
                        {
                            isik.StartCap = LineCap.Round;
                            isik.EndCap = LineCap.Round;
                            isik.LineJoin = LineJoin.Round;
                            g.DrawPath(isik, yol);
                        }
                    }
                }

                using (LinearGradientBrush renk = new LinearGradientBrush(alan, Color.FromArgb(232, 170, 255), Color.FromArgb(150, 72, 206), 70f))
                using (Pen kalem = new Pen(renk, 8.5f * olcek))
                {
                    kalem.StartCap = LineCap.Round;
                    kalem.EndCap = LineCap.Round;
                    kalem.LineJoin = LineJoin.Round;
                    g.DrawPath(kalem, yol);
                }
            }
        }

        private static GraphicsPath OglakYolu(float x, float y, float olcek)
        {
            Func<float, float, PointF> n = (px, py) => new PointF(x + px * olcek, y + py * olcek);
            GraphicsPath yol = new GraphicsPath();
            yol.AddBezier(n(14, 31), n(15, 24), n(20, 19), n(27, 21));
            yol.AddLine(n(27, 21), n(27, 82));
            yol.StartFigure();
            yol.AddBezier(n(27, 40), n(29, 27), n(36, 21), n(43, 21));
            yol.AddBezier(n(43, 21), n(51, 21), n(56, 28), n(56, 38));
            yol.AddLine(n(56, 38), n(56, 72));
            yol.AddBezier(n(56, 72), n(56, 58), n(69, 55), n(76, 60));
            yol.AddBezier(n(76, 60), n(84, 66), n(82, 80), n(71, 83));
            yol.AddBezier(n(71, 83), n(63, 85), n(57, 80), n(56, 74));
            yol.AddBezier(n(56, 74), n(56, 86), n(50, 93), n(38, 94));
            return yol;
        }
    }
}
