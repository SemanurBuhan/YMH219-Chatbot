# divcap: LLM ile Sohbet Botu 💬

Nesne Tabanlı Programlama dersi için yaptığım, bilgisayarda çalışan bir yapay zeka modeliyle (LLM) sohbet eden Windows Forms uygulaması. Modeli **Ollama** ile kendi bilgisayarımda çalıştırıyorum, uygulama ona **HttpClient** ile `POST` isteği atıp mesajları **JSON** olarak gönderiyor. Cevap **async/await** ile parça parça geldiği için bot yazarken pencere donmuyor ve cevap ekranda yazıldıkça görünüyor.

Konuşma geçmişi bir koleksiyonda tutuluyor, her istekte modele gönderiliyor. Bu yüzden bot önceki mesajları hatırlıyor (mesela adımı). Sohbet mantığının hepsi ayrı bir servis sınıfında (`ChatServisi`).

Uygulamanın adı **divcap**, logosu da oğlak burcunun sembolü ♑.

## Ekran Görüntüleri

**Ana ekran:** Uygulama açılınca karşılama ekranı geliyor. Altta mesaj kutusu, hazır başlangıç butonları ve rol kartları var. Sol altta Ollama'nın durumu görünüyor, açılışta önce bağlantıyı kontrol ediyor.

<img src="screenshots/01-ana-ekran.png" width="700">

**Sohbet:** Bot cevabı yazıldıkça görünüyor. Başlıklar, maddeler ve kod blokları düzgün gösteriliyor, kod bloklarının üstünde kopyala butonu var. Cevabın altında hangi modelin kaç saniyede cevap verdiği yazıyor.

<img src="screenshots/02-sohbet.png" width="700">

**Arşiv:** Sohbetler kendiliğinden dosyaya kaydediliyor. Buradan açılabiliyor, dışa aktarılabiliyor ya da silinebiliyor.

<img src="screenshots/03-arsiv.png" width="700">

**Kütüphane:** Botun nasıl davranacağını belirleyen roller. Birine tıklayınca o rolle yeni sohbet başlıyor.

<img src="screenshots/04-kutuphane.png" width="700">

**Ollama kapalıyken:** Ollama'yı kapatıp mesaj göndermeyi denedim. Uygulama kapanmıyor, ne olduğunu anlatan bir kart çıkıyor ve "Tekrar dene" butonu var.

<img src="screenshots/05-ollama-kapali.png" width="700">

## Kullanılan Teknolojiler

