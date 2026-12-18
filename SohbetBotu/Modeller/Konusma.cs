using System;
using System.Collections.Generic;

namespace SohbetBotu.Modeller
{
    public class Konusma
    {
        public const int VarsayilanBaglamSiniri = 12000;

        public Konusma()
        {
            Mesajlar = new List<SohbetMesaji>();
            SistemTalimati = "";
        }

        public List<SohbetMesaji> Mesajlar { get; set; }
        public string SistemTalimati { get; set; }

        public void Ekle(SohbetMesaji mesaj)
        {
            Mesajlar.Add(mesaj);
        }

        public void Temizle()
        {
            Mesajlar.Clear();
        }

        public List<SohbetMesaji> BaglamiHazirla(int karakterSiniri = VarsayilanBaglamSiniri)
        {
            List<SohbetMesaji> secilenler = new List<SohbetMesaji>();
            int toplam = 0;
            for (int i = Mesajlar.Count - 1; i >= 0; i--)
            {
                SohbetMesaji mesaj = Mesajlar[i];
                if (mesaj.Rol == MesajRolu.Sistem)
                {
                    continue;
                }
                int uzunluk = mesaj.Icerik.Length;
                if (secilenler.Count > 0 && toplam + uzunluk > karakterSiniri)
                {
                    break;
                }
                secilenler.Insert(0, mesaj);
                toplam += uzunluk;
            }

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
            {
                secilenler.Insert(0, new SohbetMesaji(MesajRolu.Sistem, SistemTalimati.Trim()));
            }
            return secilenler;
        }
    }
}
