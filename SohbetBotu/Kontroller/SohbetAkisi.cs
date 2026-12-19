using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SohbetBotu.Arayuz;
using SohbetBotu.Modeller;

namespace SohbetBotu.Kontroller
{
    public class SohbetAkisi : Control
    {
        private static readonly Regex Kelimeler = new Regex(@"\S+|\s+");
        private readonly List<MesajGorunumu> mesajlar = new List<MesajGorunumu>();
        private readonly Dictionary<Font, Dictionary<string, int>> olculer = new Dictionary<Font, Dictionary<string, int>>();
        private readonly Timer zamanlayici = new Timer();
        private readonly ContextMenuStrip menu = new ContextMenuStrip();
        private MesajGorunumu sagTiklanan;
        private int kaydirma;
        private int icerikYuksekligi;
        private float evre;
        private bool tutamacSurukleniyor;
        private int surukBaslangicY;
        private int surukBaslangicKaydirma;
        private bool tutamacUzerinde;
        private int sutunGenisligi = 760;

        public event EventHandler<MesajGorunumu> TekrarDeneIstendi;

        public SohbetAkisi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            ForeColor = Tema.MetinBirincil;
            TabStop = true;
            AccessibleRole = AccessibleRole.List;
            AccessibleName = "Sohbet mesajları";

            zamanlayici.Interval = 60;
            zamanlayici.Tick += Zamanlayici_Tick;

            menu.Renderer = new KoyuMenuCizici();
            menu.Font = Tema.Yazi(9.75f);
            menu.Items.Add("Mesajı kopyala", null, (s, e) => MesajiKopyala(sagTiklanan));
        }

        [System.ComponentModel.DefaultValue(760)]
        public int SutunGenisligi
        {
            get { return sutunGenisligi; }
            set
            {
                if (sutunGenisligi == value)
                {
                    return;
                }
                bool altta = AltaYakin();
                sutunGenisligi = value;
                foreach (MesajGorunumu mesaj in mesajlar)
                {
                    mesaj.Gecersiz = true;
                }
                YerlesimiYenile(altta);
            }
        }

        public IReadOnlyList<MesajGorunumu> Mesajlar
        {
            get { return mesajlar; }
        }

        public MesajGorunumu Ekle(MesajRolu rol, string metin, MesajDurumu durum = MesajDurumu.Hazir)
        {
            MesajGorunumu mesaj = new MesajGorunumu(rol, metin, durum);
            mesajlar.Add(mesaj);
            YerlesimiYenile(true);
            return mesaj;
        }

        public void MetinEkle(MesajGorunumu mesaj, string parca)
        {
            mesaj.Metin += parca;
            mesaj.Durum = MesajDurumu.Yaziliyor;
            Yenile(mesaj);
        }

        public void Yenile(MesajGorunumu mesaj)
        {
            bool altta = AltaYakin();
            mesaj.Gecersiz = true;
            YerlesimiYenile(altta);
        }

        public void Kaldir(MesajGorunumu mesaj)
        {
            mesajlar.Remove(mesaj);
            YerlesimiYenile(false);
        }

        public void Temizle()
        {
            mesajlar.Clear();
            kaydirma = 0;
            YerlesimiYenile(false);
        }

        public void EnAltaKaydir()
        {
            kaydirma = EnFazlaKaydirma();
            Invalidate();
        }

        private bool AltaYakin()
        {
            return kaydirma >= EnFazlaKaydirma() - Tema.Olcekle(this, 48);
        }

        private int EnFazlaKaydirma()
        {
            return Math.Max(0, icerikYuksekligi - Height);
        }

        private void YerlesimiYenile(bool altaKaydir)
        {
            if (Width <= 0)
            {
                return;
            }
            int y = Tema.Olcekle(this, 18);
            int sutunX;
            int sutunGenislik;
            Sutun(out sutunX, out sutunGenislik);
            foreach (MesajGorunumu mesaj in mesajlar)
            {
                if (mesaj.Gecersiz || mesaj.YerlesimGenisligi != sutunGenislik)
                {
                    MesajiYerlestir(mesaj);
                }
                mesaj.Y = y;
                y += mesaj.Yukseklik + Tema.Olcekle(this, 22);
            }
            icerikYuksekligi = y + Tema.Olcekle(this, 6);
            kaydirma = altaKaydir ? EnFazlaKaydirma() : Math.Min(kaydirma, EnFazlaKaydirma());
            zamanlayici.Enabled = mesajlar.Any(m => m.Durum == MesajDurumu.Bekliyor || m.Durum == MesajDurumu.Yaziliyor) ||
                mesajlar.Any(m => m.KopyaAlanlari.Any(k => (DateTime.Now - k.Kopyalandi).TotalSeconds < 2));
            Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            bool altta = AltaYakin();
            base.OnSizeChanged(e);
            YerlesimiYenile(altta);
        }

