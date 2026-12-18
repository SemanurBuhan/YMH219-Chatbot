using System;

namespace SohbetBotu.Modeller
{
    public class YanitOzeti
    {
        public string Metin { get; set; } = "";
        public int TokenSayisi { get; set; }
        public TimeSpan UretimSuresi { get; set; }
        public TimeSpan ToplamSure { get; set; }
        public string BitisNedeni { get; set; } = "";

        public double TokenHizi
        {
            get { return UretimSuresi.TotalSeconds > 0 ? TokenSayisi / UretimSuresi.TotalSeconds : 0; }
        }

        public bool UzunlukSinirindaKesildi
        {
            get { return BitisNedeni == "length"; }
        }
    }
}
