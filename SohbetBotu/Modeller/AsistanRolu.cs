namespace SohbetBotu.Modeller
{
    public class AsistanRolu
    {
        public AsistanRolu(string ad, string ikon, string aciklama, string talimat)
        {
            Ad = ad;
            Ikon = ikon;
            Aciklama = aciklama;
            Talimat = talimat;
        }

        public string Ad { get; }
        public string Ikon { get; }
        public string Aciklama { get; }
        public string Talimat { get; }

        public override string ToString()
        {
            return Ad;
        }
    }
}