        private void Sutun(out int x, out int genislik)
        {
            genislik = Math.Min(sutunGenisligi, Width - Tema.Olcekle(this, 56));
            x = (Width - genislik) / 2;
        }

        private void MesajiYerlestir(MesajGorunumu mesaj)
        {
            mesaj.Ogeler.Clear();
            mesaj.KopyaAlanlari.RemoveAll(k => (DateTime.Now - k.Kopyalandi).TotalSeconds >= 2);
            List<KopyaAlani> eskiKopyalar = mesaj.KopyaAlanlari.ToList();
            mesaj.KopyaAlanlari.Clear();
            mesaj.TekrarAlani = Rectangle.Empty;
            mesaj.Gecersiz = false;

            int sutunX;
            int sutunGenislik;
            Sutun(out sutunX, out sutunGenislik);
            sutunX = 0;
            mesaj.YerlesimGenisligi = sutunGenislik;

            if (mesaj.Rol == MesajRolu.Kullanici)
            {
                KullaniciBalonu(mesaj, sutunX, sutunGenislik);
            }
            else
            {
                AsistanMesaji(mesaj, sutunX, sutunGenislik);
            }

            foreach (KopyaAlani kopya in mesaj.KopyaAlanlari)
            {
                KopyaAlani eski = eskiKopyalar.FirstOrDefault(k => k.Metin == kopya.Metin && k.KodBlogu == kopya.KodBlogu);
                if (eski != null)
                {
                    kopya.Kopyalandi = eski.Kopyalandi;
                }
            }
        }

        private void KullaniciBalonu(MesajGorunumu mesaj, int sutunX, int sutunGenislik)
        {
            int padX = Tema.Olcekle(this, 16);
            int padY = Tema.Olcekle(this, 11);
            int enFazla = (int)(sutunGenislik * 0.78f) - padX * 2;
            List<CizimOgesi> ogeler = new List<CizimOgesi>();
            int y = 0;
            int enGenis = 0;
            Font yazi = Tema.Yazi(10.5f);
            foreach (string satir in mesaj.Metin.Replace("\r\n", "\n").Split('\n'))
            {
                int genis;
                y = SatirlariDiz(new List<MetinParcasi> { new MetinParcasi(satir, false, false) }, yazi, Tema.MetinBirincil, 0, y, enFazla, ogeler, out genis);
                enGenis = Math.Max(enGenis, genis);
            }

            int balonGenislik = enGenis + padX * 2;
            int balonX = sutunX + sutunGenislik - balonGenislik;
            mesaj.Ogeler.Add(new CizimOgesi
            {
                Tur = CizimTuru.Kutu,
                Alan = new Rectangle(balonX, 0, balonGenislik, y + padY * 2),
                Renk = Color.FromArgb(44, 33, 50),
                Kenar = Color.FromArgb(62, 48, 70),
                Yaricap = Tema.Olcekle(this, 18)
            });
            foreach (CizimOgesi oge in ogeler)
            {
                oge.Alan.Offset(balonX + padX, padY);
                mesaj.Ogeler.Add(oge);
            }
            mesaj.Yukseklik = y + padY * 2;
            mesaj.AvatarAlani = Rectangle.Empty;
        }

