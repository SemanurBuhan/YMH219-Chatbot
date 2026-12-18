using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class GirisAlani : Control
    {
        private readonly YaziKutusu kutu = new YaziKutusu();
        private bool hatali;

        public GirisAlani()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.IBeam;
            kutu.Font = Tema.Yazi(10f);
            kutu.GotFocus += (s, e) => Invalidate();
            kutu.LostFocus += (s, e) => Invalidate();
            kutu.TextChanged += (s, e) =>
            {
                Hatali = false;
                OnTextChanged(EventArgs.Empty);
            };
            Controls.Add(kutu);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Metin
        {
            get { return kutu.Text; }
            set { kutu.Text = value ?? ""; }
        }

        [DefaultValue("")]
        public string Ipucu
        {
            get { return kutu.Ipucu; }
            set { kutu.Ipucu = value; }
        }

        [DefaultValue(false)]
        public bool CokSatirli
        {
            get { return kutu.Multiline; }
            set
            {
                kutu.Multiline = value;
                kutu.AcceptsReturn = value;
                kutu.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
                PerformLayout();
            }
        }

        [DefaultValue(false)]
        public bool Hatali
        {
            get { return hatali; }
            set
            {
                hatali = value;
                Invalidate();
            }
        }

        public void Odaklan()
        {
            kutu.Focus();
            kutu.SelectAll();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Tema.KoyuKaydirmaCubugu(kutu);
        }

        [DefaultValue("")]
        public string Etiket
        {
            get { return kutu.AccessibleName ?? ""; }
            set { kutu.AccessibleName = value; }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            kutu.Focus();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int padX = Tema.Olcekle(this, 12);
            int padY = Tema.Olcekle(this, kutu.Multiline ? 10 : 0);
            if (kutu.Multiline)
            {
                kutu.SetBounds(padX, padY, Width - padX - Tema.Olcekle(this, 4), Height - padY * 2);
            }
            else
            {
                int yukseklik = kutu.PreferredHeight;
                kutu.SetBounds(padX, (Height - yukseklik) / 2, Width - padX * 2, yukseklik);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 10)))
            {
                using (SolidBrush firca = new SolidBrush(Tema.Giris))
                {
                    g.FillPath(firca, yol);
                }
                Color kenar = hatali ? Tema.Tehlike : kutu.Focused ? Tema.Mor : Tema.GirisKenar;
                using (Pen kalem = new Pen(kenar, kutu.Focused || hatali ? 1.5f : 1f))
                {
                    g.DrawPath(kalem, yol);
                }
            }
        }
    }
}
