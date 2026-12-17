using System;

namespace SohbetBotu.Modeller
{
    public enum SohbetHataTuru
    {
        BaglantiYok,
        ModelYok,
        ZamanAsimi,
        GecersizYanit,
        Servis
    }

    public class SohbetHatasi : Exception
    {
        public SohbetHatasi(SohbetHataTuru tur, string mesaj, Exception icHata = null) : base(mesaj, icHata)
        {
            Tur = tur;
        }

        public SohbetHataTuru Tur { get; }

        public string Baslik
        {
            get
            {
                switch (Tur)
                {
                    case SohbetHataTuru.BaglantiYok:
                        return "Ollama'ya bağlanılamadı";
                    case SohbetHataTuru.ModelYok:
                        return "Model bulunamadı";
                    case SohbetHataTuru.ZamanAsimi:
                        return "Zaman aşımı";
                    case SohbetHataTuru.GecersizYanit:
                        return "Anlaşılamayan yanıt";
                    default:
                        return "Servis hatası";
                }
            }
        }
    }
}
