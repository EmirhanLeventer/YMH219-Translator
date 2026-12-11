using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Translator;

/// <summary>
/// Çeviri servisi: metni MyMemory çeviri API'sine gönderir ve çeviriyi döndürür.
/// MyMemory anahtarsız (ücretsiz) bir API olduğu için kodda API anahtarı yoktur.
/// Form, çevirinin nasıl yapıldığını bilmez; sadece TranslateAsync'i çağırır.
/// Bir sorun olursa TranslationException fırlatır (mesajı kullanıcıya gösterilebilir).
/// </summary>
public class TranslationService
{
    private const string ApiUrl = "https://api.mymemory.translated.net/get";

    /// <summary>MyMemory tek istekte en fazla 500 karakter kabul ediyor.</summary>
    public const int MaxTextLength = 500;

    // HttpClient her istekte yeniden oluşturulmaz, tek bir tane kullanılır
    private static readonly HttpClient Client = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(15)   // servis cevap vermezse sonsuza kadar beklemesin
    };

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString   // "403" gibi metin sayıları için
    };

    /// <summary>
    /// Metni kaynak dilden hedef dile çevirir. İstek beklenirken arayüz donmaz (async).
    /// </summary>
    public async Task<string> TranslateAsync(string text, Language source, Language target)
    {
        CheckInput(text, source, target);

        // ör. https://api.mymemory.translated.net/get?q=Merhaba&langpair=tr|en
        string url = $"{ApiUrl}?q={Uri.EscapeDataString(text.Trim())}&langpair={source.Code}|{target.Code}";

        string json = await SendRequestAsync(url);
        MyMemoryResponse response = ReadResponse(json);

        if (response.QuotaFinished == true)
            throw new TranslationException("Çeviri servisinin günlük ücretsiz kullanım sınırı doldu.\n" +
                                           "Lütfen daha sonra (yarın) tekrar deneyin.");

        if (response.ResponseStatus != 200)
            throw new TranslationException("Çeviri servisi isteği kabul etmedi:\n" + response.ResponseDetails);

        string? translation = response.ResponseData?.TranslatedText;
        if (string.IsNullOrWhiteSpace(translation))
            throw new TranslationException("Bu metin için çeviri bulunamadı.\n" +
                                           "Farklı bir metin veya dil çifti deneyin.");

        return translation;
    }

    /// <summary>Girdi hataları: istek atmadan önce kontrol edilir.</summary>
    private static void CheckInput(string text, Language source, Language target)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new TranslationException("Lütfen çevrilecek bir metin yazın.");

        if (text.Length > MaxTextLength)
            throw new TranslationException($"Metin en fazla {MaxTextLength} karakter olabilir.");

        if (source.Code == target.Code)
            throw new TranslationException("Kaynak dil ve hedef dil aynı olamaz.\nFarklı bir hedef dil seçin.");
    }

    /// <summary>Ağ hataları: internet yok, servis kapalı, cevap gelmedi.</summary>
    private static async Task<string> SendRequestAsync(string url)
    {
        try
        {
            using HttpResponseMessage httpResponse = await Client.GetAsync(url);

            if (httpResponse.StatusCode == HttpStatusCode.TooManyRequests)
                throw new TranslationException("Çeviri servisine çok sık istek gönderildi.\nBiraz bekleyip tekrar deneyin.");

            if (!httpResponse.IsSuccessStatusCode)
                throw new TranslationException($"Çeviri servisi hata döndürdü (HTTP {(int)httpResponse.StatusCode}).\n" +
                                               "Lütfen daha sonra tekrar deneyin.");

            return await httpResponse.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException ex)
        {
            throw new TranslationException("Çeviri servisine bağlanılamadı.\n" +
                                           "İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TranslationException($"Çeviri servisi {Client.Timeout.TotalSeconds} saniye içinde cevap vermedi.\n" +
                                           "İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
    }

    /// <summary>Servis hataları: gelen cevap beklediğimiz JSON değilse.</summary>
    private static MyMemoryResponse ReadResponse(string json)
    {
        try
        {
            MyMemoryResponse? response = JsonSerializer.Deserialize<MyMemoryResponse>(json, JsonOptions);
            if (response == null)
                throw new TranslationException("Çeviri servisinden boş cevap geldi.");
            return response;
        }
        catch (JsonException ex)
        {
            throw new TranslationException("Çeviri servisinden beklenmeyen bir cevap geldi.", ex);
        }
    }
}
