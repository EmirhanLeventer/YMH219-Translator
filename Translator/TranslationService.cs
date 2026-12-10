using System.Text.Json;
using System.Text.Json.Serialization;

namespace Translator;

/// <summary>
/// Çeviri servisi: metni MyMemory çeviri API'sine gönderir ve çeviriyi döndürür.
/// MyMemory anahtarsız (ücretsiz) bir API olduğu için kodda API anahtarı yoktur.
/// Form, çevirinin nasıl yapıldığını bilmez; sadece TranslateAsync'i çağırır.
/// </summary>
public class TranslationService
{
    private const string ApiUrl = "https://api.mymemory.translated.net/get";

    // HttpClient her istekte yeniden oluşturulmaz, tek bir tane kullanılır
    private static readonly HttpClient Client = new HttpClient();

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString   // "403" gibi metin sayıları için
    };

    /// <summary>
    /// Metni kaynak dilden hedef dile çevirir. İstek beklenirken arayüz donmaz (async).
    /// </summary>
    public async Task<string> TranslateAsync(string text, Language source, Language target)
    {
        // ör. https://api.mymemory.translated.net/get?q=Merhaba&langpair=tr|en
        string url = $"{ApiUrl}?q={Uri.EscapeDataString(text)}&langpair={source.Code}|{target.Code}";

        string json = await Client.GetStringAsync(url);
        MyMemoryResponse? response = JsonSerializer.Deserialize<MyMemoryResponse>(json, JsonOptions);

        return response?.ResponseData?.TranslatedText ?? "";
    }
}
