namespace SohbetBotu.Modeller
{
    public class OllamaModeli
    {
        public OllamaModeli(string ad, long boyut, string parametreBoyutu)
        {
            Ad = ad;
            Boyut = boyut;
            ParametreBoyutu = parametreBoyutu ?? "";
        }

        public string Ad { get; }
        public long Boyut { get; }
        public string ParametreBoyutu { get; }

        public string BoyutYazisi
        {
            get { return (Boyut / 1024d / 1024d / 1024d).ToString("0.0") + " GB"; }
        }

        public override string ToString()
        {
            return ParametreBoyutu.Length > 0 ? Ad + "  ·  " + ParametreBoyutu : Ad;
        }
    }
}
