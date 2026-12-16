using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class YaziKutusu : TextBox
    {
        private const int CizimMesaji = 0x000F;
        private string ipucu = "";
        private Color ipucuRengi = Tema.MetinSoluk;

        public YaziKutusu()
        {
            BorderStyle = BorderStyle.None;
            BackColor = Tema.Giris;
            ForeColor = Tema.MetinBirincil;
        }

        [DefaultValue("")]
        public string Ipucu
        {
            get { return ipucu; }
            set
            {
                ipucu = value ?? "";
                AccessibleDescription = ipucu;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "132, 126, 136")]
        public Color IpucuRengi
        {
            get { return ipucuRengi; }
            set
            {
                ipucuRengi = value;
                Invalidate();
            }
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            base.OnTextChanged(e);
            if (TextLength <= 1)
            {
                Invalidate();
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == CizimMesaji && TextLength == 0 && ipucu.Length > 0)
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                {
                    Rectangle alan = new Rectangle(1, 0, ClientSize.Width - 2, ClientSize.Height);
                    TextRenderer.DrawText(g, ipucu, Font, alan, ipucuRengi, BackColor,
                        TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.TextBoxControl);
                }
            }
        }
    }
}
