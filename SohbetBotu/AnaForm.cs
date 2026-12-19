using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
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
        private const int EnFazlaDosyaKarakteri = 12000;
        private const int EnFazlaSonSohbet = 5;
        private readonly ChatServisi servis = new ChatServisi();
        private readonly List<RolKarti> kutuphaneKartlari = new List<RolKarti>();
        private readonly System.Windows.Forms.Timer kenarZamanlayici = new System.Windows.Forms.Timer();
        private const int GenisKenar = 260;
        private const int DarKenar = 68;
        private Ayarlar ayarlar;
        private AsistanRolu aktifRol;
        private List<OllamaModeli> modeller = new List<OllamaModeli>();
        private string aktifModel;
        private CancellationTokenSource istekIptali;
        private Konusma konusma = new Konusma();
        private bool sohbetModu;
        private bool kaydetmeUyarisiGosterildi;

        public AnaForm()
        {
            InitializeComponent();
            ayarlar = AyarDeposu.Yukle();
            servis.Adres = ayarlar.OllamaAdresi;
            aktifModel = string.IsNullOrWhiteSpace(ayarlar.Model) ? null : ayarlar.Model;
            aktifRol = RolListesi.Bul(ayarlar.Rol, ayarlar.OzelTalimat);
            konusma.SistemTalimati = aktifRol.Talimat;

            ArayuzuHazirla();
            KutuphaneyiOlustur();
            RolGoster();
            SonSohbetleriYenile();
            KenarDurumunuUygula(ayarlar.KenarDar);
            kenarZamanlayici.Interval = 12;
            kenarZamanlayici.Tick += KenarZamanlayici_Tick;
            pnlAna.Resize += (s, e) => YerlesimiGuncelle();
            pnlKutuphane.Resize += (s, e) => KutuphaneYerlesimi();
            pnlArsiv.Resize += (s, e) => ArsivYerlesimi();
            YerlesimiGuncelle();

            Shown += async (s, e) => await BaglantiyiKontrolEtAsync();
            FormClosed += (s, e) => istekIptali?.Cancel();
            kartDurum.IslemTiklandi += async (s, e) => await BaglantiyiKontrolEtAsync();
            mesajKutusu.GonderIstendi += async (s, e) => await GonderAsync(mesajKutusu.Metin);
            mesajKutusu.DurdurIstendi += (s, e) => istekIptali?.Cancel();
            sohbetAkisi.TekrarDeneIstendi += async (s, mesaj) => await TekrarDeneAsync(mesaj);
            mesajKutusu.RolTiklandi += (s, e) => RolMenusunuGoster();
            mesajKutusu.SeceneklerTiklandi += (s, e) => SeceneklerMenusunuGoster();
            mesajKutusu.EkleTiklandi += (s, e) => DosyaEkle();
            mesajKutusu.MikrofonTiklandi += (s, e) => SesleYaz();
            btnModel.Click += (s, e) => ModelMenusunuGoster();
            btnDaralt.Click += (s, e) => KenarCubugunuDegistir();
            btnDurum.Click += async (s, e) => await BaglantiyiKontrolEtAsync();
            btnAyarlar.Click += (s, e) => AyarlariAc(false);
            btnDisaAktar.Click += (s, e) => SohbetiDisaAktar();
            btnTemizle.Click += (s, e) => SohbetiTemizle();
            kartDers.Click += (s, e) => RolIleBasla(RolListesi.Ders);
            kartKod.Click += (s, e) => RolIleBasla(RolListesi.Kod);
            kartIngilizce.Click += (s, e) => RolIleBasla(RolListesi.Ingilizce);
            navSohbet.Click += (s, e) => SayfaGoster(navSohbet);
            navKutuphane.Click += (s, e) => SayfaGoster(navKutuphane);
            navArsiv.Click += (s, e) => SayfaGoster(navArsiv);
            sohbetListesi.SohbetAcildi += (s, kayit) => SohbetiAc(kayit);
            sohbetListesi.SilIstendi += (s, kayit) => SohbetiSil(kayit);
            sohbetListesi.DisaAktarIstendi += (s, kayit) => DisaAktarDialogu(kayit);
            btnIceAktar.Click += (s, e) => SohbetIceAktar();
            btnTumunuSil.Click += (s, e) => TumSohbetleriSil();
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
            lblKutuphaneBaslik.Font = Tema.BaslikYazisi(20f);
            mesajKutusu.IpuclariniAyarla(ipucu);
            ipucu.SetToolTip(btnModel, "Kullanılacak modeli seç");
            ipucu.SetToolTip(btnAyarlar, "Ollama adresi, sistem talimatı ve diğer ayarlar");
            ipucu.SetToolTip(btnDisaAktar, "Bu sohbeti dosyaya kaydet (.md, .txt veya .json)");
            ipucu.SetToolTip(btnTemizle, "Bu sohbeti temizle (arşivden de silinir)");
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
            btnIceAktar.Width = btnIceAktar.IstenenGenislik();
            btnTumunuSil.Width = btnTumunuSil.IstenenGenislik();
            ipucu.SetToolTip(btnIceAktar, "Daha önce dışa aktardığın bir sohbet dosyasını (.json) arşive ekle");
            ipucu.SetToolTip(btnTumunuSil, "Kayıtlı bütün sohbetleri sil");
        }

        private void BaslangicMetniYaz(string metin)
        {
            mesajKutusu.Metin = metin;
            mesajKutusu.Odaklan();
        }

        private async Task BaglantiyiKontrolEtAsync()
        {
            DurumuAyarla(BaglantiDurumu.Kontrol, "Ollama bağlantısı", "Kontrol ediliyor...", kartDurum.ButonYazisi);
            try
            {
                modeller = await servis.ModelleriGetirAsync(CancellationToken.None);
                if (modeller.Count == 0)
                {
                    aktifModel = null;
                    DurumuAyarla(BaglantiDurumu.Kapali, "Model yok", "Ollama açık ama model yok. PowerShell'de: ollama pull " + TercihEdilenModel, "Yeniden dene");
                }
                else
                {
                    OllamaModeli secilen = modeller.FirstOrDefault(m => m.Ad == aktifModel) ??
                        modeller.FirstOrDefault(m => m.Ad == ayarlar.Model) ??
                        modeller.FirstOrDefault(m => m.Ad == TercihEdilenModel) ?? modeller[0];
                    aktifModel = secilen.Ad;
                    DurumuAyarla(BaglantiDurumu.Bagli, "Ollama bağlı", modeller.Count + " model yüklü · yerel ve ücretsiz", "Yenile");
                }
            }
            catch (SohbetHatasi)
            {
                DurumuAyarla(BaglantiDurumu.Kapali, "Ollama kapalı", "Ollama uygulamasını açıp yeniden bağlan.", "Yeniden bağlan");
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
            konusma.Ekle(new SohbetMesaji(MesajRolu.Kullanici, metin));
            sohbetAkisi.Ekle(MesajRolu.Kullanici, metin);
            MesajGorunumu cevap = sohbetAkisi.Ekle(MesajRolu.Asistan, "", MesajDurumu.Bekliyor);
            await YanitAlAsync(cevap);
        }

        private async Task TekrarDeneAsync(MesajGorunumu mesaj)
        {
            if (istekIptali != null || sohbetAkisi.Mesajlar.Count == 0 || sohbetAkisi.Mesajlar[sohbetAkisi.Mesajlar.Count - 1] != mesaj)
            {
                return;
            }
            mesaj.Metin = "";
            mesaj.Durum = MesajDurumu.Bekliyor;
            sohbetAkisi.Yenile(mesaj);
            await YanitAlAsync(mesaj);
        }

        private async Task YanitAlAsync(MesajGorunumu cevap)
        {
            CancellationTokenSource iptal = new CancellationTokenSource();
            istekIptali = iptal;
            mesajKutusu.Mesgul = true;
            string model = aktifModel;
            Konusma hedef = konusma;
            try
            {
                List<SohbetMesaji> baglam = hedef.BaglamiHazirla(ayarlar.BaglamSiniri);
                OllamaSecenekleri secenekler = new OllamaSecenekleri { Sicaklik = ayarlar.Sicaklik, BaglamUzunlugu = ayarlar.BaglamUzunlugu };
                YanitOzeti ozet = await servis.AkisliSorAsync(model, baglam, secenekler, parca => sohbetAkisi.MetinEkle(cevap, parca), iptal.Token);
                cevap.Metin = ozet.Metin;
                cevap.Durum = MesajDurumu.Hazir;
                cevap.Bilgi = YanitBilgisi(model, ozet);
                hedef.Ekle(new SohbetMesaji(MesajRolu.Asistan, ozet.Metin));
                sohbetAkisi.Yenile(cevap);
                if (kartDurum.Durum == BaglantiDurumu.Kapali)
                {
                    _ = BaglantiyiKontrolEtAsync();
                }
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                if (cevap.Metin.Trim().Length == 0)
                {
                    sohbetAkisi.Kaldir(cevap);
                }
                else
                {
                    cevap.Metin = cevap.Metin.Trim();
                    cevap.Durum = MesajDurumu.Hazir;
                    cevap.Bilgi = model + "  ·  durduruldu";
                    hedef.Ekle(new SohbetMesaji(MesajRolu.Asistan, cevap.Metin));
                    sohbetAkisi.Yenile(cevap);
                }
            }
            catch (SohbetHatasi ex)
            {
                cevap.Durum = MesajDurumu.Hata;
                cevap.HataBasligi = ex.Baslik;
                cevap.Metin = ex.Message;
                sohbetAkisi.Yenile(cevap);
                if (ex.Tur == SohbetHataTuru.BaglantiYok)
                {
                    DurumuAyarla(BaglantiDurumu.Kapali, "Ollama kapalı", "Ollama uygulamasını açıp yeniden bağlan.", "Yeniden bağlan");
                }
            }
            finally
            {
                istekIptali = null;
                iptal.Dispose();
                mesajKutusu.Mesgul = false;
                SohbetiKaydet(hedef);
                mesajKutusu.Odaklan();
            }
        }

        private static string YanitBilgisi(string model, YanitOzeti ozet)
        {
            string bilgi = model + "  ·  " + ozet.ToplamSure.TotalSeconds.ToString("0.0") + " sn";
            if (ozet.TokenHizi > 0)
            {
                bilgi += "  ·  " + ozet.TokenHizi.ToString("0") + " token/sn";
            }
            if (ozet.UzunlukSinirindaKesildi)
            {
                bilgi += "  ·  uzunluk sınırında kesildi";
            }
            return bilgi;
        }

        private void YeniSohbet()
        {
            istekIptali?.Cancel();
            konusma = new Konusma { SistemTalimati = aktifRol.Talimat };
            sohbetAkisi.Temizle();
            mesajKutusu.Metin = "";
            SohbetModunaGec(false);
            SonSohbetleriYenile();
            mesajKutusu.Odaklan();
        }

        private KayitliSohbet KayitOlustur(Konusma kaynak)
        {
            KayitliSohbet kayit = new KayitliSohbet();
            if (!string.IsNullOrEmpty(kaynak.KayitId))
            {
                kayit.Id = kaynak.KayitId;
            }
            kayit.Olusturma = kaynak.Olusturma;
            kayit.Guncelleme = DateTime.Now;
            kayit.RolAdi = aktifRol.Ad;
            kayit.Model = aktifModel ?? "";
            kayit.Mesajlar = kaynak.Mesajlar.Select(m => new SohbetMesaji(m.Rol, m.Icerik) { Zaman = m.Zaman }).ToList();
            SohbetMesaji ilk = kaynak.Mesajlar.FirstOrDefault(m => m.Rol == MesajRolu.Kullanici);
            kayit.Baslik = KayitliSohbet.BaslikUret(ilk == null ? "" : ilk.Icerik);
            return kayit;
        }

        private void SohbetiKaydet(Konusma kaynak)
        {
            if (!kaynak.KaydedilecekMiMi || kaynak.Silindi)
            {
                return;
            }
            KayitliSohbet kayit = KayitOlustur(kaynak);
            kaynak.KayitId = kayit.Id;
            if (!SohbetDeposu.Kaydet(kayit) && !kaydetmeUyarisiGosterildi)
            {
                kaydetmeUyarisiGosterildi = true;
                MessageBox.Show("Sohbet dosyaya kaydedilemedi. Diskte yer kalmamış ya da klasöre yazma izni yok olabilir.", "Sohbeti kaydet",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            SonSohbetleriYenile();
        }

        private void SohbetiAc(KayitliSohbet kayit)
        {
            istekIptali?.Cancel();
            if (!string.IsNullOrWhiteSpace(kayit.RolAdi))
            {
                aktifRol = RolListesi.Bul(kayit.RolAdi, ayarlar.OzelTalimat);
                ayarlar.Rol = aktifRol.Ad;
                AyarDeposu.Kaydet(ayarlar);
                RolGoster();
            }
            konusma = new Konusma
            {
                SistemTalimati = aktifRol.Talimat,
                KayitId = kayit.Id,
                Olusturma = kayit.Olusturma,
                Mesajlar = new List<SohbetMesaji>(kayit.Mesajlar)
            };
            sohbetAkisi.Temizle();
            foreach (SohbetMesaji mesaj in kayit.Mesajlar)
            {
                sohbetAkisi.Ekle(mesaj.Rol, mesaj.Icerik);
            }
            mesajKutusu.Metin = "";
            SayfaGoster(navSohbet);
            SohbetModunaGec(true);
            sohbetAkisi.EnAltaKaydir();
            SonSohbetleriYenile();
            mesajKutusu.Odaklan();
        }

        private void SohbetiAcId(string id)
        {
            KayitliSohbet kayit = SohbetDeposu.Bul(id);
            if (kayit == null)
            {
                MessageBox.Show("Bu sohbetin dosyası bulunamadı ya da okunamadı.", "Sohbeti aç", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SonSohbetleriYenile();
                return;
            }
            SohbetiAc(kayit);
        }

        private void SonSohbetleriYenile()
        {
            List<KayitliSohbet> liste = SohbetDeposu.Listele();
            pnlSonSohbetler.SuspendLayout();
            foreach (NavOgesi eski in pnlSonSohbetler.Controls.OfType<NavOgesi>().ToList())
            {
                pnlSonSohbetler.Controls.Remove(eski);
                eski.Dispose();
            }
            lblSonSohbetYok.Visible = liste.Count == 0;
            foreach (KayitliSohbet kayit in liste.Take(EnFazlaSonSohbet))
            {
                NavOgesi oge = new NavOgesi();
                oge.Ikon = "\uE8BD";
                oge.Text = kayit.Baslik;
                oge.Tag = kayit.Id;
                oge.Secili = kayit.Id == konusma.KayitId;
                oge.Size = new Size(Tema.Olcekle(this, 236), Tema.Olcekle(this, 36));
                oge.Margin = new Padding(0, 0, 0, Tema.Olcekle(this, 2));
                oge.Click += SonSohbet_Click;
                ipucu.SetToolTip(oge, kayit.Baslik);
                pnlSonSohbetler.Controls.Add(oge);
            }
            pnlSonSohbetler.ResumeLayout();
        }

        private void SonSohbet_Click(object sender, EventArgs e)
        {
            string id = (string)((NavOgesi)sender).Tag;
            BeginInvoke(new Action(() => SohbetiAcId(id)));
        }

        private void DurumuAyarla(BaglantiDurumu durum, string baslik, string aciklama, string buton)
        {
            kartDurum.Durum = durum;
            kartDurum.Text = baslik;
            kartDurum.Aciklama = aciklama;
            kartDurum.ButonYazisi = buton;
            btnDurum.IkonRengi = durum == BaglantiDurumu.Bagli ? Tema.Basari : durum == BaglantiDurumu.Kapali ? Tema.Tehlike : Tema.Uyari;
            btnDurum.AccessibleName = baslik;
            ipucu.SetToolTip(btnDurum, baslik + "\n" + aciklama + "\nTıklayınca bağlantı yeniden kontrol edilir.");
        }

        private void KenarCubugunuDegistir()
        {
            ayarlar.KenarDar = !ayarlar.KenarDar;
            AyarDeposu.Kaydet(ayarlar);
            if (ayarlar.KenarDar)
            {
                KenarElemanlariniYerlestir(true);
            }
            kenarZamanlayici.Start();
        }

        private void KenarZamanlayici_Tick(object sender, EventArgs e)
        {
            int hedef = Tema.Olcekle(this, ayarlar.KenarDar ? DarKenar : GenisKenar);
            int adim = Tema.Olcekle(this, 32);
            int yeni = pnlKenar.Width < hedef ? Math.Min(hedef, pnlKenar.Width + adim) : Math.Max(hedef, pnlKenar.Width - adim);
            pnlKenar.Width = yeni;
            if (yeni == hedef)
            {
                kenarZamanlayici.Stop();
                KenarElemanlariniYerlestir(ayarlar.KenarDar);
            }
        }

        private void KenarDurumunuUygula(bool dar)
        {
            pnlKenar.Width = Tema.Olcekle(this, dar ? DarKenar : GenisKenar);
            KenarElemanlariniYerlestir(dar);
        }

        private void KenarElemanlariniYerlestir(bool dar)
        {
            Func<int, int> o = deger => Tema.Olcekle(this, deger);
            pnlKenar.SuspendLayout();
            logo.Text = dar ? "" : "divcap";
            logo.AccessibleName = "divcap";
            logo.SetBounds(o(dar ? 18 : 16), o(16), o(dar ? 34 : 170), o(36));
            btnDaralt.SetBounds(o(dar ? 18 : 214), o(dar ? 60 : 18), o(32), o(32));
            btnDaralt.Ikon = dar ? "\uE89F" : "\uE8A0";
            btnDaralt.AccessibleName = dar ? "Kenar çubuğunu genişlet" : "Kenar çubuğunu daralt";
            ipucu.SetToolTip(btnDaralt, btnDaralt.AccessibleName);

            btnYeniSohbet.Text = dar ? "" : "Yeni Sohbet";
            btnYeniSohbet.AccessibleName = "Yeni Sohbet";
            btnYeniSohbet.SolaYasla = !dar;
            btnYeniSohbet.SetBounds(o(12), o(dar ? 104 : 68), o(dar ? 44 : 236), o(40));
            ipucu.SetToolTip(btnYeniSohbet, dar ? "Yeni Sohbet" : null);

            int navY = dar ? 160 : 146;
            foreach (NavOgesi nav in new[] { navSohbet, navArsiv, navKutuphane })
            {
                nav.SadeceIkon = dar;
                nav.SetBounds(o(12), o(navY), o(dar ? 44 : 236), o(38));
                ipucu.SetToolTip(nav, dar ? nav.Text : null);
                navY += 40;
            }
            pnlAyirici.SetBounds(o(16), o(dar ? 290 : 276), o(dar ? 36 : 228), 1);

            lblOzellikler.Visible = !dar;
            lblSonSohbetler.Visible = !dar;
            pnlSonSohbetler.Visible = !dar;
            kartDurum.Visible = !dar;
            btnDurum.Visible = dar;
            pnlKenar.ResumeLayout();
            YerlesimiGuncelle();
        }

        private void RolGoster()
        {
            mesajKutusu.RolYazisi = aktifRol.Ad;
            foreach (RolKarti kart in kutuphaneKartlari)
            {
                AsistanRolu rol = (AsistanRolu)kart.Tag;
                bool ozelBos = rol.Ad == RolListesi.OzelRolAdi && string.IsNullOrWhiteSpace(ayarlar.OzelTalimat);
                kart.HapYazisi = rol.Ad == aktifRol.Ad ? "Seçili" : ozelBos ? "Oluştur" : "Başlat";
            }
        }

        private void RolSec(AsistanRolu rol)
        {
            aktifRol = rol;
            ayarlar.Rol = rol.Ad;
            AyarDeposu.Kaydet(ayarlar);
            konusma.SistemTalimati = rol.Talimat;
            RolGoster();
        }

        private void RolIleBasla(AsistanRolu rol)
        {
            RolSec(rol);
            SayfaGoster(navSohbet);
            YeniSohbet();
        }

        private void KutuphaneyiOlustur()
        {
            List<AsistanRolu> roller = RolListesi.Hazirlar.ToList();
            roller.Add(RolListesi.OzelRol(ayarlar.OzelTalimat));
            int sira = 2;
            foreach (AsistanRolu rol in roller)
            {
                RolKarti kart = new RolKarti();
                kart.Text = rol.Ad;
                kart.Aciklama = rol.Aciklama;
                kart.Ikon = rol.Ikon;
                kart.Tag = rol;
                kart.Size = new Size(Tema.Olcekle(this, 400), Tema.Olcekle(this, 124));
                kart.TabIndex = sira++;
                kart.Click += KutuphaneKarti_Click;
                kutuphaneKartlari.Add(kart);
                pnlKutuphane.Controls.Add(kart);
            }
            KutuphaneIpuclari();
        }

        private void KutuphaneIpuclari()
        {
            foreach (RolKarti kart in kutuphaneKartlari)
            {
                AsistanRolu rol = (AsistanRolu)kart.Tag;
                string talimat = rol.Ad == RolListesi.OzelRolAdi ? ayarlar.OzelTalimat : rol.Talimat;
                ipucu.SetToolTip(kart, string.IsNullOrWhiteSpace(talimat) ? "Henüz bir talimat yazmadın. Tıklayınca Ayarlar açılır." : "Sistem talimatı:\n" + talimat);
            }
        }

        private void KutuphaneKarti_Click(object sender, EventArgs e)
        {
            AsistanRolu rol = (AsistanRolu)((RolKarti)sender).Tag;
            if (rol.Ad == RolListesi.OzelRolAdi)
            {
                if (string.IsNullOrWhiteSpace(ayarlar.OzelTalimat))
                {
                    AyarlariAc(true);
                    return;
                }
                rol = RolListesi.OzelRol(ayarlar.OzelTalimat);
            }
            RolIleBasla(rol);
        }

        private void KutuphaneYerlesimi()
        {
            int genislik = pnlKutuphane.ClientSize.Width;
            int icerik = Math.Min(Tema.Olcekle(this, IcerikGenisligi), genislik - Tema.Olcekle(this, 96));
            int x = (genislik - icerik) / 2;
            int aralik = Tema.Olcekle(this, 14);
            int kartGenislik = (icerik - aralik) / 2;
            int y = lblKutuphaneAlt.Bottom + Tema.Olcekle(this, 26);
            lblKutuphaneBaslik.Left = x;
            lblKutuphaneAlt.SetBounds(x, lblKutuphaneAlt.Top, icerik, lblKutuphaneAlt.Height);
            for (int i = 0; i < kutuphaneKartlari.Count; i++)
            {
                RolKarti kart = kutuphaneKartlari[i];
                int sutun = i % 2;
                int satir = i / 2;
                kart.SetBounds(x + sutun * (kartGenislik + aralik), y + satir * (kart.Height + aralik), kartGenislik, kart.Height);
            }
        }

        private void SayfaGoster(NavOgesi sayfa)
        {
            navSohbet.Secili = sayfa == navSohbet;
            navArsiv.Secili = sayfa == navArsiv;
            navKutuphane.Secili = sayfa == navKutuphane;
            pnlAna.Visible = sayfa == navSohbet;
            pnlArsiv.Visible = sayfa == navArsiv;
            pnlKutuphane.Visible = sayfa == navKutuphane;
            if (sayfa == navKutuphane)
            {
                KutuphaneYerlesimi();
            }
            else if (sayfa == navArsiv)
            {
                ArsivListesiniYenile();
                ArsivYerlesimi();
            }
            else
            {
                mesajKutusu.Odaklan();
            }
        }

        private void SohbetiDisaAktar()
        {
            if (!konusma.KaydedilecekMiMi)
            {
                MessageBox.Show("Dışa aktarılacak bir sohbet yok. Önce bir şeyler sor.", "Dışa aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DisaAktarDialogu(KayitOlustur(konusma));
        }

        private void SohbetiTemizle()
        {
            if (!konusma.KaydedilecekMiMi)
            {
                MessageBox.Show("Temizlenecek bir sohbet yok.", "Temizle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult sonuc = MessageBox.Show("Bu sohbetteki bütün mesajlar silinsin mi? Sohbet arşivden de kalkar ve geri alınamaz.", "Sohbeti temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (sonuc != DialogResult.Yes)
            {
                return;
            }
            if (!string.IsNullOrEmpty(konusma.KayitId))
            {
                SohbetDeposu.Sil(konusma.KayitId);
            }
            konusma.Silindi = true;
            YeniSohbet();
        }

        private void ArsivYerlesimi()
        {
            int genislik = pnlArsiv.ClientSize.Width;
            int yukseklik = pnlArsiv.ClientSize.Height;
            int icerik = Math.Min(Tema.Olcekle(this, IcerikGenisligi), genislik - Tema.Olcekle(this, 96));
            int x = (genislik - icerik) / 2;
            lblArsivBaslik.Left = x;
            lblArsivAlt.SetBounds(x, lblArsivAlt.Top, icerik, lblArsivAlt.Height);
            int butonY = lblArsivBaslik.Top + Tema.Olcekle(this, 6);
            btnTumunuSil.Location = new Point(x + icerik - btnTumunuSil.Width, butonY);
            btnIceAktar.Location = new Point(btnTumunuSil.Left - Tema.Olcekle(this, 8) - btnIceAktar.Width, butonY);
            int ust = lblArsivAlt.Bottom + Tema.Olcekle(this, 22);
            sohbetListesi.SetBounds(x, ust, icerik, Math.Max(0, yukseklik - ust - Tema.Olcekle(this, 24)));
        }

        private void ArsivListesiniYenile()
        {
            List<KayitliSohbet> liste = SohbetDeposu.Listele();
            sohbetListesi.BosYazisi = "Henüz kaydedilmiş sohbet yok. Bir sohbet başlattığında burada görünecek.";
            sohbetListesi.Doldur(liste);
            btnTumunuSil.Enabled = liste.Count > 0;
        }

        private void SohbetiSil(KayitliSohbet kayit)
        {
            DialogResult sonuc = MessageBox.Show("\"" + kayit.Baslik + "\" sohbeti silinsin mi? Bu işlem geri alınamaz.", "Sohbeti sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (sonuc != DialogResult.Yes)
            {
                return;
            }
            if (!SohbetDeposu.Sil(kayit.Id))
            {
                MessageBox.Show("Sohbet dosyası silinemedi.", "Sohbeti sil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (konusma.KayitId == kayit.Id)
            {
                konusma.Silindi = true;
                YeniSohbet();
            }
            ArsivListesiniYenile();
            SonSohbetleriYenile();
        }

        private void TumSohbetleriSil()
        {
            DialogResult sonuc = MessageBox.Show("Kayıtlı bütün sohbetler silinsin mi? Bu işlem geri alınamaz.", "Tümünü sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (sonuc != DialogResult.Yes)
            {
                return;
            }
            SohbetDeposu.TumunuSil();
            if (konusma.KayitId != null)
            {
                konusma.Silindi = true;
                YeniSohbet();
            }
            ArsivListesiniYenile();
            SonSohbetleriYenile();
        }

        private void SohbetIceAktar()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "İçe aktarılacak sohbet dosyasını seç";
                dialog.Filter = "Sohbet dosyası (*.json)|*.json|Tüm dosyalar|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    KayitliSohbet kayit = SohbetDeposu.IceAktar(dialog.FileName);
                    if (kayit.Mesajlar.Count == 0)
                    {
                        MessageBox.Show("Bu dosyada hiç mesaj yok.", "İçe aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (!SohbetDeposu.Kaydet(kayit))
                    {
                        MessageBox.Show("Sohbet arşive kaydedilemedi.", "İçe aktar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("Dosya içe aktarılamadı: " + ex.Message, "İçe aktar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ArsivListesiniYenile();
                SonSohbetleriYenile();
            }
        }

        private void DisaAktarDialogu(KayitliSohbet kayit)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Sohbeti dışa aktar";
                dialog.Filter = "Markdown dosyası (*.md)|*.md|Metin dosyası (*.txt)|*.txt|JSON dosyası (*.json)|*.json";
                dialog.FileName = DosyaAdiYap(kayit.Baslik);
                dialog.AddExtension = true;
                dialog.DefaultExt = "md";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    SohbetDeposu.DisaAktar(dialog.FileName, kayit);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Dışa aktar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Sohbet kaydedildi:\n" + dialog.FileName, "Dışa aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string DosyaAdiYap(string baslik)
        {
            string ad = baslik ?? "";
            foreach (char gecersiz in Path.GetInvalidFileNameChars())
            {
                ad = ad.Replace(gecersiz, ' ');
            }
            ad = ad.Trim().TrimEnd('.');
            return ad.Length == 0 ? "sohbet" : ad;
        }

        private ContextMenuStrip MenuOlustur()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Renderer = new KoyuMenuCizici();
            menu.Font = Tema.Yazi(9.75f);
            menu.ShowImageMargin = false;
            menu.Closed += (s, e) => BeginInvoke(new Action(menu.Dispose));
            return menu;
        }

        private static void BaslikEkle(ContextMenuStrip menu, string baslik)
        {
            ToolStripMenuItem oge = new ToolStripMenuItem(baslik);
            oge.Enabled = false;
            oge.Font = Tema.Yazi(8.5f, true);
            menu.Items.Add(oge);
        }

        private static ToolStripMenuItem SecenekEkle(ContextMenuStrip menu, string yazi, bool secili, Action islem)
        {
            ToolStripMenuItem oge = new ToolStripMenuItem(yazi);
            oge.Checked = secili;
            oge.Click += (s, e) => islem();
            menu.Items.Add(oge);
            return oge;
        }

        private void ModelMenusunuGoster()
        {
            ContextMenuStrip menu = MenuOlustur();
            BaslikEkle(menu, "Model");
            if (modeller.Count == 0)
            {
                ToolStripMenuItem yok = new ToolStripMenuItem("Yüklü model bulunamadı");
                yok.Enabled = false;
                menu.Items.Add(yok);
                ToolStripMenuItem ipucuOgesi = new ToolStripMenuItem("PowerShell: ollama pull " + TercihEdilenModel);
                ipucuOgesi.Enabled = false;
                menu.Items.Add(ipucuOgesi);
            }
            foreach (OllamaModeli model in modeller)
            {
                string ad = model.Ad;
                ToolStripMenuItem oge = SecenekEkle(menu, model.ToString(), ad == aktifModel, () => ModelSec(ad));
                oge.ShortcutKeyDisplayString = model.BoyutYazisi;
            }
            menu.Items.Add(new ToolStripSeparator());
            SecenekEkle(menu, "Modelleri yenile", false, () => _ = BaglantiyiKontrolEtAsync());
            menu.Show(btnModel, new Point(0, btnModel.Height + Tema.Olcekle(this, 4)));
        }

        private void ModelSec(string ad)
        {
            aktifModel = ad;
            ayarlar.Model = ad;
            AyarDeposu.Kaydet(ayarlar);
            btnModel.Text = ad;
            btnModel.Width = btnModel.IstenenGenislik();
        }

        private void RolMenusunuGoster()
        {
            ContextMenuStrip menu = MenuOlustur();
            BaslikEkle(menu, "Asistan rolü");
            foreach (AsistanRolu rol in RolListesi.Hazirlar)
            {
                AsistanRolu secilen = rol;
                SecenekEkle(menu, rol.Ad, rol.Ad == aktifRol.Ad, () => RolSec(secilen));
            }
            if (!string.IsNullOrWhiteSpace(ayarlar.OzelTalimat))
            {
                SecenekEkle(menu, RolListesi.OzelRolAdi, aktifRol.Ad == RolListesi.OzelRolAdi, () => RolSec(RolListesi.OzelRol(ayarlar.OzelTalimat)));
            }
            menu.Items.Add(new ToolStripSeparator());
            SecenekEkle(menu, "Kendi rolünü yaz...", false, () => AyarlariAc(true));
            menu.Show(mesajKutusu, MenuKonumu(menu));
        }

        private void SeceneklerMenusunuGoster()
        {
            ContextMenuStrip menu = MenuOlustur();
            BaslikEkle(menu, "Yanıt tarzı");
            SecenekEkle(menu, "Net", ayarlar.YanitTarzi == "Net", () => SecenekKaydet(Ayarlar.NetSicaklik, ayarlar.BaglamSiniri));
            SecenekEkle(menu, "Dengeli", ayarlar.YanitTarzi == "Dengeli", () => SecenekKaydet(Ayarlar.DengeliSicaklik, ayarlar.BaglamSiniri));
            SecenekEkle(menu, "Yaratıcı", ayarlar.YanitTarzi == "Yaratıcı", () => SecenekKaydet(Ayarlar.YaraticiSicaklik, ayarlar.BaglamSiniri));
            menu.Items.Add(new ToolStripSeparator());
            BaslikEkle(menu, "Hafıza");
            SecenekEkle(menu, "Kısa", ayarlar.HafizaAdi == "Kısa", () => SecenekKaydet(ayarlar.Sicaklik, Ayarlar.KisaHafiza));
            SecenekEkle(menu, "Normal", ayarlar.HafizaAdi == "Normal", () => SecenekKaydet(ayarlar.Sicaklik, Ayarlar.NormalHafiza));
            SecenekEkle(menu, "Uzun", ayarlar.HafizaAdi == "Uzun", () => SecenekKaydet(ayarlar.Sicaklik, Ayarlar.UzunHafiza));
            menu.Items.Add(new ToolStripSeparator());
            SecenekEkle(menu, "Tüm ayarlar...", false, () => AyarlariAc(false));
            menu.Show(mesajKutusu, MenuKonumu(menu));
        }

        private Point MenuKonumu(ContextMenuStrip menu)
        {
            Size boyut = menu.GetPreferredSize(Size.Empty);
            return new Point(Tema.Olcekle(this, 10), -boyut.Height - Tema.Olcekle(this, 4));
        }

        private void SecenekKaydet(double sicaklik, int hafiza)
        {
            ayarlar.Sicaklik = sicaklik;
            ayarlar.BaglamSiniri = hafiza;
            AyarDeposu.Kaydet(ayarlar);
        }

        private void AyarlariAc(bool talimataOdaklan)
        {
            using (AyarlarFormu form = new AyarlarFormu(ayarlar))
            {
                form.TalimataOdaklan = talimataOdaklan;
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                bool adresDegisti = form.Sonuc.OllamaAdresi != ayarlar.OllamaAdresi;
                ayarlar = form.Sonuc;
                if (!AyarDeposu.Kaydet(ayarlar))
                {
                    MessageBox.Show("Ayarlar dosyaya kaydedilemedi. Değişiklikler sadece bu açılışta geçerli olacak.", "Ayarlar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                servis.Adres = ayarlar.OllamaAdresi;
                if (aktifRol.Ad == RolListesi.OzelRolAdi)
                {
                    RolSec(RolListesi.Bul(ayarlar.Rol, ayarlar.OzelTalimat));
                }
                RolGoster();
                KutuphaneIpuclari();
                if (talimataOdaklan && !string.IsNullOrWhiteSpace(ayarlar.OzelTalimat))
                {
                    RolIleBasla(RolListesi.OzelRol(ayarlar.OzelTalimat));
                }
                if (adresDegisti)
                {
                    _ = BaglantiyiKontrolEtAsync();
                }
            }
        }

        private void DosyaEkle()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Sohbete eklenecek dosyayı seç";
                dialog.Filter = "Metin ve kod dosyaları|*.txt;*.md;*.cs;*.json;*.xml;*.csv;*.py;*.java;*.js;*.html;*.css;*.sql|Tüm dosyalar|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                string icerik;
                try
                {
                    icerik = File.ReadAllText(dialog.FileName);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("Dosya okunamadı: " + ex.Message, "Dosya ekle", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (icerik.IndexOf('\0') >= 0)
                {
                    MessageBox.Show("Bu dosya metin dosyası değil. Sadece metin ve kod dosyaları eklenebilir.", "Dosya ekle",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (icerik.Length > EnFazlaDosyaKarakteri)
                {
                    MessageBox.Show("Dosya çok uzun (" + icerik.Length.ToString("N0") + " karakter). En fazla " + EnFazlaDosyaKarakteri.ToString("N0") +
                        " karakterlik dosya eklenebilir, yoksa model hepsini hatırlayamaz.", "Dosya ekle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string uzanti = Path.GetExtension(dialog.FileName).TrimStart('.').ToLowerInvariant();
                string dil = uzanti == "cs" ? "csharp" : uzanti;
                string ek = Path.GetFileName(dialog.FileName) + " dosyası:\n```" + dil + "\n" + icerik.TrimEnd() + "\n```\n";
                mesajKutusu.Metin = mesajKutusu.Metin.Trim().Length > 0 ? mesajKutusu.Metin.TrimEnd() + "\n\n" + ek : ek;
                mesajKutusu.Odaklan();
            }
        }

        private void SesleYaz()
        {
            mesajKutusu.Odaklan();
            BeginInvoke(new Action(() =>
            {
                if (!SesleYazma.Baslat())
                {
                    MessageBox.Show("Sesle yazma başlatılamadı. Windows + H tuşlarına basarak da açabilirsin.", "Sesle yaz",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }));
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
                icerik = Math.Min(Tema.Olcekle(this, ayarlar.KenarDar ? 1100 : 940), genislik - Tema.Olcekle(this, 96));
                x = (genislik - icerik) / 2;
                sohbetAkisi.SutunGenisligi = icerik;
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
