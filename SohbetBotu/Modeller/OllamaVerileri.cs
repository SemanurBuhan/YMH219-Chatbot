using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SohbetBotu.Modeller
{
    public class OllamaIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("messages")]
        public List<OllamaMesaji> Mesajlar { get; set; } = new List<OllamaMesaji>();

        [JsonPropertyName("stream")]
        public bool Akis { get; set; }

        [JsonPropertyName("options")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public OllamaSecenekleri Secenekler { get; set; }
    }

    public class OllamaMesaji
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; }

        [JsonPropertyName("content")]
        public string Icerik { get; set; }
    }

    public class OllamaSecenekleri
    {
        [JsonPropertyName("temperature")]
        public double Sicaklik { get; set; }

        [JsonPropertyName("num_ctx")]
        public int BaglamUzunlugu { get; set; }
    }

    public class OllamaYaniti
    {
        [JsonPropertyName("message")]
        public OllamaMesaji Mesaj { get; set; }

        [JsonPropertyName("done")]
        public bool Bitti { get; set; }

        [JsonPropertyName("done_reason")]
        public string BitisNedeni { get; set; }

        [JsonPropertyName("total_duration")]
        public long ToplamSure { get; set; }

        [JsonPropertyName("eval_count")]
        public int UretilenToken { get; set; }

        [JsonPropertyName("eval_duration")]
        public long UretimSuresi { get; set; }

        [JsonPropertyName("error")]
        public string Hata { get; set; }
    }

    public class OllamaModelListesi
    {
        [JsonPropertyName("models")]
        public List<OllamaModelBilgisi> Modeller { get; set; } = new List<OllamaModelBilgisi>();
    }

    public class OllamaModelBilgisi
    {
        [JsonPropertyName("name")]
        public string Ad { get; set; }

        [JsonPropertyName("size")]
        public long Boyut { get; set; }

        [JsonPropertyName("details")]
        public OllamaModelDetayi Detay { get; set; }
    }

    public class OllamaModelDetayi
    {
        [JsonPropertyName("parameter_size")]
        public string ParametreBoyutu { get; set; }

        [JsonPropertyName("family")]
        public string Aile { get; set; }
    }
}
