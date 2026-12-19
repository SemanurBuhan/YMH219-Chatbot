namespace SohbetBotu.Modeller
{
    public class Ayarlar
    {
        public const string VarsayilanAdres = "http://localhost:11434";
        public const double NetSicaklik = 0.2;
        public const double DengeliSicaklik = 0.7;
        public const double YaraticiSicaklik = 1.1;
        public const int KisaHafiza = 8000;
        public const int NormalHafiza = 24000;
        public const int UzunHafiza = 48000;

        public string OllamaAdresi { get; set; } = VarsayilanAdres;
        public string Model { get; set; } = "";
        public string Rol { get; set; } = "";
        public string OzelTalimat { get; set; } = "";
        public double Sicaklik { get; set; } = DengeliSicaklik;
        public int BaglamSiniri { get; set; } = NormalHafiza;
        public bool KenarDar { get; set; }

        public string YanitTarzi
        {
            get { return Sicaklik <= 0.35 ? "Net" : Sicaklik >= 1.0 ? "Yaratıcı" : "Dengeli"; }
        }

        public string HafizaAdi
        {
            get { return BaglamSiniri <= KisaHafiza ? "Kısa" : BaglamSiniri >= UzunHafiza ? "Uzun" : "Normal"; }
        }

        public int BaglamUzunlugu
        {
            get { return BaglamSiniri <= KisaHafiza ? 8192 : BaglamSiniri >= UzunHafiza ? 32768 : 16384; }
        }
    }
}
