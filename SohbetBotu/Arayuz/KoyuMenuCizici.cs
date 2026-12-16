using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SohbetBotu.Arayuz
{
    public class KoyuMenuCizici : ToolStripProfessionalRenderer
    {
        public KoyuMenuCizici() : base(new KoyuRenkler())
        {
            RoundedEdges = true;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected || !e.Item.Enabled)
            {
                return;
            }
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF alan = new RectangleF(4, 1, e.Item.Width - 8, e.Item.Height - 2);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, 6))
            using (SolidBrush firca = new SolidBrush(Tema.Secili))
            {
                e.Graphics.FillPath(firca, yol);
            }
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int yukseklik = e.Item.Height / 2;
            RectangleF cubuk = new RectangleF(7, (e.Item.Height - yukseklik) / 2f, 3, yukseklik);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(cubuk, 1.5f))
            using (SolidBrush firca = new SolidBrush(Tema.Mor))
            {
                e.Graphics.FillPath(firca, yol);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (!e.Item.Enabled)
            {
                e.TextColor = Tema.MetinSoluk;
            }
            else if (e.Item is ToolStripMenuItem oge && oge.Checked)
            {
                e.TextColor = Tema.MorAcik;
            }
            else
            {
                e.TextColor = Tema.MetinBirincil;
            }
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Tema.MetinIkincil;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen kalem = new Pen(Tema.HapKenar))
            {
                e.Graphics.DrawLine(kalem, 8, y, e.Item.Width - 8, y);
            }
        }

        private class KoyuRenkler : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Color.FromArgb(22, 18, 24);
            public override Color ImageMarginGradientBegin => Color.FromArgb(22, 18, 24);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(22, 18, 24);
            public override Color ImageMarginGradientEnd => Color.FromArgb(22, 18, 24);
            public override Color MenuBorder => Color.FromArgb(52, 44, 56);
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => Tema.Secili;
            public override Color SeparatorDark => Tema.HapKenar;
            public override Color SeparatorLight => Color.FromArgb(22, 18, 24);
        }
    }
}
