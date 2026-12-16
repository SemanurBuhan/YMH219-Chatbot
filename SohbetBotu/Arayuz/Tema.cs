using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SohbetBotu.Arayuz
{
    public static class Tema
    {
        public static readonly Color Pencere = Color.FromArgb(0, 0, 0);
        public static readonly Color Secili = Color.FromArgb(46, 41, 48);
        public static readonly Color Uzerinde = Color.FromArgb(24, 21, 26);
        public static readonly Color NavSecili = Color.FromArgb(32, 29, 35);
        public static readonly Color Ayirici = Color.FromArgb(31, 28, 33);
        public static readonly Color YanKart = Color.FromArgb(28, 26, 30);
        public static readonly Color YanKartButon = Color.FromArgb(45, 41, 48);

        public static readonly Color AnaKoyu = Color.FromArgb(12, 7, 13);
        public static readonly Color AnaOrta = Color.FromArgb(30, 11, 34);
        public static readonly Color AnaIsik = Color.FromArgb(78, 48, 86);

        public static readonly Color Hap = Color.FromArgb(11, 8, 12);
        public static readonly Color HapKenar = Color.FromArgb(42, 34, 44);
        public static readonly Color Giris = Color.FromArgb(27, 19, 29);
        public static readonly Color GirisKenar = Color.FromArgb(58, 46, 62);
        public static readonly Color GirisKenarAcik = Color.FromArgb(104, 84, 110);
        public static readonly Color Kart = Color.FromArgb(14, 10, 15);
        public static readonly Color KartKenar = Color.FromArgb(36, 29, 38);
        public static readonly Color IkonDairesi = Color.FromArgb(38, 34, 40);
        public static readonly Color KucukHap = Color.FromArgb(50, 46, 52);
        public static readonly Color Mikrofon = Color.FromArgb(44, 44, 47);

        public static readonly Color Mor = Color.FromArgb(184, 111, 219);
        public static readonly Color MorAcik = Color.FromArgb(206, 146, 236);
        public static readonly Color MorKoyu = Color.FromArgb(150, 72, 206);
        public static readonly Color Yildiz = Color.FromArgb(190, 120, 232);

        public static readonly Color MetinBirincil = Color.FromArgb(245, 243, 247);
        public static readonly Color MetinIkincil = Color.FromArgb(178, 172, 182);
        public static readonly Color MetinSoluk = Color.FromArgb(132, 126, 136);

        public static readonly Color Basari = Color.FromArgb(74, 222, 128);
        public static readonly Color Uyari = Color.FromArgb(251, 191, 36);
        public static readonly Color Tehlike = Color.FromArgb(248, 113, 113);

        private static readonly Dictionary<string, Font> yazilar = new Dictionary<string, Font>();
        private static string ikonAilesi;
        private static string baslikAilesi;
        private static string kodAilesi;

        public static string IkonAilesi
        {
            get
            {
                if (ikonAilesi == null)
                {
                    ikonAilesi = IlkYukluAile("Segoe Fluent Icons", "Segoe MDL2 Assets");
                }
                return ikonAilesi;
            }
        }

        public static string BaslikAilesi
        {
            get
            {
                if (baslikAilesi == null)
                {
                    baslikAilesi = IlkYukluAile("Segoe UI Variable Display", "Segoe UI");
                }
                return baslikAilesi;
            }
        }

        public static string KodAilesi
        {
            get
            {
                if (kodAilesi == null)
                {
                    kodAilesi = IlkYukluAile("Cascadia Mono", "Consolas");
                }
                return kodAilesi;
            }
        }

        private static string IlkYukluAile(string istenen, string yedek)
        {
            using (InstalledFontCollection yukluFontlar = new InstalledFontCollection())
            {
                return yukluFontlar.Families.Any(f => f.Name == istenen) ? istenen : yedek;
            }
        }

        public static Font Yazi(float boyut, bool kalin = false)
        {
            return YaziAl(kalin ? "Segoe UI Semibold" : "Segoe UI", boyut, FontStyle.Regular);
        }

        public static Font BaslikYazisi(float boyut)
        {
            return YaziAl(BaslikAilesi, boyut, FontStyle.Regular);
        }

        public static Font KodYazisi(float boyut)
        {
            return YaziAl(KodAilesi, boyut, FontStyle.Regular);
        }

        public static Font IkonFontu(float boyut)
        {
            return YaziAl(IkonAilesi, boyut, FontStyle.Regular);
        }

        private static Font YaziAl(string aile, float boyut, FontStyle stil)
        {
            string anahtar = aile + "|" + boyut + "|" + stil;
            Font yazi;
            if (!yazilar.TryGetValue(anahtar, out yazi))
            {
                yazi = new Font(aile, boyut, stil);
                yazilar[anahtar] = yazi;
            }
            return yazi;
        }

        public static int Olcekle(Control kontrol, int piksel)
        {
            return (int)Math.Round(piksel * kontrol.DeviceDpi / 96f);
        }

        public static void Yumusat(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }

        public static GraphicsPath YuvarlakDikdortgen(RectangleF alan, float yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            float cap = Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height));
            if (cap <= 0)
            {
                yol.AddRectangle(alan);
                return yol;
            }

            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static GraphicsPath YildizYolu(PointF merkez, float yaricap)
        {
            float ic = yaricap * 0.16f;
            GraphicsPath yol = new GraphicsPath();
            PointF ust = new PointF(merkez.X, merkez.Y - yaricap);
            PointF sag = new PointF(merkez.X + yaricap, merkez.Y);
            PointF alt = new PointF(merkez.X, merkez.Y + yaricap);
            PointF sol = new PointF(merkez.X - yaricap, merkez.Y);
            yol.AddBezier(ust, new PointF(merkez.X + ic, merkez.Y - ic), new PointF(merkez.X + ic, merkez.Y - ic), sag);
            yol.AddBezier(sag, new PointF(merkez.X + ic, merkez.Y + ic), new PointF(merkez.X + ic, merkez.Y + ic), alt);
            yol.AddBezier(alt, new PointF(merkez.X - ic, merkez.Y + ic), new PointF(merkez.X - ic, merkez.Y + ic), sol);
            yol.AddBezier(sol, new PointF(merkez.X - ic, merkez.Y - ic), new PointF(merkez.X - ic, merkez.Y - ic), ust);
            yol.CloseFigure();
            return yol;
        }

        public static Color Karistir(Color a, Color b, float oran)
        {
            oran = Math.Max(0, Math.Min(1, oran));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * oran),
                (int)(a.R + (b.R - a.R) * oran),
                (int)(a.G + (b.G - a.G) * oran),
                (int)(a.B + (b.B - a.B) * oran));
        }

        public static void IkonCiz(Graphics g, string ikon, float boyut, Color renk, Rectangle alan)
        {
            if (string.IsNullOrEmpty(ikon))
            {
                return;
            }
            TextRenderer.DrawText(g, ikon, IkonFontu(boyut), alan, renk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr pencere, string uygulamaAdi, string kimlikListesi);

        public static void KoyuKaydirmaCubugu(Control kontrol)
        {
            try
            {
                SetWindowTheme(kontrol.Handle, "DarkMode_Explorer", null);
            }
            catch (DllNotFoundException)
            {
            }
            catch (EntryPointNotFoundException)
            {
            }
        }
    }
}