        private void AsistanMesaji(MesajGorunumu mesaj, int sutunX, int sutunGenislik)
        {
            int avatar = Tema.Olcekle(this, 30);
            mesaj.AvatarAlani = new Rectangle(sutunX - Tema.Olcekle(this, 8), -Tema.Olcekle(this, 6), avatar + Tema.Olcekle(this, 16), avatar + Tema.Olcekle(this, 16));
            int x = sutunX + avatar + Tema.Olcekle(this, 14);
            int genislik = sutunGenislik - avatar - Tema.Olcekle(this, 14);
            int y = Tema.Olcekle(this, 5);

            if (mesaj.Durum == MesajDurumu.Hata)
            {
                y = HataKarti(mesaj, x, genislik);
                mesaj.Yukseklik = Math.Max(y, avatar);
                return;
            }

            if (mesaj.Durum == MesajDurumu.Bekliyor && mesaj.Metin.Length == 0)
            {
                mesaj.NoktaKonumu = new Point(x, avatar / 2);
                mesaj.Yukseklik = avatar;
                return;
            }

            List<MetinBlogu> bloklar = MarkdownCozucu.Bloklara(mesaj.Metin);
            bool ilk = true;
            foreach (MetinBlogu blok in bloklar)
            {
                if (!ilk)
                {
                    y += blok.BoslukOnce ? Tema.Olcekle(this, 10) : Tema.Olcekle(this, 3);
                }
                ilk = false;
                y = BlokYerlestir(mesaj, blok, x, y, genislik);
            }

            if (mesaj.Durum == MesajDurumu.Yaziliyor)
            {
                mesaj.NoktaKonumu = new Point(x, y + Tema.Olcekle(this, 12));
                y += Tema.Olcekle(this, 22);
            }
            else if (mesaj.Durum == MesajDurumu.Hazir)
            {
                y = AltBilgi(mesaj, x, y + Tema.Olcekle(this, 8));
            }
            mesaj.Yukseklik = Math.Max(y, avatar);
        }

        private int BlokYerlestir(MesajGorunumu mesaj, MetinBlogu blok, int x, int y, int genislik)
        {
            int enGenis;
            switch (blok.Tur)
            {
                case BlokTuru.Kod:
                    return KodBlogu(mesaj, blok, x, y, genislik);
                case BlokTuru.Ayrac:
                    int ortaY = y + Tema.Olcekle(this, 8);
                    mesaj.Ogeler.Add(new CizimOgesi { Tur = CizimTuru.Cizgi, Alan = new Rectangle(x, ortaY, genislik, 0), Renk = Tema.HapKenar });
                    return ortaY + Tema.Olcekle(this, 8);
                case BlokTuru.Baslik:
                    float boyut = blok.Seviye == 1 ? 14f : blok.Seviye == 2 ? 12.5f : 11f;
                    return SatirlariDiz(MarkdownCozucu.Parcalara(blok.Metin), Tema.Yazi(boyut, true), Tema.MetinBirincil, x, y, genislik, mesaj.Ogeler, out enGenis);
                case BlokTuru.Madde:
                    Font yazi = Tema.Yazi(10.5f);
                    int isaretGenislik = Math.Max(Tema.Olcekle(this, 18), OlcuAl(blok.Isaret, yazi) + Tema.Olcekle(this, 8));
                    mesaj.Ogeler.Add(new CizimOgesi
                    {
                        Tur = CizimTuru.Yazi,
                        Alan = new Rectangle(x + Tema.Olcekle(this, 4), y, isaretGenislik, SatirYuksekligi(yazi)),
                        Metin = blok.Isaret,
                        Yazi = yazi,
                        Renk = Tema.MorAcik
                    });
                    return SatirlariDiz(MarkdownCozucu.Parcalara(blok.Metin), yazi, Tema.MetinBirincil, x + Tema.Olcekle(this, 4) + isaretGenislik, y,
                        genislik - isaretGenislik - Tema.Olcekle(this, 4), mesaj.Ogeler, out enGenis);
                default:
                    return SatirlariDiz(MarkdownCozucu.Parcalara(blok.Metin), Tema.Yazi(10.5f), Tema.MetinBirincil, x, y, genislik, mesaj.Ogeler, out enGenis);
            }
        }

