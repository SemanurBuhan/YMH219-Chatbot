using System;
using System.Drawing;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch (ArgumentException)
            {
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            PencereStili.KoyuUygula(Handle, Tema.Pencere, Tema.MetinIkincil, Tema.Ayirici);
        }
    }
}
