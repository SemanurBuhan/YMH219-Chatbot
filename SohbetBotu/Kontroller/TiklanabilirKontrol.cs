using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public abstract class TiklanabilirKontrol : Control
    {
        private string onceki = "";

        protected TiklanabilirKontrol()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.StandardDoubleClick, false);
            BackColor = Color.Transparent;
            ForeColor = Tema.MetinBirincil;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        protected bool Uzerinde { get; private set; }
        protected bool Basili { get; private set; }

        protected bool OdakCizilsin
        {
            get { return Focused && ShowFocusCues; }
        }

        public void PerformClick()
        {
            if (Enabled && Visible)
            {
                OnClick(EventArgs.Empty);
            }
        }

        protected void OdakCiz(Graphics g, GraphicsPath yol)
        {
            if (!OdakCizilsin)
            {
                return;
            }
            using (Pen kalem = new Pen(Tema.MorAcik, 2f))
            {
                g.DrawPath(kalem, yol);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            Uzerinde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Uzerinde = false;
            Basili = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Basili = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            Basili = false;
            Invalidate();
        }

        protected override bool IsInputKey(Keys tus)
        {
            return tus == Keys.Enter || tus == Keys.Space || base.IsInputKey(tus);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                PerformClick();
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (string.IsNullOrEmpty(AccessibleName) || AccessibleName == onceki)
            {
                AccessibleName = Text;
            }
            onceki = Text;
            Invalidate();
        }

        protected Color Soluklastir(Color renk)
        {
            return Enabled ? renk : Color.FromArgb(Math.Min(renk.A, (int)(renk.A * 0.45f)), renk);
        }
    }
}
