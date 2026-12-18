using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SohbetBotu.Arayuz;

namespace SohbetBotu.Kontroller
{
    public class MesajKutusu : Control
    {
        private readonly YaziKutusu kutu = new YaziKutusu();
        private readonly KoyuButon btnEkle = new KoyuButon();
        private readonly KoyuButon btnRol = new KoyuButon();
        private readonly KoyuButon btnSecenekler = new KoyuButon();
        private readonly YuvarlakButon btnMikrofon = new YuvarlakButon();
        private readonly YuvarlakButon btnGonder = new YuvarlakButon();
        private bool mesgul;

        public event EventHandler GonderIstendi;
        public event EventHandler DurdurIstendi;
        public event EventHandler EkleTiklandi;
        public event EventHandler RolTiklandi;
        public event EventHandler SeceneklerTiklandi;
        public event EventHandler MikrofonTiklandi;

        public MesajKutusu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.IBeam;

            kutu.Multiline = true;
            kutu.AcceptsReturn = true;
            kutu.WordWrap = true;
            kutu.ScrollBars = ScrollBars.None;
            kutu.Font = Tema.Yazi(11f);
            kutu.Ipucu = "Bir şey sor...";
            kutu.AccessibleName = "Mesaj";
            kutu.TabIndex = 0;
            kutu.KeyDown += Kutu_KeyDown;
            kutu.GotFocus += (s, e) => Invalidate();
            kutu.LostFocus += (s, e) => Invalidate();

            AracButonu(btnEkle, "Ekle", "", 1);
            AracButonu(btnRol, "Rol", "", 2);
            AracButonu(btnSecenekler, "Seçenekler", "", 3);

            btnMikrofon.Ikon = "";
            btnMikrofon.Dolgu = Tema.Mikrofon;
            btnMikrofon.IkonBoyutu = 10.5f;
            btnMikrofon.AccessibleName = "Sesle yaz";
            btnMikrofon.TabIndex = 4;

            btnGonder.Ikon = "";
            btnGonder.Dolgu = Tema.MorAcik;
            btnGonder.Dolgu2 = Tema.MorKoyu;
            btnGonder.IkonRengi = Color.White;
            btnGonder.IkonBoyutu = 10.5f;
            btnGonder.AccessibleName = "Gönder";
            btnGonder.TabIndex = 5;

            btnEkle.Click += (s, e) => EkleTiklandi?.Invoke(this, EventArgs.Empty);
            btnRol.Click += (s, e) => RolTiklandi?.Invoke(this, EventArgs.Empty);
            btnSecenekler.Click += (s, e) => SeceneklerTiklandi?.Invoke(this, EventArgs.Empty);
            btnMikrofon.Click += (s, e) => MikrofonTiklandi?.Invoke(this, EventArgs.Empty);
            btnGonder.Click += BtnGonder_Click;

            Controls.Add(kutu);
            Controls.Add(btnEkle);
            Controls.Add(btnRol);
            Controls.Add(btnSecenekler);
            Controls.Add(btnMikrofon);
            Controls.Add(btnGonder);
        }

