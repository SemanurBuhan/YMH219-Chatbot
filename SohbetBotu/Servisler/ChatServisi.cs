using System;
using System.Collections.Generic;
using System.IO;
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
        private static readonly TimeSpan ParcaZamanAsimi = TimeSpan.FromSeconds(60);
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

        public async Task<YanitOzeti> AkisliSorAsync(string model, IEnumerable<SohbetMesaji> mesajlar, OllamaSecenekleri secenekler,
            Action<string> parcaGeldi, CancellationToken iptal)
        {
            OllamaIstegi istek = IstekOlustur(model, mesajlar, true);
            istek.Secenekler = secenekler;
            string json = JsonSerializer.Serialize(istek);

            using (CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal))
            using (HttpRequestMessage istekMesaji = new HttpRequestMessage(HttpMethod.Post, adres + "/api/chat"))
            {
                istekMesaji.Content = new StringContent(json, Encoding.UTF8, "application/json");
                sure.CancelAfter(YanitZamanAsimi);
                try
                {
                    using (HttpResponseMessage yanit = await Istemci.SendAsync(istekMesaji, HttpCompletionOption.ResponseHeadersRead, sure.Token))
                    {
                        if (!yanit.IsSuccessStatusCode)
                        {
                            string govde = await yanit.Content.ReadAsStringAsync(sure.Token);
                            throw DurumHatasi(yanit.StatusCode, govde, model);
                        }

                        using (Stream akis = await yanit.Content.ReadAsStreamAsync(sure.Token))
                        using (StreamReader okuyucu = new StreamReader(akis, Encoding.UTF8))
                        {
                            YanitOzeti ozet = new YanitOzeti();
                            StringBuilder tumu = new StringBuilder();
                            bool bitti = false;
                            string satir;
                            while ((satir = await okuyucu.ReadLineAsync(sure.Token)) != null)
                            {
                                if (satir.Trim().Length == 0)
                                {
                                    continue;
                                }
                                OllamaYaniti parca = JsonSerializer.Deserialize<OllamaYaniti>(satir);
                                if (!string.IsNullOrEmpty(parca?.Hata))
                                {
                                    throw new SohbetHatasi(SohbetHataTuru.Servis, "Ollama yanıt verirken hata oluştu: " + parca.Hata);
                                }

                                string metin = parca?.Mesaj?.Icerik;
                                if (!string.IsNullOrEmpty(metin))
                                {
                                    tumu.Append(metin);
                                    parcaGeldi?.Invoke(metin);
                                }
                                sure.CancelAfter(ParcaZamanAsimi);

                                if (parca != null && parca.Bitti)
                                {
                                    ozet.TokenSayisi = parca.UretilenToken;
                                    ozet.UretimSuresi = TimeSpan.FromTicks(parca.UretimSuresi / 100);
                                    ozet.ToplamSure = TimeSpan.FromTicks(parca.ToplamSure / 100);
                                    ozet.BitisNedeni = parca.BitisNedeni ?? "";
                                    bitti = true;
                                    break;
                                }
                            }

                            if (!bitti)
                            {
                                throw new SohbetHatasi(SohbetHataTuru.BaglantiYok, "Ollama ile bağlantı yanıt gelirken koptu.");
                            }
                            ozet.Metin = tumu.ToString().Trim();
                            if (ozet.Metin.Length == 0)
                            {
                                throw new SohbetHatasi(SohbetHataTuru.GecersizYanit, "Model boş bir yanıt döndürdü.");
                            }
                            return ozet;
                        }
                    }
                }
                catch (Exception ex) when (iptal.IsCancellationRequested && !(ex is OperationCanceledException))
                {
                    throw new OperationCanceledException("Yanıt kullanıcı tarafından durduruldu.", ex, iptal);
                }
                catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
                {
                    throw new SohbetHatasi(SohbetHataTuru.ZamanAsimi, "Model zamanında yanıt vermedi. Bilgisayar yavaşsa daha küçük bir model seçmeyi deneyebilirsin.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw BaglantiHatasi(ex);
                }
                catch (IOException ex) when (!iptal.IsCancellationRequested)
                {
                    throw new SohbetHatasi(SohbetHataTuru.BaglantiYok, "Ollama ile bağlantı yanıt gelirken koptu.", ex);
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
