using System;
using System.Collections.Generic;

namespace SohbetBotu.Modeller
{
    public class Konusma
    {
        public const int VarsayilanBaglamSiniri = 24000;
        private const int TamGidenMesajSayisi = 8;
        private const int KisaltmaUzunlugu = 1500;
        private const int KorunanIlkMesajSayisi = 2;

        public Konusma()
        {
            Mesajlar = new List<SohbetMesaji>();
            SistemTalimati = "";
            Olusturma = DateTime.Now;
        }

        public List<SohbetMesaji> Mesajlar { get; set; }
        public string SistemTalimati { get; set; }
        public string KayitId { get; set; }
        public bool Silindi { get; set; }
        public DateTime Olusturma { get; set; }

        public bool KaydedilecekMiMi
        {
            get
            {
                foreach (SohbetMesaji mesaj in Mesajlar)
                {
                    if (mesaj.Rol == MesajRolu.Kullanici)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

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
            int ilkSecilen = Mesajlar.Count;

            for (int i = Mesajlar.Count - 1; i >= 0; i--)
            {
                SohbetMesaji mesaj = Mesajlar[i];
                if (mesaj.Rol == MesajRolu.Sistem)
                {
                    continue;
                }

                bool eski = Mesajlar.Count - 1 - i >= TamGidenMesajSayisi;
                string icerik = eski ? Kisalt(mesaj) : mesaj.Icerik;
                if (secilenler.Count > 0 && toplam + icerik.Length > karakterSiniri)
                {
                    break;
                }
                secilenler.Insert(0, new SohbetMesaji(mesaj.Rol, icerik));
                toplam += icerik.Length;
                ilkSecilen = i;
            }

            int korunan = 0;
            for (int i = 0; i < ilkSecilen && korunan < KorunanIlkMesajSayisi; i++)
            {
                SohbetMesaji mesaj = Mesajlar[i];
                if (mesaj.Rol != MesajRolu.Kullanici)
                {
                    continue;
                }
                secilenler.Insert(korunan, new SohbetMesaji(mesaj.Rol, Kisalt(mesaj)));
                korunan++;
            }

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
            {
                secilenler.Insert(0, new SohbetMesaji(MesajRolu.Sistem, SistemTalimati.Trim()));
            }
            return secilenler;
        }

        private static string Kisalt(SohbetMesaji mesaj)
        {
            int sinir = mesaj.Rol == MesajRolu.Kullanici ? KisaltmaUzunlugu * 2 : KisaltmaUzunlugu;
            if (mesaj.Icerik.Length <= sinir)
            {
                return mesaj.Icerik;
            }
            return mesaj.Icerik.Substring(0, sinir).TrimEnd() + " …(kısaltıldı)";
        }
    }
}