        private int KodBlogu(MesajGorunumu mesaj, MetinBlogu blok, int x, int y, int genislik)
        {
            Font kod = Tema.KodYazisi(9.5f);
            Font kucuk = Tema.Yazi(8.5f);
            int pad = Tema.Olcekle(this, 14);
            int baslik = Tema.Olcekle(this, 32);
            int satirH = kod.Height + Tema.Olcekle(this, 3);
            int harf = Math.Max(1, OlcuAl("MMMMMMMMMM", kod) / 10);
            int sigan = Math.Max(10, (genislik - pad * 2) / harf);

            List<string> satirlar = new List<string>();
            foreach (string satir in blok.Metin.Split('\n'))
            {
                string kalan = satir.Replace("\t", "    ");
                if (kalan.Length == 0)
                {
                    satirlar.Add("");
                }
                while (kalan.Length > 0)
                {
                    int adet = Math.Min(sigan, kalan.Length);
                    satirlar.Add(kalan.Substring(0, adet));
                    kalan = kalan.Substring(adet);
                }
            }

            int yukseklik = baslik + pad / 2 + satirlar.Count * satirH + pad;
            mesaj.Ogeler.Add(new CizimOgesi
            {
                Tur = CizimTuru.Kutu,
                Alan = new Rectangle(x, y, genislik, yukseklik),
                Renk = Color.FromArgb(10, 7, 11),
                Kenar = Color.FromArgb(44, 36, 48),
                Yaricap = Tema.Olcekle(this, 12)
            });
            mesaj.Ogeler.Add(new CizimOgesi
            {
                Tur = CizimTuru.Cizgi,
                Alan = new Rectangle(x + 1, y + baslik, genislik - 2, 0),
                Renk = Color.FromArgb(34, 28, 37)
            });
            mesaj.Ogeler.Add(new CizimOgesi
            {
                Tur = CizimTuru.Yazi,
                Alan = new Rectangle(x + pad, y, genislik / 2, baslik),
                Metin = blok.Dil.Length > 0 ? blok.Dil : "kod",
                Yazi = kucuk,
                Renk = Tema.MetinSoluk
            });
            KopyaAlani kopya = new KopyaAlani
            {
                Alan = new Rectangle(x + genislik - pad - Tema.Olcekle(this, 86), y + Tema.Olcekle(this, 4), Tema.Olcekle(this, 86), baslik - Tema.Olcekle(this, 8)),
                Metin = blok.Metin,
                KodBlogu = true
            };
            mesaj.KopyaAlanlari.Add(kopya);

            int satirY = y + baslik + pad / 2;
            foreach (string satir in satirlar)
            {
                mesaj.Ogeler.Add(new CizimOgesi
                {
                    Tur = CizimTuru.Yazi,
                    Alan = new Rectangle(x + pad, satirY, genislik - pad * 2, satirH),
                    Metin = satir,
                    Yazi = kod,
                    Renk = Color.FromArgb(226, 220, 232)
                });
                satirY += satirH;
            }
            return y + yukseklik;
        }

        private int AltBilgi(MesajGorunumu mesaj, int x, int y)
        {
            int yukseklik = Tema.Olcekle(this, 26);
            KopyaAlani kopya = new KopyaAlani
            {
                Alan = new Rectangle(x - Tema.Olcekle(this, 6), y, Tema.Olcekle(this, 92), yukseklik),
                Metin = MarkdownCozucu.DuzMetin(mesaj.Metin),
                KodBlogu = false
            };
            mesaj.KopyaAlanlari.Add(kopya);
            if (mesaj.Bilgi.Length > 0)
            {
                mesaj.Ogeler.Add(new CizimOgesi
                {
                    Tur = CizimTuru.Yazi,
                    Alan = new Rectangle(kopya.Alan.Right + Tema.Olcekle(this, 6), y, Math.Max(0, mesaj.YerlesimGenisligi - kopya.Alan.Right), yukseklik),
                    Metin = mesaj.Bilgi,
                    Yazi = Tema.Yazi(8.5f),
                    Renk = Tema.MetinSoluk
                });
            }
            return y + yukseklik;
        }

