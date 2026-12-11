using System.Text.Json.Serialization;

namespace Translator;

/// <summary>
/// MyMemory API'sinin döndürdüğü JSON cevabın bize lazım olan kısmı.
/// Örnek: {"responseData":{"translatedText":"Hello world","match":0.99},"responseStatus":200, ...}
/// </summary>
public class MyMemoryResponse
{
    [JsonPropertyName("responseData")]
    public MyMemoryData? ResponseData { get; set; }

    // Başarılıysa 200; hata olunca "403" gibi metin olarak da gelebiliyor
    [JsonPropertyName("responseStatus")]
    public int ResponseStatus { get; set; }

    [JsonPropertyName("responseDetails")]
    public string? ResponseDetails { get; set; }

    // Günlük ücretsiz kota bitince true geliyor
    [JsonPropertyName("quotaFinished")]
    public bool? QuotaFinished { get; set; }
}

public class MyMemoryData
{
    [JsonPropertyName("translatedText")]
    public string? TranslatedText { get; set; }
}
