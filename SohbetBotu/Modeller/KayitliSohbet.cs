using System;
using System.Collections.Generic;
using System.Text;

namespace SohbetBotu.Modeller
{
    public class KayitliSohbet
    {
        private const int BaslikSiniri = 40;
        private const int OnIzlemeSiniri = 110;

        public KayitliSohbet()
        {
            Id = Guid.NewGuid().ToString("N");
            Olusturma = DateTime.Now;
            Guncelleme = Olusturma;
            Baslik = "Yeni sohbet";
            RolAdi = "";
            Model = "";
            Mesajlar = new List<SohbetMesaji>();
        }

        public string Id { get; set; }
        public string Baslik { get; set; }
        public DateTime Olusturma { get; set; }
        public DateTime Guncelleme { get; set; }
        public string RolAdi { get; set; }
        public string Model { get; set; }
        public List<SohbetMesaji> Mesajlar { get; set; }

        public static string BaslikUret(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return "Yeni sohbet";
            }

            string secilen = "";
            foreach (string satir in metin.Split('\n'))
            {
                string temiz = satir.Trim().TrimStart('#', '*', '`', '-', '>', ' ');
                if (temiz.Length > 0)
                {
                    secilen = temiz;
                    break;
                }
            }
            return Kisalt(Duzlestir(secilen), BaslikSiniri, "Yeni sohbet");
        }

        public string OnIzleme()
        {
            for (int i = Mesajlar.Count - 1; i >= 0; i--)
            {
                if (Mesajlar[i].Rol == MesajRolu.Asistan && Mesajlar[i].Icerik.Trim().Length > 0)
                {
                    return Kisalt(Duzlestir(Mesajlar[i].Icerik), OnIzlemeSiniri, "");
                }
            }
            for (int i = Mesajlar.Count - 1; i >= 0; i--)
            {
                if (Mesajlar[i].Icerik.Trim().Length > 0)
                {
                    return Kisalt(Duzlestir(Mesajlar[i].Icerik), OnIzlemeSiniri, "");
                }
            }
            return "";
        }

        private static string Duzlestir(string metin)
        {
            StringBuilder sonuc = new StringBuilder();
            bool bosluk = false;
            foreach (char harf in metin)
            {
                if (char.IsWhiteSpace(harf))
                {
                    bosluk = sonuc.Length > 0;
                    continue;
                }
                if (harf == '`' || harf == '*' || harf == '#')
                {
                    continue;
                }
                if (bosluk)
                {
                    sonuc.Append(' ');
                    bosluk = false;
                }
                sonuc.Append(harf);
            }
            return sonuc.ToString();
        }

        private static string Kisalt(string metin, int sinir, string bosYerine)
        {
            if (metin.Length == 0)
            {
                return bosYerine;
            }
            if (metin.Length <= sinir)
            {
                return metin;
            }
            return metin.Substring(0, sinir).TrimEnd() + "…";
        }
    }
}
