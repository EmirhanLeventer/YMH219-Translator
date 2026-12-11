namespace Translator;

/// <summary>
/// Kullanıcıya gösterilecek anlaşılır çeviri hatası (internet yok, servis cevap vermedi, metin boş vb.).
/// </summary>
public class TranslationException : Exception
{
    public TranslationException(string message) : base(message)
    {
    }

    public TranslationException(string message, Exception inner) : base(message, inner)
    {
    }
}
