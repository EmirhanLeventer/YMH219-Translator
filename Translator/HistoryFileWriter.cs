using System.Text;

namespace Translator;

/// <summary>
/// Çeviri geçmişini okunabilir bir .txt dosyasına yazar.
/// </summary>
public static class HistoryFileWriter
{
    public static void Save(string path, List<TranslationRecord> records)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ÇEVİRİ GEÇMİŞİ");
        sb.AppendLine($"Kaydedilme zamanı: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine();

        foreach (TranslationRecord r in records)
        {
            sb.AppendLine($"[{r.Time:dd.MM.yyyy HH:mm:ss}] {r.Source.Name} → {r.Target.Name}");
            sb.AppendLine("Metin : " + r.SourceText);
            sb.AppendLine("Çeviri: " + r.TranslatedText);
            sb.AppendLine();
        }

        try
        {
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new TranslationException("Geçmiş dosyası kaydedilemedi:\n" + ex.Message, ex);
        }
    }
}
