using System;
using System.Drawing;
using System.Windows.Forms;
using SohbetBotu.Arayuz;
using SohbetBotu.Kontroller;
using SohbetBotu.Modeller;

namespace SohbetBotu
{
    public partial class AyarlarFormu : Form
    {
        private readonly Ayarlar eski;
        private double sicaklik;
        private int hafiza;

        public AyarlarFormu(Ayarlar ayarlar)
        {
            InitializeComponent();
            eski = ayarlar;
            lblBaslik.Font = Tema.BaslikYazisi(16f);

            girisAdres.Metin = ayarlar.OllamaAdresi;
            girisTalimat.Metin = ayarlar.OzelTalimat;
            TarzSec(ayarlar.Sicaklik);
            HafizaSec(ayarlar.BaglamSiniri);

            btnNet.Click += (s, e) => TarzSec(Ayarlar.NetSicaklik);
            btnDengeli.Click += (s, e) => TarzSec(Ayarlar.DengeliSicaklik);
            btnYaratici.Click += (s, e) => TarzSec(Ayarlar.YaraticiSicaklik);
            btnKisa.Click += (s, e) => HafizaSec(Ayarlar.KisaHafiza);
            btnNormal.Click += (s, e) => HafizaSec(Ayarlar.NormalHafiza);
            btnUzun.Click += (s, e) => HafizaSec(Ayarlar.UzunHafiza);
            btnVarsayilan.Click += BtnVarsayilan_Click;
            btnIptal.Click += (s, e) => DialogResult = DialogResult.Cancel;
            btnKaydet.Click += BtnKaydet_Click;
        }

        public Ayarlar Sonuc { get; private set; }

        public bool TalimataOdaklan { get; set; }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            PencereStili.KoyuUygula(Handle, BackColor, Tema.MetinIkincil, Tema.Ayirici);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (TalimataOdaklan)
            {
                girisTalimat.Odaklan();
            }
            else
            {
                girisAdres.Odaklan();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                DialogResult = DialogResult.Cancel;
            }
        }

        private void TarzSec(double deger)
        {
            sicaklik = deger;
            string ad = new Ayarlar { Sicaklik = deger }.YanitTarzi;
            SecimiBoya(btnNet, ad == "Net");
            SecimiBoya(btnDengeli, ad == "Dengeli");
            SecimiBoya(btnYaratici, ad == "Yaratıcı");
            switch (ad)
            {
                case "Net":
                    lblTarzBilgi.Text = "Net: kısa ve tutarlı yanıtlar, kod ve ders için iyi (temperature " + deger.ToString("0.0") + ")";
                    break;
                case "Yaratıcı":
                    lblTarzBilgi.Text = "Yaratıcı: daha farklı ve özgün fikirler, ama hata payı artar (temperature " + deger.ToString("0.0") + ")";
                    break;
                default:
                    lblTarzBilgi.Text = "Dengeli: hem tutarlı hem doğal yanıtlar (temperature " + deger.ToString("0.0") + ")";
                    break;
            }
        }

        private void HafizaSec(int deger)
        {
            hafiza = deger;
            string ad = new Ayarlar { BaglamSiniri = deger }.HafizaAdi;
            SecimiBoya(btnKisa, ad == "Kısa");
            SecimiBoya(btnNormal, ad == "Normal");
            SecimiBoya(btnUzun, ad == "Uzun");
            lblHafizaBilgi.Text = "Bot son yaklaşık " + deger.ToString("N0") + " karakterlik konuşmayı hatırlar. Uzun hafıza daha yavaş yanıt demek.";
        }

        private static void SecimiBoya(KoyuButon buton, bool secili)
        {
            buton.Dolgu = secili ? Tema.MorKoyu : Color.FromArgb(30, 24, 33);
            buton.Kenar = secili ? Tema.Mor : Tema.HapKenar;
            buton.ForeColor = secili ? Color.White : Tema.MetinIkincil;
            buton.AccessibleDescription = secili ? "Seçili" : null;
        }

        private void BtnVarsayilan_Click(object sender, EventArgs e)
        {
            girisAdres.Metin = Ayarlar.VarsayilanAdres;
            TarzSec(Ayarlar.DengeliSicaklik);
            HafizaSec(Ayarlar.NormalHafiza);
            lblAdresHata.Text = "";
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string adres = girisAdres.Metin.Trim().TrimEnd('/');
            Uri uri;
            if (!Uri.TryCreate(adres, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                lblAdresHata.Text = "Adres http:// ya da https:// ile başlamalı. Örnek: " + Ayarlar.VarsayilanAdres;
                girisAdres.Hatali = true;
                girisAdres.Odaklan();
                return;
            }

            Sonuc = new Ayarlar
            {
                OllamaAdresi = adres,
                Model = eski.Model,
                Rol = eski.Rol,
                OzelTalimat = girisTalimat.Metin.Trim(),
                Sicaklik = sicaklik,
                BaglamSiniri = hafiza
            };
            DialogResult = DialogResult.OK;
        }
    }
}