        private int HataKarti(MesajGorunumu mesaj, int x, int genislik)
        {
            int pad = Tema.Olcekle(this, 14);
            List<CizimOgesi> icerik = new List<CizimOgesi>();
            int enGenis;
            int y = pad;
            icerik.Add(new CizimOgesi
            {
                Tur = CizimTuru.Ikon,
                Alan = new Rectangle(pad, y, Tema.Olcekle(this, 20), SatirYuksekligi(Tema.Yazi(10.5f, true))),
                Metin = "",
                Renk = Tema.Tehlike
            });
            y = SatirlariDiz(new List<MetinParcasi> { new MetinParcasi(mesaj.HataBasligi, true, false) }, Tema.Yazi(10.5f, true), Tema.Tehlike,
                pad + Tema.Olcekle(this, 26), y, genislik - pad * 2 - Tema.Olcekle(this, 26), icerik, out enGenis);
            y += Tema.Olcekle(this, 2);
            y = SatirlariDiz(MarkdownCozucu.Parcalara(mesaj.Metin), Tema.Yazi(9.75f), Tema.MetinIkincil, pad + Tema.Olcekle(this, 26), y,
                genislik - pad * 2 - Tema.Olcekle(this, 26), icerik, out enGenis);
            y += Tema.Olcekle(this, 10);
            Rectangle tekrar = new Rectangle(x + pad + Tema.Olcekle(this, 26), y, Tema.Olcekle(this, 104), Tema.Olcekle(this, 30));
            mesaj.TekrarAlani = tekrar;
            y += tekrar.Height + pad;

            mesaj.Ogeler.Add(new CizimOgesi
            {
                Tur = CizimTuru.Kutu,
                Alan = new Rectangle(x, 0, genislik, y),
                Renk = Color.FromArgb(40, 16, 22),
                Kenar = Color.FromArgb(92, 40, 48),
                Yaricap = Tema.Olcekle(this, 12)
            });
            foreach (CizimOgesi oge in icerik)
            {
                oge.Alan.Offset(x, 0);
                mesaj.Ogeler.Add(oge);
            }
            return y;
        }

        private int SatirYuksekligi(Font yazi)
        {
            return yazi.Height + Tema.Olcekle(this, 5);
        }