        private void AracButonu(KoyuButon buton, string yazi, string ikon, int sira)
        {
            buton.Text = yazi;
            buton.Ikon = ikon;
            buton.IkonBoyutu = 10.5f;
            buton.Font = Tema.Yazi(9.5f);
            buton.ForeColor = Tema.MetinIkincil;
            buton.Yaricap = 8;
            buton.IcBosluk = 8;
            buton.TabIndex = sira;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Metin
        {
            get { return kutu.Text; }
            set
            {
                kutu.Text = value ?? "";
                kutu.SelectionStart = kutu.TextLength;
            }
        }

        [DefaultValue("Bir şey sor...")]
        public string Ipucu
        {
            get { return kutu.Ipucu; }
            set { kutu.Ipucu = value; }
        }

        [DefaultValue("Rol")]
        public string RolYazisi
        {
            get { return btnRol.Text; }
            set
            {
                btnRol.Text = string.IsNullOrWhiteSpace(value) ? "Rol" : value;
                PerformLayout();
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool Mesgul
        {
            get { return mesgul; }
            set
            {
                mesgul = value;
                btnGonder.Ikon = mesgul ? "" : "";
                btnGonder.AccessibleName = mesgul ? "Yanıtı durdur" : "Gönder";
            }
        }

        public void IpuclariniAyarla(ToolTip ipucu)
        {
            ipucu.SetToolTip(btnEkle, "Metin ya da kod dosyası ekle");
            ipucu.SetToolTip(btnRol, "Asistanın rolünü seç");
            ipucu.SetToolTip(btnSecenekler, "Yanıt seçenekleri");
            ipucu.SetToolTip(btnMikrofon, "Sesle yaz (Windows + H)");
            ipucu.SetToolTip(btnGonder, "Gönder (Enter) · Yeni satır: Shift + Enter");
        }

        public void Odaklan()
        {
            kutu.Focus();
            kutu.SelectionStart = kutu.TextLength;
        }

        public void MetneEkle(string eklenecek)
        {
            kutu.SelectedText = eklenecek;
            Odaklan();
        }

        private void BtnGonder_Click(object sender, EventArgs e)
        {
            if (mesgul)
            {
                DurdurIstendi?.Invoke(this, EventArgs.Empty);
            }
            else if (kutu.Text.Trim().Length > 0)
            {
                GonderIstendi?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Odaklan();
            }
        }

        private void Kutu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                if (!mesgul && kutu.Text.Trim().Length > 0)
                {
                    GonderIstendi?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Odaklan();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int pay = Tema.Olcekle(this, 16);
            int ustPay = Tema.Olcekle(this, 18);
            int yildizAlani = Tema.Olcekle(this, 46);
            int arac = Tema.Olcekle(this, 34);
            int altPay = Tema.Olcekle(this, 12);
            int aracY = Height - altPay - arac;

            kutu.SetBounds(yildizAlani, ustPay, Math.Max(10, Width - yildizAlani - pay), Math.Max(10, aracY - ustPay - Tema.Olcekle(this, 6)));

            int x = Tema.Olcekle(this, 10);
            foreach (KoyuButon buton in new[] { btnEkle, btnRol, btnSecenekler })
            {
                int genislik = buton.IstenenGenislik();
                buton.SetBounds(x, aracY, genislik, arac);
                x += genislik + Tema.Olcekle(this, 9);
            }

            btnGonder.SetBounds(Width - pay - arac, aracY, arac, arac);
            btnMikrofon.SetBounds(btnGonder.Left - Tema.Olcekle(this, 10) - arac, aracY, arac, arac);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 16)))
            {
                using (SolidBrush firca = new SolidBrush(Tema.Giris))
                {
                    g.FillPath(firca, yol);
                }
                Color ust = kutu.Focused ? Tema.Karistir(Tema.GirisKenarAcik, Tema.Mor, 0.45f) : Tema.GirisKenarAcik;
                using (LinearGradientBrush kenar = new LinearGradientBrush(alan, ust, Tema.GirisKenar, LinearGradientMode.Vertical))
                using (Pen kalem = new Pen(kenar, 1f))
                {
                    g.DrawPath(kalem, yol);
                }
            }

            float yildizR = Tema.Olcekle(this, 10);
            PointF merkez = new PointF(Tema.Olcekle(this, 26), Tema.Olcekle(this, 18) + kutu.Font.Height / 2f);
            using (GraphicsPath yildiz = Tema.YildizYolu(merkez, yildizR))
            using (LinearGradientBrush mor = new LinearGradientBrush(new RectangleF(merkez.X - yildizR, merkez.Y - yildizR, yildizR * 2, yildizR * 2),
                Color.FromArgb(222, 150, 255), Color.FromArgb(160, 82, 222), LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(mor, yildiz);
            }

            using (Pen ayirici = new Pen(Color.FromArgb(58, 51, 64), 1f))
            {
                int ortaY = btnEkle.Top + btnEkle.Height / 2;
                int yarim = Tema.Olcekle(this, 8);
                foreach (KoyuButon buton in new[] { btnEkle, btnRol })
                {
                    int ax = buton.Right + Tema.Olcekle(this, 4);
                    g.DrawLine(ayirici, ax, ortaY - yarim, ax, ortaY + yarim);
                }
            }
        }
    }
}
