using System;
using System.Collections.Generic;
using System.Text;

namespace SohbetBotu.Arayuz
{
    public enum BlokTuru
    {
        Paragraf,
        Baslik,
        Madde,
        Kod,
        Ayrac
    }

    public class MetinBlogu
    {
        public BlokTuru Tur { get; set; }
        public string Metin { get; set; } = "";
        public string Isaret { get; set; } = "";
        public string Dil { get; set; } = "";
        public int Seviye { get; set; }
        public bool BoslukOnce { get; set; }
    }

    public class MetinParcasi
    {
        public MetinParcasi(string metin, bool kalin, bool kod)
        {
            Metin = metin;
            Kalin = kalin;
            Kod = kod;
        }

        public string Metin { get; }
        public bool Kalin { get; }
        public bool Kod { get; }
    }

    public static class MarkdownCozucu
    {
        public static List<MetinBlogu> Bloklara(string metin)
        {
            List<MetinBlogu> bloklar = new List<MetinBlogu>();
            string[] satirlar = (metin ?? "").Replace("\r\n", "\n").Split('\n');
            bool boslukVar = false;
            int i = 0;
            while (i < satirlar.Length)
            {
                string satir = satirlar[i];
                string kirpik = satir.Trim();

                if (kirpik.StartsWith("```"))
                {
                    string dil = kirpik.Substring(3).Trim();
                    StringBuilder kod = new StringBuilder();
                    i++;
                    while (i < satirlar.Length && !satirlar[i].Trim().StartsWith("```"))
                    {
                        if (kod.Length > 0)
                        {
                            kod.Append('\n');
                        }
                        kod.Append(satirlar[i].TrimEnd());
                        i++;
                    }
                    i++;
                    bloklar.Add(new MetinBlogu { Tur = BlokTuru.Kod, Metin = kod.ToString(), Dil = dil, BoslukOnce = true });
                    boslukVar = true;
                    continue;
                }

                if (kirpik.Length == 0)
                {
                    boslukVar = bloklar.Count > 0;
                    i++;
                    continue;
                }

                MetinBlogu blok = SatiriCoz(kirpik);
                blok.BoslukOnce = boslukVar || blok.Tur == BlokTuru.Baslik;
                bloklar.Add(blok);
                boslukVar = false;
                i++;
            }
            return bloklar;
        }

        private static MetinBlogu SatiriCoz(string satir)
        {
            if (satir == "---" || satir == "***" || satir == "___")
            {
                return new MetinBlogu { Tur = BlokTuru.Ayrac };
            }

            int seviye = 0;
            while (seviye < satir.Length && seviye < 6 && satir[seviye] == '#')
            {
                seviye++;
            }
            if (seviye > 0 && seviye < satir.Length && satir[seviye] == ' ')
            {
                return new MetinBlogu { Tur = BlokTuru.Baslik, Seviye = Math.Min(seviye, 3), Metin = satir.Substring(seviye + 1).Trim() };
            }

            if ((satir.StartsWith("- ") || satir.StartsWith("* ") || satir.StartsWith("+ ")) && satir.Length > 2)
            {
                return new MetinBlogu { Tur = BlokTuru.Madde, Isaret = "•", Metin = satir.Substring(2).Trim() };
            }

            int rakam = 0;
            while (rakam < satir.Length && char.IsDigit(satir[rakam]))
            {
                rakam++;
            }
            if (rakam > 0 && rakam < 4 && rakam + 1 < satir.Length && (satir[rakam] == '.' || satir[rakam] == ')') && satir[rakam + 1] == ' ')
            {
                return new MetinBlogu { Tur = BlokTuru.Madde, Isaret = satir.Substring(0, rakam) + ".", Metin = satir.Substring(rakam + 2).Trim() };
            }

            return new MetinBlogu { Tur = BlokTuru.Paragraf, Metin = satir };
        }

        public static List<MetinParcasi> Parcalara(string metin)
        {
            List<MetinParcasi> parcalar = new List<MetinParcasi>();
            StringBuilder birikim = new StringBuilder();
            bool kalin = false;
            bool kod = false;
            int i = 0;
            while (i < metin.Length)
            {
                if (!kod && i + 1 < metin.Length && metin[i] == '*' && metin[i + 1] == '*')
                {
                    Ekle(parcalar, birikim, kalin, kod);
                    kalin = !kalin;
                    i += 2;
                    continue;
                }
                if (metin[i] == '`')
                {
                    Ekle(parcalar, birikim, kalin, kod);
                    kod = !kod;
                    i++;
                    continue;
                }
                birikim.Append(metin[i]);
                i++;
            }
            Ekle(parcalar, birikim, kalin, kod);
            return parcalar;
        }

        private static void Ekle(List<MetinParcasi> parcalar, StringBuilder birikim, bool kalin, bool kod)
        {
            if (birikim.Length > 0)
            {
                parcalar.Add(new MetinParcasi(birikim.ToString(), kalin, kod));
                birikim.Clear();
            }
        }

        public static string DuzMetin(string metin)
        {
            StringBuilder sonuc = new StringBuilder();
            foreach (MetinBlogu blok in Bloklara(metin))
            {
                if (sonuc.Length > 0)
                {
                    sonuc.Append(blok.BoslukOnce ? "\n\n" : "\n");
                }
                switch (blok.Tur)
                {
                    case BlokTuru.Kod:
                        sonuc.Append(blok.Metin);
                        break;
                    case BlokTuru.Madde:
                        sonuc.Append(blok.Isaret + " " + blok.Metin.Replace("**", "").Replace("`", ""));
                        break;
                    case BlokTuru.Ayrac:
                        sonuc.Append("---");
                        break;
                    default:
                        sonuc.Append(blok.Metin.Replace("**", "").Replace("`", ""));
                        break;
                }
            }
            return sonuc.ToString();
        }
    }
}
