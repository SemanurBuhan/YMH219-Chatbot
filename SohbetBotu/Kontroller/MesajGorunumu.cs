using System;
using System.Collections.Generic;
using System.Drawing;
using SohbetBotu.Modeller;

namespace SohbetBotu.Kontroller
{
    public enum MesajDurumu
    {
        Hazir,
        Bekliyor,
        Yaziliyor,
        Hata
    }

    public class MesajGorunumu
    {
        internal readonly List<CizimOgesi> Ogeler = new List<CizimOgesi>();
        internal readonly List<KopyaAlani> KopyaAlanlari = new List<KopyaAlani>();

        public MesajGorunumu(MesajRolu rol, string metin, MesajDurumu durum)
        {
            Rol = rol;
            Metin = metin ?? "";
            Durum = durum;
            Bilgi = "";
            HataBasligi = "";
        }

        public MesajRolu Rol { get; }
        public string Metin { get; set; }
        public MesajDurumu Durum { get; set; }
        public string Bilgi { get; set; }
        public string HataBasligi { get; set; }
        public object Etiket { get; set; }

        internal int Y { get; set; }
        internal int Yukseklik { get; set; }
        internal bool Gecersiz { get; set; } = true;
        internal int YerlesimGenisligi { get; set; }
        internal Rectangle TekrarAlani { get; set; }
        internal Rectangle AvatarAlani { get; set; }
        internal Point NoktaKonumu { get; set; }
    }

    internal enum CizimTuru
    {
        Yazi,
        Kutu,
        Cizgi,
        Ikon
    }

    internal class CizimOgesi
    {
        public CizimTuru Tur;
        public Rectangle Alan;
        public string Metin;
        public Font Yazi;
        public Color Renk;
        public Color Kenar;
        public int Yaricap;
    }

    internal class KopyaAlani
    {
        public Rectangle Alan;
        public string Metin;
        public DateTime Kopyalandi = DateTime.MinValue;
        public bool KodBlogu;
    }
}
