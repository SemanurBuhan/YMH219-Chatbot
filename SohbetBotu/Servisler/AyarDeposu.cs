using System;
using System.IO;
using System.Text;
using System.Text.Json;
using SohbetBotu.Modeller;

namespace SohbetBotu.Servisler
{
    public static class AyarDeposu
    {
        private static readonly JsonSerializerOptions Bicim = new JsonSerializerOptions { WriteIndented = true };

        public static string Klasor
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SohbetBotu"); }
        }

        private static string Dosya
        {
            get { return Path.Combine(Klasor, "ayarlar.json"); }
        }

        public static Ayarlar Yukle()
        {
            try
            {
                if (File.Exists(Dosya))
                {
                    Ayarlar ayarlar = JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(Dosya, Encoding.UTF8));
                    if (ayarlar != null)
                    {
                        if (string.IsNullOrWhiteSpace(ayarlar.OllamaAdresi))
                        {
                            ayarlar.OllamaAdresi = Ayarlar.VarsayilanAdres;
                        }
                        ayarlar.Sicaklik = Math.Max(0, Math.Min(2, ayarlar.Sicaklik));
                        ayarlar.BaglamSiniri = Math.Max(Ayarlar.KisaHafiza, Math.Min(Ayarlar.UzunHafiza, ayarlar.BaglamSiniri));
                        return ayarlar;
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
            }
            return new Ayarlar();
        }

        public static bool Kaydet(Ayarlar ayarlar)
        {
            try
            {
                Directory.CreateDirectory(Klasor);
                File.WriteAllText(Dosya, JsonSerializer.Serialize(ayarlar, Bicim), Encoding.UTF8);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
