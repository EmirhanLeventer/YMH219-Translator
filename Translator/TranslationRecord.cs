namespace Translator;

/// <summary>
/// Geçmişteki bir çeviri: ne yazıldı, hangi dilden hangi dile, sonuç ne çıktı, ne zaman.
/// </summary>
public class TranslationRecord
{
    public string SourceText { get; }
    public string TranslatedText { get; }
    public Language Source { get; }
    public Language Target { get; }
    public DateTime Time { get; } = DateTime.Now;

    public TranslationRecord(string sourceText, string translatedText, Language source, Language target)
    {
        SourceText = sourceText;
        TranslatedText = translatedText;
        Source = source;
        Target = target;
    }
}
