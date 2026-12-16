using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class YuvarlakButon : TiklanabilirKontrol
    {
        private string ikon = "";
        private float ikonBoyutu = 11f;
        private Color dolgu = Color.Transparent;
        private Color dolgu2 = Color.Empty;
        private Color ikonRengi = Color.Empty;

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

        [DefaultValue(11f)]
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
        public Color Dolgu2
        {
            get { return dolgu2; }
            set
            {
                dolgu2 = value;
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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            int cap = System.Math.Min(Width, Height) - 1;
            RectangleF daire = new RectangleF((Width - cap) / 2f, (Height - cap) / 2f, cap, cap);

            Color ust = dolgu;
            Color alt = dolgu2.IsEmpty ? dolgu : dolgu2;
            if (dolgu.A == 0 && Enabled && (Uzerinde || Basili))
            {
                ust = alt = Basili ? Tema.Secili : Tema.Uzerinde;
            }
            else if (Enabled && Basili)
            {
                ust = Tema.Karistir(ust, Color.Black, 0.2f);
                alt = Tema.Karistir(alt, Color.Black, 0.2f);
            }
            else if (Enabled && Uzerinde)
            {
                ust = Tema.Karistir(ust, Color.White, 0.12f);
                alt = Tema.Karistir(alt, Color.White, 0.12f);
            }

            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddEllipse(daire);
                if (ust.A > 0)
                {
                    using (LinearGradientBrush firca = new LinearGradientBrush(daire, Soluklastir(ust), Soluklastir(alt), LinearGradientMode.Vertical))
                    {
                        g.FillPath(firca, yol);
                    }
                }
                OdakCiz(g, yol);
            }

            Color renk = Soluklastir(ikonRengi.IsEmpty ? ForeColor : ikonRengi);
            Tema.IkonCiz(g, ikon, ikonBoyutu, renk, ClientRectangle);
        }
    }
}
