using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class Kure : Control
    {
        private static readonly Dictionary<int, Bitmap[]> onbellek = new Dictionary<int, Bitmap[]>();
        private readonly Timer zamanlayici = new Timer();
        private float evre;
        private bool dusunuyor;

        public Kure()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            AccessibleRole = AccessibleRole.Animation;
            AccessibleName = "Asistan küresi";
            zamanlayici.Interval = 40;
            zamanlayici.Tick += Zamanlayici_Tick;
        }

        [DefaultValue(false)]
        public bool Dusunuyor
        {
            get { return dusunuyor; }
            set
            {
                dusunuyor = value;
                Invalidate();
            }
        }

        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            evre += dusunuyor ? 0.18f : 0.05f;
            if (evre > Math.PI * 2)
            {
                evre -= (float)(Math.PI * 2);
            }
            Invalidate();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            zamanlayici.Enabled = Visible && !DesignMode;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            zamanlayici.Enabled = Visible && !DesignMode;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                zamanlayici.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            float isik = 0.5f + 0.5f * (float)Math.Sin(evre);
            float guc = dusunuyor ? 0.55f + isik * 0.45f : 0.45f + isik * 0.35f;
            Ciz(e.Graphics, ClientRectangle, guc);
        }

        public static void Ciz(Graphics g, Rectangle alan, float isik)
        {
            int boyut = Math.Min(alan.Width, alan.Height);
            if (boyut < 4)
            {
                return;
            }
            Bitmap[] katmanlar = Katmanlar(boyut);
            Rectangle hedef = new Rectangle(alan.X + (alan.Width - boyut) / 2, alan.Y + (alan.Height - boyut) / 2, boyut, boyut);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            SaydamCiz(g, katmanlar[0], hedef, 0.55f + 0.45f * isik);
            g.DrawImage(katmanlar[1], hedef);
            SaydamCiz(g, katmanlar[2], hedef, 0.7f + 0.3f * isik);
        }

        private static void SaydamCiz(Graphics g, Bitmap resim, Rectangle hedef, float saydamlik)
        {
            ColorMatrix matris = new ColorMatrix();
            matris.Matrix33 = Math.Max(0, Math.Min(1, saydamlik));
            using (ImageAttributes ozellik = new ImageAttributes())
            {
                ozellik.SetColorMatrix(matris);
                g.DrawImage(resim, hedef, 0, 0, resim.Width, resim.Height, GraphicsUnit.Pixel, ozellik);
            }
        }

        private static Bitmap[] Katmanlar(int boyut)
        {
            Bitmap[] katmanlar;
            if (!onbellek.TryGetValue(boyut, out katmanlar))
            {
                katmanlar = KatmanlariHesapla(boyut * 2);
                onbellek[boyut] = katmanlar;
            }
            return katmanlar;
        }

        private static Bitmap[] KatmanlariHesapla(int s)
        {
            int[] halo = new int[s * s];
            int[] govde = new int[s * s];
            int[] parlama = new int[s * s];
            float merkez = s / 2f;
            float r = s / 2f / 1.5f;

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    int i = y * s + x;
                    float nx = (x + 0.5f - merkez) / r;
                    float ny = (y + 0.5f - merkez) / r;
                    float d = (float)Math.Sqrt(nx * nx + ny * ny);

                    float isima = d >= 1 ? Sinirla(1 - (d - 1) / 0.48f) : 1;
                    halo[i] = Renk(isima * isima * 0.6f, 150, 90, 230);

                    if (d >= 1)
                    {
                        continue;
                    }

                    float m = (float)Math.Pow(Sinirla((d - 0.35f) / 0.65f), 1.8);
                    float rr = Karistir(22, 120, m);
                    float gg = Karistir(6, 52, m);
                    float bb = Karistir(46, 178, m);

                    float mavi = Sinirla((ny - 0.15f) / 0.85f) * (float)Math.Pow(Sinirla((d - 0.55f) / 0.45f), 1.5) * 0.85f;
                    rr = Karistir(rr, 96, mavi);
                    gg = Karistir(gg, 110, mavi);
                    bb = Karistir(bb, 255, mavi);

                    float sol = Sinirla((-nx - 0.3f) / 0.7f) * Sinirla((d - 0.7f) / 0.3f) * 0.6f;
                    rr = Karistir(rr, 226, sol);
                    gg = Karistir(gg, 140, sol);
                    bb = Karistir(bb, 232, sol);

                    float cizgi = Sinirla(1 - Math.Abs(d - 0.97f) / 0.04f) * 0.5f;
                    bool altta = ny > 0;
                    rr = Karistir(rr, altta ? 150 : 235, cizgi);
                    gg = Karistir(gg, altta ? 165 : 170, cizgi);
                    bb = Karistir(bb, altta ? 255 : 240, cizgi);

                    float kenar = Sinirla((1 - d) * r);
                    govde[i] = Renk(kenar, rr, gg, bb);

                    float hx = nx / 0.72f;
                    float hy = (ny + 0.52f) / 0.4f;
                    float hd = (float)Math.Sqrt(hx * hx + hy * hy);
                    float parlak = (float)Math.Pow(Sinirla(1 - hd), 1.1) * 0.9f * kenar;
                    parlama[i] = Renk(parlak, 238, 196, 244);
                }
            }

            return new[] { Resim(halo, s), Resim(govde, s), Resim(parlama, s) };
        }

        private static float Sinirla(float deger)
        {
            return Math.Max(0, Math.Min(1, deger));
        }

        private static float Karistir(float a, float b, float oran)
        {
            return a + (b - a) * oran;
        }

        private static int Renk(float alfa, float r, float g, float b)
        {
            int a = (int)Math.Round(Sinirla(alfa) * 255);
            return (a << 24) | ((int)r << 16) | ((int)g << 8) | (int)b;
        }

        private static Bitmap Resim(int[] pikseller, int s)
        {
            Bitmap resim = new Bitmap(s, s, PixelFormat.Format32bppArgb);
            BitmapData veri = resim.LockBits(new Rectangle(0, 0, s, s), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            for (int y = 0; y < s; y++)
            {
                Marshal.Copy(pikseller, y * s, veri.Scan0 + y * veri.Stride, s);
            }
            resim.UnlockBits(veri);
            return resim;
        }
    }
}
