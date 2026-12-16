using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class RolKarti : TiklanabilirKontrol
    {
        private string ikon = "";
        private string aciklama = "";
        private string hapYazisi = "";

        public RolKarti()
        {
            Font = Tema.Yazi(10f, true);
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

        [DefaultValue("")]
        public string Aciklama
        {
            get { return aciklama; }
            set
            {
                aciklama = value ?? "";
                AccessibleDescription = aciklama;
                Invalidate();
            }
        }

        [DefaultValue("")]
        public string HapYazisi
        {
            get { return hapYazisi; }
            set
            {
                hapYazisi = value ?? "";
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            int bosluk = Tema.Olcekle(this, 16);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 14)))
            {
                Color zemin = Uzerinde ? Tema.Karistir(Tema.Kart, Color.White, 0.035f) : Tema.Kart;
                using (SolidBrush firca = new SolidBrush(zemin))
                {
                    g.FillPath(firca, yol);
                }
                Color kenar = Uzerinde ? Tema.Karistir(Tema.KartKenar, Tema.Mor, 0.35f) : Tema.KartKenar;
                using (Pen kalem = new Pen(kenar, 1f))
                {
                    g.DrawPath(kalem, yol);
                }
                OdakCiz(g, yol);
            }

            int cap = Tema.Olcekle(this, 30);
            RectangleF daire = new RectangleF(bosluk, Tema.Olcekle(this, 14), cap, cap);
            using (SolidBrush firca = new SolidBrush(Tema.IkonDairesi))
            {
                g.FillEllipse(firca, daire);
            }
            Tema.IkonCiz(g, ikon, 10.5f, Tema.MetinIkincil, Rectangle.Round(daire));

            if (hapYazisi.Length > 0)
            {
                Font hapYazi = Tema.Yazi(8f);
                Size olcu = TextRenderer.MeasureText(g, hapYazisi, hapYazi, Size.Empty, TextFormatFlags.NoPadding);
                int hapYukseklik = Tema.Olcekle(this, 24);
                int hapGenislik = olcu.Width + Tema.Olcekle(this, 20);
                RectangleF hap = new RectangleF(Width - bosluk - hapGenislik, daire.Y + (cap - hapYukseklik) / 2f, hapGenislik, hapYukseklik);
                Color hapRengi = Uzerinde ? Tema.Karistir(Tema.KucukHap, Tema.Mor, 0.35f) : Tema.KucukHap;
                using (GraphicsPath hapYolu = Tema.YuvarlakDikdortgen(hap, hapYukseklik / 2f))
                using (SolidBrush firca = new SolidBrush(hapRengi))
                {
                    g.FillPath(firca, hapYolu);
                }
                TextRenderer.DrawText(g, hapYazisi, hapYazi, Rectangle.Round(hap), Tema.MetinBirincil,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }

            int baslikY = (int)daire.Bottom + Tema.Olcekle(this, 10);
            int baslikH = TextRenderer.MeasureText(g, "Ag", Font).Height;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(bosluk, baslikY, Width - bosluk * 2, baslikH), Tema.MetinBirincil,
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            int aciklamaY = baslikY + baslikH + Tema.Olcekle(this, 4);
            TextRenderer.DrawText(g, aciklama, Tema.Yazi(9f), new Rectangle(bosluk, aciklamaY, Width - bosluk * 2, Height - aciklamaY - Tema.Olcekle(this, 8)),
                Tema.MetinSoluk, TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }
}