- C# ve .NET 10
- Windows Forms
- Visual Studio 2026
- `HttpClient` (Ollama'ya istek atmak için)
- `System.Text.Json` (JSON hazırlamak ve gelen cevabı okumak için, .NET'in içinde geliyor)
- **Ollama** (modeli bilgisayarda çalıştıran ücretsiz program) ve **gemma3:4b** modeli
- NuGet paketi kullanmadım, her şey .NET'in kendi kütüphanelerinde var.

## Neden Ollama?

Ödevde yerel model ya da bulut API'si kullanabiliyorduk, ben **yerel modeli (Ollama)** seçtim.

- Ücretsiz, kayıt ya da kart bilgisi istemiyor.
- İnternet olmadan çalışıyor, yazdıklarım bilgisayarımdan çıkmıyor.
- **API anahtarı yok.** O yüzden kodda ya da repoda gizli bir bilgi bulunmuyor.

Uygulamanın kullandığı iki Ollama adresi:

- `GET http://localhost:11434/api/tags`: yüklü modellerin listesi
- `POST http://localhost:11434/api/chat`: sohbet isteği. Gövdesi şöyle:

```json
{
  "model": "gemma3:4b",
  "stream": true,
  "messages": [
    { "role": "system", "content": "Sen yardımsever bir asistansın..." },
    { "role": "user", "content": "Merhaba, adım Sema" }
  ],
  "options": { "temperature": 0.7, "num_ctx": 16384 }
}
```

Bot cevap verirken Ollama satır satır JSON gönderiyor, uygulama her satırı okuyup ekrana ekliyor.

## Nasıl Çalıştırılır?

1. **Ollama'yı kurun:** [ollama.com](https://ollama.com) adresinden indirip kurun, kurulunca arka planda kendiliğinden çalışıyor.
2. **Modeli indirin.** PowerShell'de:
   ```
   ollama pull gemma3:4b
   ```
   Bilgisayarı yavaş olanlar daha küçük olan `gemma3:1b` modelini de deneyebilir. Uygulama yüklü modelleri kendisi buluyor, üstteki model butonundan seçiliyor.
3. Projeyi klonlayın:
   ```
   git clone https://github.com/SemanurBuhan/YMH219-Chatbot.git
   ```
4. `SohbetBotu.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın. Sol altta "Ollama bağlı" yazıyorsa hazır.

API anahtarı ya da başka bir ayar yapmaya gerek yok. Ollama'yı farklı bir adreste çalıştıranlar adresi **Ayarlar**'dan değiştirebilir.

Ayarlar ve kaydedilen sohbetler `%LocalAppData%\SohbetBotu` klasöründe tutuluyor, repoya girmiyor.

## Özellikler

**Sohbet**
- Mesaj yazıp **Enter** ile gönderiliyor (yeni satır için Shift + Enter). Bot cevabı **yazıldıkça** gösteriyor.
- **Konuşma geçmişi** tutuluyor, her istekle modele gönderiliyor. Sohbet uzayınca eski cevaplar kısaltılıyor ama sohbetin başındaki mesajlar (mesela adın) hep kalıyor, o yüzden bot unutmuyor.
- Cevap yazılırken **durdur** butonuyla kesilebiliyor. Yarım kalan cevap olduğu gibi kalıyor.
- Cevaplardaki başlık, madde, kalın yazı ve **kod blokları** düzgün gösteriliyor. Mesajlar ve kod blokları kopyalanabiliyor.
- Hata olursa mesajın altında **Tekrar dene** butonu çıkıyor.
- Mesaj kutusundan **dosya eklenebiliyor** (txt, cs, json gibi metin dosyaları, en fazla 12.000 karakter). Dosya mesajın içine kod bloğu olarak giriyor, bot onu okuyabiliyor.
- Mikrofon butonu Windows'un **sesle yazma** özelliğini (Windows + H) açıyor.

**Model ve roller**
- Üstteki butondan **model seçiliyor**, seçim kaydediliyor.
- Bota **rol** verilebiliyor: Genel Asistan, Ders Asistanı, Kod Asistanı, İngilizce Pratik. Her rolün kendi **sistem talimatı** var. Ders asistanı cevabı hemen vermeyip önce ipucu veriyor, İngilizce pratikte hatalarımı düzeltiyor.
- **Kendi rolüm** kartı için Ayarlar'dan kendi sistem talimatımı yazabiliyorum.
- **Yanıt tarzı** (Net, Dengeli, Yaratıcı) ve **hafıza** (Kısa, Normal, Uzun) seçenekleri var. Hafıza modelin aynı anda kaç karakterlik geçmişi göreceğini belirliyor.

**Sohbetleri kaydetme**
- Her sohbet cevap geldikçe `.json` dosyası olarak **kendiliğinden kaydediliyor**. Sol menüde son 5 sohbet görünüyor, tıklayınca kaldığın yerden devam ediliyor.
- **Arşiv** sayfasında bütün sohbetler listeleniyor. Birini açabilir, silebilir ya da dosyaya aktarabilirsin.
- **Dışa aktar** ile sohbet **Markdown (.md), metin (.txt) ya da JSON (.json)** olarak istediğin yere kaydediliyor. JSON olarak aktarılan sohbet Arşiv'deki **İçe aktar** butonuyla geri yüklenebiliyor.
- **Temizle** butonu açık sohbeti siliyor, **Tümünü sil** butonu da bütün kayıtlı sohbetleri.

**Arayüz**
- Windows 11 tarzı koyu tasarım: yuvarlak köşeli kartlar, koyu menüler, pencere köşeleri ve başlık çubuğu Windows 11'deki gibi.
- Sol kenar çubuğu **daraltılabiliyor**, daralınca sohbet alanı genişliyor ve seçim hatırlanıyor. Daralmış halde de sol altta Ollama'nın durumu görünüyor.
- Butonlara fareyle gelince ne işe yaradığı yazıyor. Klavyeyle de gezilebiliyor.

**Hata kontrolleri**
- Ollama kapalıysa, model yoksa, cevap 3 dakika içinde gelmezse ya da bağlantı cevap gelirken koparsa **anlaşılır bir mesaj** çıkıyor ve uygulama kapanmıyor.
- Ollama açılınca sol alttaki durum **Yenile** ile tekrar kontrol ediliyor.
- Bozuk ya da yanlış bir sohbet dosyası içe aktarılırsa uyarı veriliyor, diğer sohbetler etkilenmiyor.
- Ayarlar ya da sohbetler diske yazılamazsa uyarı veriliyor.

## Kodun Yapısı

- **Servisler/**
  - `ChatServisi`: Ollama'ya `HttpClient` ile istek atan sınıf. Model listesini getiriyor, sohbet isteğini gönderip gelen cevabı parça parça okuyor. Zaman aşımını ve hataları burada yakalıyor.
  - `SohbetDeposu`: sohbetleri JSON dosyası olarak kaydediyor, okuyor, siliyor ve Markdown/metin/JSON olarak dışa aktarıyor.
  - `AyarDeposu`: ayarları `ayarlar.json` dosyasına kaydediyor.
  - `RolListesi`: hazır roller ve sistem talimatları.
- **Modeller/**
  - `Konusma`: konuşma geçmişini tutan koleksiyon. Modele gidecek mesajları (bağlamı) hazırlayan metot burada.
  - `SohbetMesaji`, `MesajRolu` (kullanıcı, asistan, sistem), `KayitliSohbet`, `AsistanRolu`, `Ayarlar`
  - `OllamaVerileri`: Ollama'ya giden ve ondan gelen JSON'un sınıfları.
  - `SohbetHatasi`: hatanın türünü (bağlantı yok, model yok, zaman aşımı...) taşıyan kendi hata sınıfım.
  - `YanitOzeti`, `OllamaModeli`
- **Kontroller/:** Kendi çizdiğim kontroller: `SohbetAkisi` (mesaj listesi), `MesajKutusu`, `SohbetListesi` (arşiv listesi), `KoyuButon`, `NavOgesi`, `RolKarti`, `DurumKarti`, `YuvarlakButon`, `GradyanPanel`, `Kure`, `Logo` ve diğerleri.
- **Arayuz/:** `Tema` (renkler ve yazı tipleri), `PencereStili` (Windows 11 başlık çubuğu ve köşeler), `MarkdownCozucu` (cevaplardaki başlık, madde ve kod bloklarını ayırıyor), `KoyuMenuCizici`.
- **AnaForm, AyarlarFormu:** Sayfalar ve butonların yaptığı işler.

Derste gördüğümüz sınıflar, kapsülleme, kalıtım (kontrolleri `Control` ve `Panel` sınıflarından, hata sınıfını `Exception`'dan türettim), enum, olaylar (event), koleksiyonlar (`List<T>`), LINQ, async/await, `CancellationToken` ile iptal ve hata yakalama (try-catch) konularını bu projede kullandım.

## Bilinen Sınırlamalar

- Ollama'nın bilgisayarda kurulu ve açık olması gerekiyor. Model de ayrıca indirilmeli (yaklaşık 3 GB).
- Cevapların hızı bilgisayara bağlı. Ekran kartı olmayan bilgisayarlarda `gemma3:4b` yavaş olabiliyor, o zaman `gemma3:1b` daha rahat çalışıyor.
- Küçük modeller bazen yanlış ya da uydurma bilgi verebiliyor. Bunu azaltmak için sistem talimatına "bilmiyorsan söyle" yazdım ama tamamen engellemiyor. Daha büyük bir model (mesela `gemma3:12b`) daha iyi cevap veriyor.
- Modelin aynı anda hatırlayabildiği miktar sınırlı. Çok uzun sohbetlerde eski cevaplar kısaltılıyor, en eski mesajlar hatırlanmayabiliyor.
- Sesle yazma Windows'un kendi özelliği, Windows ayarlarında açık olmalı. Açılmazsa Windows + H tuşlarıyla denenebilir.
- Dosya ekleme sadece metin dosyalarında çalışıyor (resim, PDF yok).
- Sadece Windows'ta çalışıyor.

**Geliştirme fikirleri:** sohbetlere isim verme, sohbet içinde arama, resim gönderebilen modellerle resim ekleme, açık tema.

## Hazırlayan

- **Ad Soyad:** Semanur Buhan
- **Öğrenci No:** 250541007
- **Ders:** YMH219 Nesne Tabanlı Programlama
