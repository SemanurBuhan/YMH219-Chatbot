using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SohbetBotu.Modeller;

namespace SohbetBotu.Servisler
{
    public class ChatServisi
    {
        public const string VarsayilanAdres = "http://localhost:11434";
        private static readonly TimeSpan ListeZamanAsimi = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan YanitZamanAsimi = TimeSpan.FromMinutes(3);
        private static readonly HttpClient Istemci = IstemciOlustur();
        private string adres;

        public ChatServisi(string adres = VarsayilanAdres)
        {
            Adres = adres;
        }

        public string Adres
        {
            get { return adres; }
            set { adres = (string.IsNullOrWhiteSpace(value) ? VarsayilanAdres : value.Trim()).TrimEnd('/'); }
        }

        private static HttpClient IstemciOlustur()
        {
            HttpClient istemci = new HttpClient();
            istemci.Timeout = Timeout.InfiniteTimeSpan;
            return istemci;
        }

        public async Task<List<OllamaModeli>> ModelleriGetirAsync(CancellationToken iptal)
        {
            using (CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal))
            {
                sure.CancelAfter(ListeZamanAsimi);
                try
                {
                    using (HttpResponseMessage yanit = await Istemci.GetAsync(adres + "/api/tags", sure.Token))
                    {
                        string govde = await yanit.Content.ReadAsStringAsync(sure.Token);
                        if (!yanit.IsSuccessStatusCode)
                        {
                            throw new SohbetHatasi(SohbetHataTuru.Servis, "Ollama model listesini veremedi (HTTP " + (int)yanit.StatusCode + ").");
                        }

                        OllamaModelListesi liste = JsonSerializer.Deserialize<OllamaModelListesi>(govde);
                        List<OllamaModeli> modeller = new List<OllamaModeli>();
                        foreach (OllamaModelBilgisi bilgi in liste?.Modeller ?? new List<OllamaModelBilgisi>())
                        {
                            if (!string.IsNullOrWhiteSpace(bilgi.Ad))
                            {
                                modeller.Add(new OllamaModeli(bilgi.Ad, bilgi.Boyut, bilgi.Detay?.ParametreBoyutu));
                            }
                        }
                        return modeller.OrderBy(m => m.Ad, StringComparer.OrdinalIgnoreCase).ToList();
                    }
                }
                catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
                {
                    throw new SohbetHatasi(SohbetHataTuru.ZamanAsimi, "Ollama " + (int)ListeZamanAsimi.TotalSeconds + " saniye içinde yanıt vermedi.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw BaglantiHatasi(ex);
                }
                catch (JsonException ex)
                {
                    throw new SohbetHatasi(SohbetHataTuru.GecersizYanit, "Ollama'dan gelen model listesi okunamadı.", ex);
                }
            }
        }

        public async Task<string> SorAsync(string model, IEnumerable<SohbetMesaji> mesajlar, CancellationToken iptal)
        {
            OllamaIstegi istek = IstekOlustur(model, mesajlar, false);
            string json = JsonSerializer.Serialize(istek);

            using (CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal))
            using (StringContent icerik = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                sure.CancelAfter(YanitZamanAsimi);
                try
                {
                    using (HttpResponseMessage yanit = await Istemci.PostAsync(adres + "/api/chat", icerik, sure.Token))
                    {
                        string govde = await yanit.Content.ReadAsStringAsync(sure.Token);
                        if (!yanit.IsSuccessStatusCode)
                        {
                            throw DurumHatasi(yanit.StatusCode, govde, model);
                        }

                        OllamaYaniti cevap = JsonSerializer.Deserialize<OllamaYaniti>(govde);
                        if (!string.IsNullOrEmpty(cevap?.Hata))
                        {
                            throw new SohbetHatasi(SohbetHataTuru.Servis, cevap.Hata);
                        }
                        string metin = cevap?.Mesaj?.Icerik;
                        if (string.IsNullOrWhiteSpace(metin))
                        {
                            throw new SohbetHatasi(SohbetHataTuru.GecersizYanit, "Model boş bir yanıt döndürdü.");
                        }
                        return metin.Trim();
                    }
                }
                catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
                {
                    throw new SohbetHatasi(SohbetHataTuru.ZamanAsimi, "Model " + (int)YanitZamanAsimi.TotalMinutes + " dakika içinde yanıt vermedi. Daha küçük bir model seçmeyi deneyebilirsin.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw BaglantiHatasi(ex);
                }
                catch (JsonException ex)
                {
                    throw new SohbetHatasi(SohbetHataTuru.GecersizYanit, "Ollama'dan gelen yanıt okunamadı.", ex);
                }
            }
        }

        private static OllamaIstegi IstekOlustur(string model, IEnumerable<SohbetMesaji> mesajlar, bool akis)
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                throw new SohbetHatasi(SohbetHataTuru.ModelYok, "Henüz bir model seçilmedi. Ollama'da en az bir model olmalı.");
            }

            OllamaIstegi istek = new OllamaIstegi { Model = model, Akis = akis };
            foreach (SohbetMesaji mesaj in mesajlar)
            {
                istek.Mesajlar.Add(new OllamaMesaji { Rol = mesaj.OllamaRolu, Icerik = mesaj.Icerik });
            }
            return istek;
        }

        private SohbetHatasi BaglantiHatasi(HttpRequestException ex)
        {
            return new SohbetHatasi(SohbetHataTuru.BaglantiYok,
                "Ollama'ya ulaşılamadı (" + adres + "). Ollama uygulamasının açık olduğundan emin olup tekrar dene.", ex);
        }

        private static SohbetHatasi DurumHatasi(HttpStatusCode durum, string govde, string model)
        {
            string hata = HataMetni(govde);
            if (durum == HttpStatusCode.NotFound || hata.IndexOf("not found", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new SohbetHatasi(SohbetHataTuru.ModelYok,
                    "\"" + model + "\" modeli bu bilgisayarda yok. PowerShell'de \"ollama pull " + model + "\" yazarak indirebilirsin.");
            }
            return new SohbetHatasi(SohbetHataTuru.Servis,
                "Ollama bir hata döndürdü (HTTP " + (int)durum + ")" + (hata.Length > 0 ? ": " + hata : "."));
        }

        private static string HataMetni(string govde)
        {
            try
            {
                OllamaYaniti yanit = JsonSerializer.Deserialize<OllamaYaniti>(govde ?? "");
                return yanit?.Hata ?? "";
            }
            catch (JsonException)
            {
                return "";
            }
        }
    }
}
