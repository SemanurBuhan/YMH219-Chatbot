using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class NavOgesi : TiklanabilirKontrol
    {
        private string ikon = "";
        private bool secili;
        private bool sadeceIkon;

        public NavOgesi()
        {
            Font = Tema.Yazi(10.5f);
        }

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
        public bool Secili
        {
            get { return secili; }
            set
            {
                secili = value;
                AccessibleDescription = value ? "Seçili" : null;
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool SadeceIkon
        {
            get { return sadeceIkon; }
            set
            {
                sadeceIkon = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 8)))
            {
                Color zemin = Color.Transparent;
                if (secili)
                {
                    zemin = Tema.NavSecili;
                }
                else if (Basili)
                {
                    zemin = Tema.Karistir(Tema.Uzerinde, Color.White, 0.04f);
                }
                else if (Uzerinde)
                {
                    zemin = Tema.Uzerinde;
                }
                if (zemin.A > 0)
                {
                    using (SolidBrush firca = new SolidBrush(zemin))
                    {
                        g.FillPath(firca, yol);
                    }
                }
                OdakCiz(g, yol);
            }

            int ikonAlani = Tema.Olcekle(this, 40);
            Color renk = secili || Uzerinde ? Tema.MetinBirincil : Tema.Karistir(Tema.MetinBirincil, Tema.MetinIkincil, 0.35f);
            if (sadeceIkon)
            {
                Tema.IkonCiz(g, ikon, 11.5f, renk, ClientRectangle);
                return;
            }
            Tema.IkonCiz(g, ikon, 11.5f, renk, new Rectangle(0, 0, ikonAlani, Height));
            Rectangle yaziAlani = new Rectangle(ikonAlani, 0, Width - ikonAlani - Tema.Olcekle(this, 8), Height);
            TextRenderer.DrawText(g, Text, Font, yaziAlani, renk,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }
}
