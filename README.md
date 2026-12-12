# YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Kullanıcının yazdığı metni, internetteki bir
**çeviri API'sine** göndererek seçilen dile çeviren bir Windows Forms uygulaması. Kaynak ve hedef dil listeden
seçilir; istek **asenkron** atıldığı için çeviri beklenirken pencere donmaz. Yapılan çeviriler geçmiş listesinde
tutulur, dosyaya kaydedilebilir ve çeviri sesli okutulabilir.

Diller (9): **Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca**

## Kullanılan Teknolojiler ve NuGet Paketleri

- **C# / .NET 8** (`net8.0-windows`), **Windows Forms**
- **HttpClient** (`System.Net.Http`): çeviri API'sine istek atmak için (.NET'in içinde gelir)
- **async / await**: isteği arayüzü dondurmadan beklemek için
- **System.Text.Json**: API'nin döndürdüğü JSON cevabı C# nesnesine çevirmek için (.NET'in içinde gelir)
- **System.Speech** 8.0.0 (NuGet): çeviriyi Windows'un seslendirme sesleriyle sesli okumak için

## API Tercihi

**MyMemory Translation API** kullanıldı (`https://api.mymemory.translated.net/get`).

- **Anahtarsız** bir API'dir; kayıt olmadan kullanılabilir. Bu yüzden kaynak kodda veya depoda **API anahtarı yoktur**,
  saklanması gereken gizli bir bilgi de yoktur.
- İstek örneği: `GET https://api.mymemory.translated.net/get?q=Merhaba&langpair=tr|en`
- Cevap JSON'dur; çeviri `responseData.translatedText` alanından okunur, `responseStatus` 200 değilse hata sayılır.
- Ücretsiz kullanımda tek istekte en fazla **500 karakter** ve **günlük kelime sınırı** vardır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download) ve **internet bağlantısı**.

```bash
dotnet run --project Translator
```

Visual Studio 2022 ile: `Translator.sln` → **F5**. NuGet paketi ilk derlemede otomatik indirilir.
API anahtarı gerekmediği için ek bir ayar yapmaya gerek yoktur.

**Kullanım:**
1. **Kaynak dil** ve **Hedef dil** kutularından dilleri seçin (⇄ düğmesi dilleri yer değiştirir).
2. Metni yazıp **Çevir**'e (veya Enter'a) basın; çeviri alttaki kutuda görünür.
3. **Sesli Oku** ile çeviri, o dilde kurulu bir Windows sesiyle okunur.
4. Sağdaki **Çeviri Geçmişi**'nden bir satır seçilince o çeviri tekrar ekrana gelir;
   **Geçmişi Kaydet...** ile tüm geçmiş `.txt` dosyasına yazılır.

## Temel Özellikler

- Hazır dil listesinden (ComboBox) kaynak ve hedef dil seçimi, dilleri tek tuşla yer değiştirme
- Asenkron (async/await) API isteği; istek sürerken **Çevir** düğmesi pasif olur, durum çubuğunda "Çevriliyor..." yazar
- Karakter sayacı (en fazla 500 karakter)
- **Çeviri geçmişi** listesi ve geçmişi **.txt dosyasına kaydetme**
- Çeviriyi **sesli okuma**
- **Hata yönetimi:** aşağıdaki durumlarda uygulama kapanmaz; durum çubuğunda kırmızı yazı ve anlaşılır bir mesaj
  kutusu gösterilir:
  - İnternet bağlantısı yok / servise ulaşılamıyor, servis 15 saniye içinde cevap vermedi
  - Servis hata döndürdü (HTTP hatası, çok sık istek, günlük kota doldu, beklenmeyen JSON)
  - Girdi hataları: boş metin, 500 karakterden uzun metin, kaynak ve hedef dilin aynı olması
  - Servisin çeviri bulamaması (boş çeviri), geçmiş dosyasının kaydedilememesi, o dilde seslendirme sesinin olmaması

## Ekran Görüntüleri

**Çeviri ve çeviri geçmişi** (Türkçe → İngilizce, ardından ⇄ ile İngilizce → Türkçe)
![Çeviri ve geçmiş](screenshots/1_ceviri_ve_gecmis.png)

**İnternet bağlantısı yokken (servise ulaşılamadığında) gösterilen hata**
![İnternet yok hatası](screenshots/2_internet_yok_hatasi.png)

## Proje Yapısı (Nesne Tabanlı Tasarım)

| Dosya | Sorumluluk |
|-------|------------|
| `Translator/MainForm.cs` | Arayüz: dil seçimi, düğmeler, geçmiş listesi, durum çubuğu ve hata mesajları |
| `Translator/TranslationService.cs` | **Çeviri servisi:** girdiyi kontrol eder, HttpClient ile API'ye istek atar, JSON'u çözer, hataları anlaşılır mesaja çevirir |
| `Translator/MyMemoryResponse.cs` | API'nin JSON cevabının C# karşılığı |
| `Translator/Language.cs` | Bir dil (API kodu + ekranda görünen ad) ve hazır dil listesi |
| `Translator/TranslationRecord.cs` | Geçmişteki bir çeviri (metin, çeviri, diller, zaman) |
| `Translator/HistoryFileWriter.cs` | Geçmişi .txt dosyasına yazar |
| `Translator/SpeechService.cs` | Çeviriyi sesli okur |
| `Translator/TranslationException.cs` | Kullanıcıya gösterilecek anlaşılır hata türü |

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama **internet olmadan çeviri yapamaz**; bağlantı yoksa yalnızca hata mesajı gösterir.
- MyMemory'nin ücretsiz sürümünde tek istekte 500 karakter ve günlük kullanım sınırı vardır; sınır dolunca
  uygulama "günlük sınır doldu" mesajı verir.
- Çeviri kalitesi servise bağlıdır; bazı dil çiftlerinde (denemede ör. Almanca "Guten Morgen" → Türkçe) servis boş
  çeviri döndürebiliyor, bu durumda "çeviri bulunamadı" mesajı gösterilir.
- **Sesli okuma** yalnızca bilgisayarda o dil için kurulu bir masaüstü (SAPI) sesi varsa çalışır. Geliştirme yapılan
  bilgisayarda yalnızca İngilizce ses (Microsoft Zira) bulunduğu için İngilizce çeviriler okunabildi; diğer dillerde
  uygulama "bu dilde ses kurulu değil" uyarısı veriyor.
- Çeviri geçmişi yalnızca uygulama açıkken tutulur; uygulama kapanınca kaybolur (istenirse önce dosyaya kaydedilmeli).
- Geliştirme fikri: anahtarlı bir API (ör. DeepL) eklemek; anahtar bu durumda repoya konmayan yerel bir ayar
  dosyasından okunmalıdır.

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
