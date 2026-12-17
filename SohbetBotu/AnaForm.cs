using System;
using System.Drawing;
using System.Windows.Forms;
using SohbetBotu.Arayuz;
using SohbetBotu.Kontroller;

namespace SohbetBotu
{
    public partial class AnaForm : Form
    {
        private const int IcerikGenisligi = 824;

        public AnaForm()
        {
            InitializeComponent();
            ArayuzuHazirla();
            pnlAna.Resize += (s, e) => YerlesimiGuncelle();
            YerlesimiGuncelle();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            PencereStili.KoyuUygula(Handle, Tema.Pencere, Tema.MetinIkincil, Tema.Ayirici);
        }

        private void ArayuzuHazirla()
        {
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch (ArgumentException)
            {
            }

            lblKarsilama.Font = Tema.BaslikYazisi(21f);
            mesajKutusu.IpuclariniAyarla(ipucu);
            ipucu.SetToolTip(btnDaralt, "Kenar çubuğunu daralt");
            ipucu.SetToolTip(btnModel, "Kullanılacak modeli seç");
            ipucu.SetToolTip(btnAyarlar, "Ollama adresi, sistem talimatı ve diğer ayarlar");
            ipucu.SetToolTip(btnDisaAktar, "Sohbeti dosyaya kaydet");
            ipucu.SetToolTip(cipKod, "Bir kod parçasını açıklatmak için başlangıç metni");
            ipucu.SetToolTip(cipFikir, "Fikir üretmek için başlangıç metni");
            ipucu.SetToolTip(cipPlan, "Plan hazırlatmak için başlangıç metni");

            cipKod.Click += (s, e) => BaslangicMetniYaz("Şu kodun ne yaptığını satır satır açıklar mısın?\n\n");
            cipFikir.Click += (s, e) => BaslangicMetniYaz("Şu konu hakkında bana 5 farklı fikir üretir misin: ");
            cipPlan.Click += (s, e) => BaslangicMetniYaz("Şu hedef için adım adım bir plan hazırlar mısın: ");
            btnYeniSohbet.Click += (s, e) => mesajKutusu.Odaklan();

            foreach (KoyuButon cip in new[] { cipKod, cipFikir, cipPlan })
            {
                cip.Width = cip.IstenenGenislik();
            }
            btnModel.Width = btnModel.IstenenGenislik();
        }

        private void BaslangicMetniYaz(string metin)
        {
            mesajKutusu.Metin = metin;
            mesajKutusu.Odaklan();
        }

        private void YerlesimiGuncelle()
        {
            int genislik = pnlAna.ClientSize.Width;
            int yukseklik = pnlAna.ClientSize.Height;
            int pay = Tema.Olcekle(this, 18);
            int icerik = Math.Min(Tema.Olcekle(this, IcerikGenisligi), genislik - Tema.Olcekle(this, 96));
            int x = (genislik - icerik) / 2;

            int kartY = yukseklik - pay - kartDers.Height;
            int kartAraligi = Tema.Olcekle(this, 12);
            int kartGenislik = (icerik - kartAraligi * 2) / 3;
            kartDers.SetBounds(x, kartY, kartGenislik, kartDers.Height);
            kartKod.SetBounds(x + kartGenislik + kartAraligi, kartY, kartGenislik, kartKod.Height);
            kartIngilizce.SetBounds(x + (kartGenislik + kartAraligi) * 2, kartY, icerik - (kartGenislik + kartAraligi) * 2, kartIngilizce.Height);

            int mesajY = kartY - Tema.Olcekle(this, 14) - mesajKutusu.Height;
            mesajKutusu.SetBounds(x, mesajY, icerik, mesajKutusu.Height);

            int cipY = mesajY - Tema.Olcekle(this, 10) - cipKod.Height;
            int cipX = x;
            foreach (KoyuButon cip in new[] { cipKod, cipFikir, cipPlan })
            {
                cip.Location = new Point(cipX, cipY);
                cipX += cip.Width + Tema.Olcekle(this, 8);
            }

            int ust = btnModel.Bottom;
            int bosluk = cipY - ust;
            int blok = kure.Height + lblKarsilama.Height;
            int kureY = ust + Math.Max(0, (bosluk - blok) / 2) - Tema.Olcekle(this, 6);
            kure.Location = new Point((genislik - kure.Width) / 2, kureY);
            lblKarsilama.SetBounds(0, kure.Bottom - Tema.Olcekle(this, 4), genislik, lblKarsilama.Height);
        }
    }
}
