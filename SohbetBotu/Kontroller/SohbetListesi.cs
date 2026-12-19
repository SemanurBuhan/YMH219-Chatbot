using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using SohbetBotu.Arayuz;
using SohbetBotu.Modeller;

namespace SohbetBotu.Kontroller
{
    public class SohbetListesi : Control
    {
        private const int SatirYuksekligi = 84;
        private const int SatirAraligi = 10;
        private const int SutunBosluk = 16;
        private static readonly CultureInfo Kultur = CultureInfo.GetCultureInfo("tr-TR");
        private readonly List<KayitliSohbet> ogeler = new List<KayitliSohbet>();
        private int kaydirma;
        private int uzerindeSatir = -1;
        private int uzerindeIkon;
        private int odakSatir = -1;
        private bool tutamacSurukleniyor;
        private bool tutamacUzerinde;
        private int surukBaslangicY;
        private int surukBaslangicKaydirma;
        private string bosYazisi = "";

        public event EventHandler<KayitliSohbet> SohbetAcildi;
        public event EventHandler<KayitliSohbet> DisaAktarIstendi;
        public event EventHandler<KayitliSohbet> SilIstendi;

        public SohbetListesi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            ForeColor = Tema.MetinBirincil;
            TabStop = true;
            AccessibleRole = AccessibleRole.List;
            AccessibleName = "Kayıtlı sohbetler";
        }

        [System.ComponentModel.DefaultValue("")]
        public string BosYazisi
        {
            get { return bosYazisi; }
            set
            {
                bosYazisi = value ?? "";
                Invalidate();
            }
        }

        public int Sayi
        {
            get { return ogeler.Count; }
        }

        public void Doldur(IEnumerable<KayitliSohbet> liste)
        {
            ogeler.Clear();
            ogeler.AddRange(liste);
            uzerindeSatir = -1;
            uzerindeIkon = 0;
            odakSatir = Math.Min(odakSatir, ogeler.Count - 1);
            kaydirma = Math.Max(0, Math.Min(kaydirma, EnFazlaKaydirma()));
            Invalidate();
        }

        private int Adim
        {
            get { return Tema.Olcekle(this, SatirYuksekligi + SatirAraligi); }
        }

        private int Gutter
        {
            get { return Tema.Olcekle(this, 14); }
        }

        private int IcerikYuksekligi
        {
            get { return ogeler.Count == 0 ? 0 : ogeler.Count * Adim - Tema.Olcekle(this, SatirAraligi); }
        }

        private int EnFazlaKaydirma()
        {
            return Math.Max(0, IcerikYuksekligi - Height);
        }

        private Rectangle SatirAlani(int sira)
        {
            return new Rectangle(0, sira * Adim - kaydirma, Math.Max(0, Width - Gutter), Tema.Olcekle(this, SatirYuksekligi));
        }

        private Rectangle IkonAlani(Rectangle satir, int ikon)
        {
            int boyut = Tema.Olcekle(this, 34);
            int sagdan = Tema.Olcekle(this, 14) + (ikon == 2 ? 0 : boyut + Tema.Olcekle(this, 6));
            return new Rectangle(satir.Right - sagdan - boyut, satir.Top + (satir.Height - boyut) / 2, boyut, boyut);
        }

        private bool Bul(Point nokta, out int sira, out int ikon)
        {
            sira = -1;
            ikon = 0;
            if (nokta.X >= Width - Gutter)
            {
                return false;
            }
            int aday = (nokta.Y + kaydirma) / Adim;
            if (nokta.Y + kaydirma < 0 || aday < 0 || aday >= ogeler.Count)
            {
                return false;
            }
            Rectangle satir = SatirAlani(aday);
            if (!satir.Contains(nokta))
            {
                return false;
            }
            sira = aday;
            if (IkonAlani(satir, 1).Contains(nokta))
            {
                ikon = 1;
            }
            else if (IkonAlani(satir, 2).Contains(nokta))
            {
                ikon = 2;
            }
            return true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            if (ogeler.Count == 0)
            {
                Rectangle alan = new Rectangle(0, Tema.Olcekle(this, 24), Width, Tema.Olcekle(this, 60));
                TextRenderer.DrawText(g, bosYazisi, Tema.Yazi(10f), alan, Tema.MetinSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                return;
            }

            for (int i = Math.Max(0, kaydirma / Adim); i < ogeler.Count; i++)
            {
                Rectangle satir = SatirAlani(i);
                if (satir.Top > Height)
                {
                    break;
                }
                if (satir.Bottom >= 0)
                {
                    SatirCiz(g, i, satir);
                }
            }
            KaydirmaCubugunuCiz(g);
        }

        private void SatirCiz(Graphics g, int sira, Rectangle satir)
        {
            KayitliSohbet sohbet = ogeler[sira];
            bool uzerinde = sira == uzerindeSatir;
            int bosluk = Tema.Olcekle(this, SutunBosluk);
            RectangleF alan = new RectangleF(satir.X + 0.5f, satir.Y + 0.5f, satir.Width - 1.5f, satir.Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 14)))
            {
                Color zemin = uzerinde ? Tema.Karistir(Tema.Kart, Color.White, 0.035f) : Tema.Kart;
                using (SolidBrush firca = new SolidBrush(zemin))
                {
                    g.FillPath(firca, yol);
                }
                Color kenar = uzerinde ? Tema.Karistir(Tema.KartKenar, Tema.Mor, 0.35f) : Tema.KartKenar;
                using (Pen kalem = new Pen(kenar, 1f))
                {
                    g.DrawPath(kalem, yol);
                }
                if (sira == odakSatir && Focused && ShowFocusCues)
                {
                    using (Pen kalem = new Pen(Tema.MorAcik, 2f))
                    {
                        g.DrawPath(kalem, yol);
                    }
                }
            }

