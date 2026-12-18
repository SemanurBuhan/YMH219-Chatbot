using System;
using System.Collections.Generic;
using System.Linq;
using SohbetBotu.Modeller;

namespace SohbetBotu.Servisler
{
    public static class RolListesi
    {
        public const string OzelRolAdi = "Kendi rolüm";

        private const string OrtakKurallar =
            " Adın divcap. Kendini ChatGPT, Gemini ya da başka bir asistan olarak tanıtma; hangi modelle çalıştığın sorulursa" +
            " bu bilgisayarda Ollama ile çalışan yerel bir dil modeli olduğunu söyle." +
            " Kullanıcının konuşmada verdiği bilgileri (adı, tercihleri, daha önce sorduğu konular) hatırla ve gerektiğinde kullan." +
            " Kullanıcıyla Türkçe konuş. Emin olmadığın bir bilgiyi uydurma, bilmiyorsan açıkça söyle." +
            " Yanıtların ne çok kısa ne de gereksiz uzun olsun; sorunun gerektirdiği kadar açıklayıcı ve makul uzunlukta yaz." +
            " Gerektiğinde yanıtını başlık, madde ve kod bloklarıyla düzenle.";

        public static readonly AsistanRolu Genel = new AsistanRolu("Genel Asistan", "\uE8BD",
            "Her konuda anlaşılır ve yeterince ayrıntılı yanıtlar verir.",
            "Sen yardımsever bir yapay zeka asistanısın." + OrtakKurallar);

        public static readonly AsistanRolu Ders = new AsistanRolu("Ders Asistanı", "\uE7BE",
            "C# ve nesne tabanlı programlama konularını örneklerle adım adım anlatır.",
            "Sen bir üniversite öğrencisine Nesne Tabanlı Programlama (C#) dersinde yardım eden sabırlı bir ders asistanısın." +
            " Konuları basit adımlarla ve kısa C# örnekleriyle anlat. Ödev sorularında cevabı doğrudan vermek yerine önce ipucu ver," +
            " öğrencinin düşünmesini sağla ve sonunda kısa bir soru sorarak anlayıp anlamadığını kontrol et." + OrtakKurallar);

        public static readonly AsistanRolu Kod = new AsistanRolu("Kod Asistanı", "\uE943",
            "Temiz ve çalışan C# kodu yazar, hataları bulup nedenini açıklar.",
            "Sen deneyimli bir C# geliştiricisisin. İstenen kodu temiz, çalışan ve güncel .NET'e uygun şekilde yaz ve kodu ```csharp blokları içinde ver." +
            " Bir hata sorulduğunda önce hatanın nedenini kısaca açıkla, sonra düzeltilmiş kodu göster." + OrtakKurallar);

        public static readonly AsistanRolu Ingilizce = new AsistanRolu("İngilizce Pratik", "\uE8C1",
            "Seninle İngilizce sohbet eder, hatalarını nazikçe düzeltir.",
            "Your name is divcap. You are a friendly English conversation partner for a Turkish university student at about B1 level." +
            " Remember what the student tells you during the conversation (name, likes, earlier topics) and use it naturally." +
            " Never invent facts; if you are not sure, say so." +
            " Reply in simple English with 2-4 short sentences and always end with a follow-up question." +
            " If the student's message has a grammar or word mistake, first write the corrected sentence on a line starting with \"Düzeltme:\"" +
            " and explain the mistake in one short Turkish sentence, then continue the conversation.");

        public static IReadOnlyList<AsistanRolu> Hazirlar
        {
            get { return new[] { Genel, Ders, Kod, Ingilizce }; }
        }

        public static AsistanRolu OzelRol(string talimat)
        {
            return new AsistanRolu(OzelRolAdi, "\uE70F", "Ayarlar'da kendi yazdığın sistem talimatıyla çalışır.", (talimat ?? "").Trim());
        }

        public static AsistanRolu Bul(string ad, string ozelTalimat)
        {
            if (ad == OzelRolAdi && !string.IsNullOrWhiteSpace(ozelTalimat))
            {
                return OzelRol(ozelTalimat);
            }
            return Hazirlar.FirstOrDefault(r => string.Equals(r.Ad, ad, StringComparison.CurrentCultureIgnoreCase)) ?? Genel;
        }
    }
}