        private int OlcuAl(string metin, Font yazi)
        {
            Dictionary<string, int> tablo;
            if (!olculer.TryGetValue(yazi, out tablo))
            {
                tablo = new Dictionary<string, int>();
                olculer[yazi] = tablo;
            }
            int olcu;
            if (!tablo.TryGetValue(metin, out olcu))
            {
                if (metin.Trim().Length == 0)
                {
                    int bosluk = TextRenderer.MeasureText("a a", yazi, Size.Empty, TextFormatFlags.NoPadding).Width -
                        TextRenderer.MeasureText("aa", yazi, Size.Empty, TextFormatFlags.NoPadding).Width;
                    olcu = Math.Max(1, bosluk) * metin.Replace("\t", "    ").Length;
                }
                else
                {
                    olcu = TextRenderer.MeasureText(metin, yazi, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                }
                if (tablo.Count > 4000)
                {
                    tablo.Clear();
                }
                tablo[metin] = olcu;
            }
            return olcu;
        }

        private int SatirlariDiz(List<MetinParcasi> parcalar, Font normal, Color renk, int x, int y, int genislik, List<CizimOgesi> ogeler, out int enGenis)
        {
            Font kalin = Tema.Yazi(normal.Size, true);
            Font kod = Tema.KodYazisi(Math.Max(8f, normal.Size - 1f));
            int satirH = SatirYuksekligi(normal);
            int imlec = 0;
            enGenis = 0;
            bool satirBos = true;

            foreach (MetinParcasi parca in parcalar)
            {
                Font yazi = parca.Kod ? kod : parca.Kalin && !normal.Bold ? kalin : normal;
                Color parcaRengi = parca.Kod ? Color.FromArgb(232, 190, 255) : renk;
                int kodPay = parca.Kod ? Tema.Olcekle(this, 4) : 0;
                foreach (Match eslesme in Kelimeler.Matches(parca.Metin))
                {
                    string kelime = eslesme.Value;
                    bool bosluk = kelime.Trim().Length == 0;
                    if (bosluk && satirBos)
                    {
                        continue;
                    }
                    int olcu = OlcuAl(kelime, yazi) + kodPay * 2;
                    if (!bosluk && imlec > 0 && imlec + olcu > genislik)
                    {
                        y += satirH;
                        imlec = 0;
                        satirBos = true;
                    }
                    if (bosluk)
                    {
                        imlec += olcu;
                        continue;
                    }

                    while (olcu > genislik && kelime.Length > 1)
                    {
                        int adet = kelime.Length;
                        while (adet > 1 && OlcuAl(kelime.Substring(0, adet), yazi) + kodPay * 2 > genislik - imlec)
                        {
                            adet--;
                        }
                        ParcaEkle(ogeler, kelime.Substring(0, adet), yazi, parcaRengi, x + imlec, y, satirH, kodPay, parca.Kod);
                        enGenis = Math.Max(enGenis, imlec + OlcuAl(kelime.Substring(0, adet), yazi) + kodPay * 2);
                        kelime = kelime.Substring(adet);
                        y += satirH;
                        imlec = 0;
                        olcu = OlcuAl(kelime, yazi) + kodPay * 2;
                    }

                    ParcaEkle(ogeler, kelime, yazi, parcaRengi, x + imlec, y, satirH, kodPay, parca.Kod);
                    imlec += olcu;
                    enGenis = Math.Max(enGenis, imlec);
                    satirBos = false;
                }
            }
            return y + satirH;
        }

        private void ParcaEkle(List<CizimOgesi> ogeler, string metin, Font yazi, Color renk, int x, int y, int satirH, int kodPay, bool kod)
        {
            int genislik = OlcuAl(metin, yazi);
            if (kod)
            {
                int kutuH = yazi.Height + Tema.Olcekle(this, 2);
                ogeler.Add(new CizimOgesi
                {
                    Tur = CizimTuru.Kutu,
                    Alan = new Rectangle(x, y + (satirH - kutuH) / 2, genislik + kodPay * 2, kutuH),
                    Renk = Color.FromArgb(46, 34, 54),
                    Kenar = Color.Empty,
                    Yaricap = Tema.Olcekle(this, 5)
                });
            }
            ogeler.Add(new CizimOgesi
            {
                Tur = CizimTuru.Yazi,
                Alan = new Rectangle(x + kodPay, y, genislik + Tema.Olcekle(this, 2), satirH),
                Metin = metin,
                Yazi = yazi,
                Renk = renk
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Tema.Yumusat(g);
            float isik = 0.5f + 0.5f * (float)Math.Sin(evre);
            int sutunX;
            int sutunGenislik;
            Sutun(out sutunX, out sutunGenislik);

            foreach (MesajGorunumu mesaj in mesajlar)
            {
                int ustY = mesaj.Y - kaydirma;
                if (ustY + mesaj.Yukseklik + Tema.Olcekle(this, 20) < e.ClipRectangle.Top || ustY - Tema.Olcekle(this, 20) > e.ClipRectangle.Bottom)
                {
                    continue;
                }

                if (!mesaj.AvatarAlani.IsEmpty)
                {
                    Rectangle avatar = mesaj.AvatarAlani;
                    avatar.Offset(sutunX, ustY);
                    bool canli = mesaj.Durum == MesajDurumu.Bekliyor || mesaj.Durum == MesajDurumu.Yaziliyor;
                    Kure.Ciz(g, avatar, canli ? 0.5f + 0.5f * isik : 0.35f);
                }

                foreach (CizimOgesi oge in mesaj.Ogeler)
                {
                    Rectangle alan = oge.Alan;
                    alan.Offset(sutunX, ustY);
                    OgeCiz(g, oge, alan);
                }

                foreach (KopyaAlani kopya in mesaj.KopyaAlanlari)
                {
                    Rectangle alan = kopya.Alan;
                    alan.Offset(sutunX, ustY);
                    KopyaButonuCiz(g, kopya, alan);
                }

                if (!mesaj.TekrarAlani.IsEmpty)
                {
                    Rectangle alan = mesaj.TekrarAlani;
                    alan.Offset(sutunX, ustY);
                    HapCiz(g, alan, "", "Tekrar dene", Color.FromArgb(70, 30, 38), Tema.MetinBirincil);
                }

                if (mesaj.Durum == MesajDurumu.Bekliyor || mesaj.Durum == MesajDurumu.Yaziliyor)
                {
                    NoktalariCiz(g, new Point(mesaj.NoktaKonumu.X + sutunX, mesaj.NoktaKonumu.Y + ustY));
                }
            }

            KaydirmaCubugunuCiz(g);
        }

        private void OgeCiz(Graphics g, CizimOgesi oge, Rectangle alan)
        {
            switch (oge.Tur)
            {
                case CizimTuru.Kutu:
                    using (GraphicsPath yol = Tema.YuvarlakDikdortgen(new RectangleF(alan.X + 0.5f, alan.Y + 0.5f, alan.Width - 1, alan.Height - 1), oge.Yaricap))
                    {
                        using (SolidBrush firca = new SolidBrush(oge.Renk))
                        {
                            g.FillPath(firca, yol);
                        }
                        if (!oge.Kenar.IsEmpty)
                        {
                            using (Pen kalem = new Pen(oge.Kenar, 1f))
                            {
                                g.DrawPath(kalem, yol);
                            }
                        }
                    }
                    break;
                case CizimTuru.Cizgi:
                    using (Pen kalem = new Pen(oge.Renk, 1f))
                    {
                        g.DrawLine(kalem, alan.Left, alan.Top, alan.Right, alan.Top);
                    }
                    break;
                case CizimTuru.Ikon:
                    Tema.IkonCiz(g, oge.Metin, 10f, oge.Renk, alan);
                    break;
                default:
                    TextRenderer.DrawText(g, oge.Metin, oge.Yazi, alan, oge.Renk,
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    break;
            }
        }

        private void KopyaButonuCiz(Graphics g, KopyaAlani kopya, Rectangle alan)
        {
            bool yeni = (DateTime.Now - kopya.Kopyalandi).TotalSeconds < 2;
            Point fare = PointToClient(Cursor.Position);
            bool uzerinde = alan.Contains(fare) && ClientRectangle.Contains(fare);
            if (uzerinde)
            {
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Tema.Olcekle(this, 6)))
                using (SolidBrush firca = new SolidBrush(Tema.Uzerinde))
                {
                    g.FillPath(firca, yol);
                }
            }
            Color renk = yeni ? Tema.Basari : uzerinde ? Tema.MetinBirincil : Tema.MetinSoluk;
            int ikonAlani = Tema.Olcekle(this, 26);
            Tema.IkonCiz(g, yeni ? "" : "", 9.5f, renk, new Rectangle(alan.X + Tema.Olcekle(this, 2), alan.Y, ikonAlani, alan.Height));
            TextRenderer.DrawText(g, yeni ? "Kopyalandı" : "Kopyala", Tema.Yazi(8.5f), new Rectangle(alan.X + ikonAlani, alan.Y, alan.Width - ikonAlani, alan.Height), renk,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
        }

        private void HapCiz(Graphics g, Rectangle alan, string ikon, string yazi, Color dolgu, Color renk)
        {
            Point fare = PointToClient(Cursor.Position);
            Color zemin = alan.Contains(fare) ? Tema.Karistir(dolgu, Color.White, 0.1f) : dolgu;
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, alan.Height / 2f))
            using (SolidBrush firca = new SolidBrush(zemin))
            {
                g.FillPath(firca, yol);
            }
            int ikonAlani = Tema.Olcekle(this, 30);
            Tema.IkonCiz(g, ikon, 9f, renk, new Rectangle(alan.X + Tema.Olcekle(this, 4), alan.Y, ikonAlani, alan.Height));
            TextRenderer.DrawText(g, yazi, Tema.Yazi(9f), new Rectangle(alan.X + ikonAlani, alan.Y, alan.Width - ikonAlani, alan.Height), renk,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
        }

        private void NoktalariCiz(Graphics g, Point konum)
        {
            int cap = Tema.Olcekle(this, 7);
            int aralik = Tema.Olcekle(this, 6);
            for (int i = 0; i < 3; i++)
            {
                float dalga = 0.5f + 0.5f * (float)Math.Sin(evre * 1.6f - i * 0.9f);
                int alfa = (int)(70 + 185 * dalga);
                using (SolidBrush firca = new SolidBrush(Color.FromArgb(alfa, Tema.MorAcik)))
                {
                    g.FillEllipse(firca, konum.X + i * (cap + aralik), konum.Y - cap / 2f - dalga * Tema.Olcekle(this, 2), cap, cap);
                }
            }
        }

        private Rectangle TutamacAlani()
        {
            if (icerikYuksekligi <= Height || Height <= 0)
            {
                return Rectangle.Empty;
            }
            int genislik = Tema.Olcekle(this, tutamacUzerinde || tutamacSurukleniyor ? 8 : 5);
            int boy = Math.Max(Tema.Olcekle(this, 40), Height * Height / icerikYuksekligi);
            int y = (int)((Height - boy) * (kaydirma / (float)EnFazlaKaydirma()));
            return new Rectangle(Width - genislik - Tema.Olcekle(this, 6), y, genislik, boy);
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

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Kaydir(-e.Delta / 120 * Tema.Olcekle(this, 60));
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
                    return true;
                default:
                    return base.IsInputKey(tus);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Up:
                    Kaydir(-Tema.Olcekle(this, 40));
                    break;
                case Keys.Down:
                    Kaydir(Tema.Olcekle(this, 40));
                    break;
                case Keys.PageUp:
                    Kaydir(-Height + Tema.Olcekle(this, 40));
                    break;
                case Keys.PageDown:
                    Kaydir(Height - Tema.Olcekle(this, 40));
                    break;
                case Keys.Home:
                    Kaydir(-kaydirma);
                    break;
                case Keys.End:
                    EnAltaKaydir();
                    break;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            Rectangle tutamac = TutamacAlani();
            if (e.Button == MouseButtons.Left && !tutamac.IsEmpty && e.X >= tutamac.X - Tema.Olcekle(this, 6))
            {
                if (tutamac.Contains(e.X, e.Y) || (e.Y >= tutamac.Top && e.Y <= tutamac.Bottom))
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

            bool yeniTutamac = !TutamacAlani().IsEmpty && e.X >= Width - Tema.Olcekle(this, 20);
            if (yeniTutamac != tutamacUzerinde)
            {
                tutamacUzerinde = yeniTutamac;
            }
            Cursor = TiklanabilirAlan(e.Location) != null || yeniTutamac ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            tutamacUzerinde = false;
            Invalidate();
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

            MesajGorunumu mesaj = KonumdakiMesaj(e.Location);
            if (e.Button == MouseButtons.Right && mesaj != null && mesaj.Durum != MesajDurumu.Bekliyor)
            {
                sagTiklanan = mesaj;
                menu.Show(this, e.Location);
                return;
            }
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            object hedef = TiklanabilirAlan(e.Location);
            KopyaAlani kopya = hedef as KopyaAlani;
            if (kopya != null)
            {
                PanoyaKopyala(kopya.Metin);
                kopya.Kopyalandi = DateTime.Now;
                zamanlayici.Enabled = true;
                Invalidate();
            }
            else if (hedef is MesajGorunumu tekrar)
            {
                TekrarDeneIstendi?.Invoke(this, tekrar);
            }
        }

        private MesajGorunumu KonumdakiMesaj(Point konum)
        {
            int y = konum.Y + kaydirma;
            return mesajlar.FirstOrDefault(m => y >= m.Y - Tema.Olcekle(this, 8) && y <= m.Y + m.Yukseklik + Tema.Olcekle(this, 8));
        }

        private object TiklanabilirAlan(Point konum)
        {
            MesajGorunumu mesaj = KonumdakiMesaj(konum);
            if (mesaj == null)
            {
                return null;
            }
            int sutunX;
            int sutunGenislik;
            Sutun(out sutunX, out sutunGenislik);
            Point yerel = new Point(konum.X - sutunX, konum.Y + kaydirma - mesaj.Y);
            foreach (KopyaAlani kopya in mesaj.KopyaAlanlari)
            {
                if (kopya.Alan.Contains(yerel))
                {
                    return kopya;
                }
            }
            if (mesaj.TekrarAlani.Contains(yerel))
            {
                return mesaj;
            }
            return null;
        }

        private void MesajiKopyala(MesajGorunumu mesaj)
        {
            if (mesaj != null)
            {
                PanoyaKopyala(mesaj.Rol == MesajRolu.Kullanici ? mesaj.Metin : MarkdownCozucu.DuzMetin(mesaj.Metin));
            }
        }

        private static void PanoyaKopyala(string metin)
        {
            if (string.IsNullOrEmpty(metin))
            {
                return;
            }
            try
            {
                Clipboard.SetText(metin);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
            }
        }

        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            evre += 0.22f;
            if (evre > Math.PI * 200)
            {
                evre = 0;
            }
            bool canli = mesajlar.Any(m => m.Durum == MesajDurumu.Bekliyor || m.Durum == MesajDurumu.Yaziliyor);
            bool kopyaVar = mesajlar.Any(m => m.KopyaAlanlari.Any(k => (DateTime.Now - k.Kopyalandi).TotalSeconds < 2));
            if (!canli && !kopyaVar)
            {
                zamanlayici.Enabled = false;
            }
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                zamanlayici.Dispose();
                menu.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
