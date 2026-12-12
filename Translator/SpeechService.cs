using System.Speech.Synthesis;

namespace Translator;

/// <summary>
/// Çevrilen metni Windows'un seslendirme sesleriyle sesli okur (System.Speech).
/// Her dil için bilgisayarda o dilde bir ses kurulu olmalıdır.
/// </summary>
public class SpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer = new SpeechSynthesizer();

    /// <summary>
    /// Metni verilen dildeki bir sesle okumaya başlar (beklemeden, arayüz donmaz).
    /// O dilde ses yoksa TranslationException fırlatır.
    /// </summary>
    public void Speak(string text, Language language)
    {
        InstalledVoice? voice = FindVoice(language);
        if (voice == null)
            throw new TranslationException($"Bilgisayarda {language.Name} seslendirme sesi kurulu değil.\n" +
                                           "Kurulu sesler: " + GetInstalledVoiceNames());

        _synthesizer.SpeakAsyncCancelAll();   // önceki okuma sürüyorsa durdur
        _synthesizer.SelectVoice(voice.VoiceInfo.Name);
        _synthesizer.SpeakAsync(text);
    }

    public void Stop()
    {
        _synthesizer.SpeakAsyncCancelAll();
    }

    /// <summary>Dil koduna (ör. "en") uyan ilk kurulu sesi bulur.</summary>
    private InstalledVoice? FindVoice(Language language)
    {
        foreach (InstalledVoice voice in _synthesizer.GetInstalledVoices())
        {
            if (voice.Enabled && voice.VoiceInfo.Culture.TwoLetterISOLanguageName == language.Code)
                return voice;
        }
        return null;
    }

    private string GetInstalledVoiceNames()
    {
        var names = _synthesizer.GetInstalledVoices()
            .Select(v => $"{v.VoiceInfo.Name} ({v.VoiceInfo.Culture.Name})")
            .ToList();
        return names.Count > 0 ? string.Join(", ", names) : "yok";
    }

    public void Dispose()
    {
        _synthesizer.Dispose();
    }
}
