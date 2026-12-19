using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using SohbetBotu.Modeller;

namespace SohbetBotu.Servisler
{
    public static class SohbetDeposu
    {
        private const int SurumNo = 1;
        private static readonly JsonSerializerOptions Bicim = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        private static string klasor;

        public static string Klasor
        {
            get
            {
                if (klasor != null)
                {
                    return klasor;
                }
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SohbetBotu", "Sohbetler");
            }
            set { klasor = value; }
        }

        public static bool Kaydet(KayitliSohbet sohbet)
        {
            try
            {
                Directory.CreateDirectory(Klasor);
                string hedef = DosyaYolu(sohbet.Id);
                string gecici = hedef + ".tmp";
                File.WriteAllText(gecici, JsonSerializer.Serialize(DosyayaCevir(sohbet), Bicim), Encoding.UTF8);
                File.Move(gecici, hedef, true);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public static KayitliSohbet Bul(string id)
        {
            if (!IdGecerliMi(id) || !File.Exists(DosyaYolu(id)))
            {
                return null;
            }
            try
            {
                KayitliSohbet sohbet = DosyadanOku(DosyaYolu(id));
                sohbet.Id = id;
                return sohbet;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            {
                return null;
            }
        }

        public static List<KayitliSohbet> Listele()
        {
            List<KayitliSohbet> liste = new List<KayitliSohbet>();
            if (!Directory.Exists(Klasor))
            {
                return liste;
            }
            try
            {
                foreach (string yol in Directory.GetFiles(Klasor, "*.json"))
                {
                    string id = Path.GetFileNameWithoutExtension(yol);
                    KayitliSohbet sohbet = IdGecerliMi(id) ? Bul(id) : null;
                    if (sohbet != null)
                    {
                        liste.Add(sohbet);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
            }
            return liste.OrderByDescending(s => s.Guncelleme).ToList();
        }

        public static bool Sil(string id)
        {
            try
            {
                if (IdGecerliMi(id) && File.Exists(DosyaYolu(id)))
                {
                    File.Delete(DosyaYolu(id));
                }
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public static int TumunuSil()
        {
            int silinen = 0;
            foreach (KayitliSohbet sohbet in Listele())
            {
                if (Sil(sohbet.Id))
                {
                    silinen++;
                }
            }
            return silinen;
        }

        public static KayitliSohbet IceAktar(string yol)
        {
            KayitliSohbet sohbet = DosyadanOku(yol);
            sohbet.Id = Guid.NewGuid().ToString("N");
            sohbet.Guncelleme = DateTime.Now;
            return sohbet;
        }

        public static void DisaAktar(string yol, KayitliSohbet sohbet)
        {
            string uzanti = Path.GetExtension(yol).ToLowerInvariant();
            string icerik;
            if (uzanti == ".json")
            {
                icerik = JsonSerializer.Serialize(DosyayaCevir(sohbet), Bicim);
            }
            else if (uzanti == ".md")
            {
                icerik = MarkdownYaz(sohbet);
            }
            else
            {
                icerik = MetinYaz(sohbet);
            }
            File.WriteAllText(yol, icerik, new UTF8Encoding(true));
        }

        public static string MarkdownYaz(KayitliSohbet sohbet)
        {
            StringBuilder yazi = new StringBuilder();
            yazi.Append("# ").Append(sohbet.Baslik).Append("\r\n\r\n");
            yazi.Append(BilgiSatirlari(sohbet, "- ", "\r\n")).Append("\r\n---\r\n\r\n");
            foreach (SohbetMesaji mesaj in sohbet.Mesajlar)
            {
                yazi.Append("### ").Append(mesaj.Rol == MesajRolu.Kullanici ? "Sen" : "divcap").Append("\r\n\r\n");
                yazi.Append(mesaj.Icerik.Trim()).Append("\r\n\r\n");
            }
            return yazi.ToString();
        }

        public static string MetinYaz(KayitliSohbet sohbet)
        {
            StringBuilder yazi = new StringBuilder();
            yazi.Append(sohbet.Baslik).Append("\r\n");
            yazi.Append(BilgiSatirlari(sohbet, "", "\r\n")).Append("\r\n");
            foreach (SohbetMesaji mesaj in sohbet.Mesajlar)
            {
                yazi.Append(mesaj.Rol == MesajRolu.Kullanici ? "Sen:" : "divcap:").Append("\r\n");
                yazi.Append(mesaj.Icerik.Trim()).Append("\r\n\r\n");
            }
            return yazi.ToString();
        }

        private static string BilgiSatirlari(KayitliSohbet sohbet, string onEk, string sonEk)
        {
            StringBuilder yazi = new StringBuilder();
            yazi.Append(onEk).Append("Tarih: ").Append(sohbet.Olusturma.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)).Append(sonEk);
            if (!string.IsNullOrWhiteSpace(sohbet.RolAdi))
            {
                yazi.Append(onEk).Append("Rol: ").Append(sohbet.RolAdi).Append(sonEk);
            }
            if (!string.IsNullOrWhiteSpace(sohbet.Model))
            {
                yazi.Append(onEk).Append("Model: ").Append(sohbet.Model).Append(sonEk);
            }
            return yazi.ToString();
        }

        private static string DosyaYolu(string id)
        {
            return Path.Combine(Klasor, id + ".json");
        }

        private static bool IdGecerliMi(string id)
        {
            return !string.IsNullOrEmpty(id) && id.Length <= 64 && id.All(h => char.IsLetterOrDigit(h) && h < 128);
        }

        private static KayitliSohbet DosyadanOku(string yol)
        {
            try
            {
                SohbetDosyasi dosya = JsonSerializer.Deserialize<SohbetDosyasi>(File.ReadAllText(yol, Encoding.UTF8));
                if (dosya == null || dosya.Mesajlar == null)
                {
                    throw new InvalidDataException("Dosya bir sohbet dosyası gibi görünmüyor.");
                }
                return DosyadanCevir(dosya);
            }
            catch (JsonException)
            {
                throw new InvalidDataException("Dosya okunamadı. Bozuk ya da farklı biçimde olabilir.");
            }
        }

        private static SohbetDosyasi DosyayaCevir(KayitliSohbet sohbet)
        {
            return new SohbetDosyasi
            {
                Surum = SurumNo,
                Id = sohbet.Id,
                Baslik = sohbet.Baslik,
                Olusturma = sohbet.Olusturma,
                Guncelleme = sohbet.Guncelleme,
                Rol = sohbet.RolAdi,
                Model = sohbet.Model,
                Mesajlar = sohbet.Mesajlar.Select(m => new MesajDosyasi
                {
                    Rol = m.OllamaRolu,
                    Icerik = m.Icerik,
                    Zaman = m.Zaman
                }).ToList()
            };
        }

        private static KayitliSohbet DosyadanCevir(SohbetDosyasi dosya)
        {
            KayitliSohbet sohbet = new KayitliSohbet();
            sohbet.Id = dosya.Id ?? sohbet.Id;
            sohbet.Olusturma = dosya.Olusturma == default(DateTime) ? DateTime.Now : dosya.Olusturma;
            sohbet.Guncelleme = dosya.Guncelleme == default(DateTime) ? sohbet.Olusturma : dosya.Guncelleme;
            sohbet.RolAdi = dosya.Rol ?? "";
            sohbet.Model = dosya.Model ?? "";
            foreach (MesajDosyasi m in dosya.Mesajlar)
            {
                if (m == null || string.IsNullOrEmpty(m.Icerik))
                {
                    continue;
                }
                MesajRolu rol;
                if (m.Rol == "user")
                {
                    rol = MesajRolu.Kullanici;
                }
                else if (m.Rol == "assistant")
                {
                    rol = MesajRolu.Asistan;
                }
                else
                {
                    continue;
                }
                sohbet.Mesajlar.Add(new SohbetMesaji(rol, m.Icerik) { Zaman = m.Zaman == default(DateTime) ? sohbet.Olusturma : m.Zaman });
            }
            SohbetMesaji ilk = sohbet.Mesajlar.FirstOrDefault(m => m.Rol == MesajRolu.Kullanici);
            sohbet.Baslik = string.IsNullOrWhiteSpace(dosya.Baslik) ? KayitliSohbet.BaslikUret(ilk == null ? "" : ilk.Icerik) : dosya.Baslik;
            return sohbet;
        }

        private class SohbetDosyasi
        {
            public int Surum { get; set; }
            public string Id { get; set; }
            public string Baslik { get; set; }
            public DateTime Olusturma { get; set; }
            public DateTime Guncelleme { get; set; }
            public string Rol { get; set; }
            public string Model { get; set; }
            public List<MesajDosyasi> Mesajlar { get; set; }
        }

        private class MesajDosyasi
        {
            public string Rol { get; set; }
            public string Icerik { get; set; }
            public DateTime Zaman { get; set; }
        }
    }
}