            int cap = Tema.Olcekle(this, 38);
            RectangleF daire = new RectangleF(satir.X + bosluk, satir.Y + (satir.Height - cap) / 2f, cap, cap);
            using (SolidBrush firca = new SolidBrush(Tema.IkonDairesi))
            {
                g.FillEllipse(firca, daire);
            }
            Tema.IkonCiz(g, "\uE8BD", 11f, Tema.MetinIkincil, Rectangle.Round(daire));

            int metinX = (int)daire.Right + Tema.Olcekle(this, 14);
            int metinSag = IkonAlani(satir, 1).Left - Tema.Olcekle(this, 12);
            int genislik = Math.Max(0, metinSag - metinX);
            Font baslikYazisi = Tema.Yazi(10.5f, true);
            Font kucuk = Tema.Yazi(9f);
            int baslikH = TextRenderer.MeasureText(g, "Ag", baslikYazisi).Height;
            int kucukH = TextRenderer.MeasureText(g, "Ag", kucuk).Height;
            int blok = baslikH + kucukH * 2 + Tema.Olcekle(this, 6);
            int y = satir.Y + (satir.Height - blok) / 2;
            TextFormatFlags bicim = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, sohbet.Baslik, baslikYazisi, new Rectangle(metinX, y, genislik, baslikH), Tema.MetinBirincil, bicim);
            y += baslikH + Tema.Olcekle(this, 2);
            TextRenderer.DrawText(g, sohbet.OnIzleme(), kucuk, new Rectangle(metinX, y, genislik, kucukH), Tema.MetinIkincil, bicim);
            y += kucukH + Tema.Olcekle(this, 2);
            TextRenderer.DrawText(g, BilgiYazisi(sohbet), Tema.Yazi(8.5f), new Rectangle(metinX, y, genislik, kucukH), Tema.MetinSoluk, bicim);

            IkonCiz(g, IkonAlani(satir, 1), "\uE898", uzerinde && uzerindeIkon == 1, false);
            IkonCiz(g, IkonAlani(satir, 2), "\uE74D", uzerinde && uzerindeIkon == 2, true);
        }

        private static string BilgiYazisi(KayitliSohbet sohbet)
        {
            string yazi = sohbet.Mesajlar.Count + " mesaj  ·  " + sohbet.Guncelleme.ToString("d MMM HH:mm", Kultur);
            if (!string.IsNullOrWhiteSpace(sohbet.RolAdi))
            {
                yazi = sohbet.RolAdi + "  ·  " + yazi;
            }
            return yazi;
        }

        private void IkonCiz(Graphics g, Rectangle alan, string ikon, bool vurgulu, bool tehlike)
        {
            if (vurgulu)
            {
                Color dolgu = tehlike ? Color.FromArgb(70, Tema.Tehlike) : Color.FromArgb(60, Tema.Mor);
                using (SolidBrush firca = new SolidBrush(dolgu))
                {
                    g.FillEllipse(firca, alan);
                }
            }
            Color renk = vurgulu ? (tehlike ? Tema.Tehlike : Tema.MorAcik) : Tema.MetinSoluk;
            Tema.IkonCiz(g, ikon, 10f, renk, alan);
        }

        private Rectangle TutamacAlani()
        {
            int icerik = IcerikYuksekligi;
            if (icerik <= Height || Height <= 0)
            {
                return Rectangle.Empty;
            }
            int genislik = Tema.Olcekle(this, tutamacUzerinde || tutamacSurukleniyor ? 8 : 5);
            int boy = Math.Max(Tema.Olcekle(this, 40), Height * Height / icerik);
            int y = (int)((Height - boy) * (kaydirma / (float)EnFazlaKaydirma()));
            return new Rectangle(Width - genislik - Tema.Olcekle(this, 3), y, genislik, boy);
        }

        private void KaydirmaCubugunuCiz(Graphics g)
        {
            Rectangle tutamac = TutamacAlani();
            if (tutamac.IsEmpty)
            {
                return;
            }
            Color renk = tutamacUzerinde || tutamacSurukleniyor ? Color.FromArgb(150, 132, 118, 140) : Color.FromArgb(90, 132, 118, 140);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(tutamac, tutamac.Width / 2f))
            using (SolidBrush firca = new SolidBrush(renk))
            {
                g.FillPath(firca, yol);
            }
        }

        private void Kaydir(int miktar)
        {
            int yeni = Math.Max(0, Math.Min(EnFazlaKaydirma(), kaydirma + miktar));
            if (yeni != kaydirma)
            {
                kaydirma = yeni;
                Invalidate();
            }
        }

        private void OdagiGorunurYap()
        {
            if (odakSatir < 0)
            {
                return;
            }
            Rectangle satir = SatirAlani(odakSatir);
            if (satir.Top < 0)
            {
                Kaydir(satir.Top);
            }
            else if (satir.Bottom > Height)
            {
                Kaydir(satir.Bottom - Height);
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Kaydir(-e.Delta / 120 * Tema.Olcekle(this, 60));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            Rectangle tutamac = TutamacAlani();
            if (e.Button == MouseButtons.Left && !tutamac.IsEmpty && e.X >= Width - Gutter)
            {
                if (e.Y >= tutamac.Top && e.Y <= tutamac.Bottom)
                {
                    tutamacSurukleniyor = true;
                    surukBaslangicY = e.Y;
                    surukBaslangicKaydirma = kaydirma;
                }
                else
                {
                    Kaydir(e.Y < tutamac.Top ? -Height : Height);
                }
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (tutamacSurukleniyor)
            {
                Rectangle tutamac = TutamacAlani();
                float oran = EnFazlaKaydirma() / (float)Math.Max(1, Height - tutamac.Height);
                kaydirma = Math.Max(0, Math.Min(EnFazlaKaydirma(), surukBaslangicKaydirma + (int)((e.Y - surukBaslangicY) * oran)));
                Invalidate();
                return;
            }

            bool yeniTutamac = !TutamacAlani().IsEmpty && e.X >= Width - Gutter;
            int sira;
            int ikon;
            bool uzerinde = Bul(e.Location, out sira, out ikon);
            if (yeniTutamac != tutamacUzerinde || sira != uzerindeSatir || ikon != uzerindeIkon)
            {
                tutamacUzerinde = yeniTutamac;
                uzerindeSatir = uzerinde ? sira : -1;
                uzerindeIkon = ikon;
                Cursor = uzerinde ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (uzerindeSatir != -1 || uzerindeIkon != 0 || tutamacUzerinde)
            {
                uzerindeSatir = -1;
                uzerindeIkon = 0;
                tutamacUzerinde = false;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (tutamacSurukleniyor)
            {
                tutamacSurukleniyor = false;
                Invalidate();
                return;
            }
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            int sira;
            int ikon;
            if (!Bul(e.Location, out sira, out ikon))
            {
                return;
            }
            odakSatir = sira;
            Islem(ogeler[sira], ikon);
        }

        private void Islem(KayitliSohbet sohbet, int ikon)
        {
            EventHandler<KayitliSohbet> olay = ikon == 1 ? DisaAktarIstendi : ikon == 2 ? SilIstendi : SohbetAcildi;
            if (olay != null)
            {
                olay(this, sohbet);
            }
        }

        protected override bool IsInputKey(Keys tus)
        {
            switch (tus)
            {
                case Keys.Up:
                case Keys.Down:
                case Keys.PageUp:
                case Keys.PageDown:
                case Keys.Home:
                case Keys.End:
                case Keys.Enter:
                case Keys.Delete:
                    return true;
                default:
                    return base.IsInputKey(tus);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (ogeler.Count == 0)
            {
                return;
            }
            int onceki = odakSatir;
            switch (e.KeyCode)
            {
                case Keys.Up:
                    odakSatir = Math.Max(0, odakSatir - 1);
                    break;
                case Keys.Down:
                    odakSatir = Math.Min(ogeler.Count - 1, odakSatir + 1);
                    break;
                case Keys.PageUp:
                    odakSatir = Math.Max(0, odakSatir - 4);
                    break;
                case Keys.PageDown:
                    odakSatir = Math.Min(ogeler.Count - 1, odakSatir + 4);
                    break;
                case Keys.Home:
                    odakSatir = 0;
                    break;
                case Keys.End:
                    odakSatir = ogeler.Count - 1;
                    break;
                case Keys.Enter:
                    if (odakSatir >= 0)
                    {
                        Islem(ogeler[odakSatir], 0);
                    }
                    return;
                case Keys.Delete:
                    if (odakSatir >= 0)
                    {
                        Islem(ogeler[odakSatir], 2);
                    }
                    return;
                default:
                    return;
            }
            if (odakSatir != onceki)
            {
                OdagiGorunurYap();
                Invalidate();
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            if (odakSatir < 0 && ogeler.Count > 0)
            {
                odakSatir = 0;
            }
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            kaydirma = Math.Max(0, Math.Min(kaydirma, EnFazlaKaydirma()));
        }
    }
}
