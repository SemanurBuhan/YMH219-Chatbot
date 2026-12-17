using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SohbetBotu.Arayuz;
using SohbetBotu.Kontroller;
using SohbetBotu.Modeller;
using SohbetBotu.Servisler;

namespace SohbetBotu
{
    public partial class AnaForm : Form
    {
        private const int IcerikGenisligi = 824;
        private const string TercihEdilenModel = "gemma3:4b";
        private readonly ChatServisi servis = new ChatServisi();
        private List<OllamaModeli> modeller = new List<OllamaModeli>();
        private string aktifModel;
        private CancellationTokenSource istekIptali;
        private bool sohbetModu;

        public AnaForm()
        {
            InitializeComponent();
            ArayuzuHazirla();
            pnlAna.Resize += (s, e) => YerlesimiGuncelle();
            YerlesimiGuncelle();

            Shown += async (s, e) => await BaglantiyiKontrolEtAsync();
            FormClosed += (s, e) => istekIptali?.Cancel();
            kartDurum.IslemTiklandi += async (s, e) => await BaglantiyiKontrolEtAsync();
            mesajKutusu.GonderIstendi += async (s, e) => await GonderAsync(mesajKutusu.Metin);
            mesajKutusu.DurdurIstendi += (s, e) => istekIptali?.Cancel();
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
            btnYeniSohbet.Click += (s, e) => YeniSohbet();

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

        private async Task BaglantiyiKontrolEtAsync()
        {
            kartDurum.Durum = BaglantiDurumu.Kontrol;
            kartDurum.Text = "Ollama bağlantısı";
            kartDurum.Aciklama = "Kontrol ediliyor...";
            try
            {
                modeller = await servis.ModelleriGetirAsync(CancellationToken.None);
                if (modeller.Count == 0)
                {
                    aktifModel = null;
                    kartDurum.Durum = BaglantiDurumu.Kapali;
                    kartDurum.Text = "Model yok";
                    kartDurum.Aciklama = "Ollama açık ama model yok. PowerShell'de: ollama pull " + TercihEdilenModel;
                    kartDurum.ButonYazisi = "Yeniden dene";
                }
                else
                {
                    OllamaModeli secilen = modeller.FirstOrDefault(m => m.Ad == aktifModel) ??
                        modeller.FirstOrDefault(m => m.Ad == TercihEdilenModel) ?? modeller[0];
                    aktifModel = secilen.Ad;
                    kartDurum.Durum = BaglantiDurumu.Bagli;
                    kartDurum.Text = "Ollama bağlı";
                    kartDurum.Aciklama = modeller.Count + " model yüklü · yerel ve ücretsiz";
                    kartDurum.ButonYazisi = "Yenile";
                }
            }
            catch (SohbetHatasi)
            {
                kartDurum.Durum = BaglantiDurumu.Kapali;
                kartDurum.Text = "Ollama kapalı";
                kartDurum.Aciklama = "Ollama uygulamasını açıp yeniden bağlan.";
                kartDurum.ButonYazisi = "Yeniden bağlan";
            }
            btnModel.Text = aktifModel ?? "Model seçilmedi";
            btnModel.Width = btnModel.IstenenGenislik();
        }

        private async Task GonderAsync(string metin)
        {
            metin = (metin ?? "").Trim();
            if (metin.Length == 0 || istekIptali != null)
            {
                return;
            }

            SohbetModunaGec(true);
            mesajKutusu.Metin = "";
            sohbetAkisi.Ekle(MesajRolu.Kullanici, metin);
            MesajGorunumu cevap = sohbetAkisi.Ekle(MesajRolu.Asistan, "", MesajDurumu.Bekliyor);

            CancellationTokenSource iptal = new CancellationTokenSource();
            istekIptali = iptal;
            mesajKutusu.Mesgul = true;
            Stopwatch sayac = Stopwatch.StartNew();
            try
            {
                List<SohbetMesaji> gidecek = new List<SohbetMesaji> { new SohbetMesaji(MesajRolu.Kullanici, metin) };
                cevap.Metin = await servis.SorAsync(aktifModel, gidecek, iptal.Token);
                cevap.Durum = MesajDurumu.Hazir;
                cevap.Bilgi = aktifModel + "  ·  " + (sayac.ElapsedMilliseconds / 1000d).ToString("0.0") + " sn";
                sohbetAkisi.Yenile(cevap);
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                sohbetAkisi.Kaldir(cevap);
            }
            catch (SohbetHatasi ex)
            {
                sohbetAkisi.Kaldir(cevap);
                if (ex.Tur == SohbetHataTuru.BaglantiYok)
                {
                    kartDurum.Durum = BaglantiDurumu.Kapali;
                    kartDurum.Text = "Ollama kapalı";
                    kartDurum.Aciklama = "Ollama uygulamasını açıp yeniden bağlan.";
                    kartDurum.ButonYazisi = "Yeniden bağlan";
                }
                MessageBox.Show(ex.Message, ex.Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                istekIptali = null;
                iptal.Dispose();
                mesajKutusu.Mesgul = false;
                mesajKutusu.Odaklan();
            }
        }

        private void YeniSohbet()
        {
            istekIptali?.Cancel();
            sohbetAkisi.Temizle();
            mesajKutusu.Metin = "";
            SohbetModunaGec(false);
            mesajKutusu.Odaklan();
        }

        private void SohbetModunaGec(bool acik)
        {
            if (sohbetModu == acik)
            {
                return;
            }
            sohbetModu = acik;
            pnlAna.SuspendLayout();
            foreach (Control kontrol in new Control[] { kure, lblKarsilama, cipKod, cipFikir, cipPlan, kartDers, kartKod, kartIngilizce })
            {
                kontrol.Visible = !acik;
            }
            sohbetAkisi.Visible = acik;
            mesajKutusu.Height = Tema.Olcekle(this, acik ? 128 : 150);
            YerlesimiGuncelle();
            pnlAna.ResumeLayout();
        }

        private void YerlesimiGuncelle()
        {
            int genislik = pnlAna.ClientSize.Width;
            int yukseklik = pnlAna.ClientSize.Height;
            int pay = Tema.Olcekle(this, 18);
            int icerik = Math.Min(Tema.Olcekle(this, IcerikGenisligi), genislik - Tema.Olcekle(this, 96));
            int x = (genislik - icerik) / 2;

            if (sohbetModu)
            {
                int altY = yukseklik - pay - mesajKutusu.Height;
                mesajKutusu.SetBounds(x, altY, icerik, mesajKutusu.Height);
                int ustY = btnModel.Bottom + Tema.Olcekle(this, 8);
                sohbetAkisi.SetBounds(0, ustY, genislik, Math.Max(0, altY - Tema.Olcekle(this, 10) - ustY));
                return;
            }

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
