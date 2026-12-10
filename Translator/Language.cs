namespace Translator;

/// <summary>
/// Bir dil: API'ye gönderilen kod (ör. "tr") ve ekranda görünen ad (ör. "Türkçe").
/// </summary>
public class Language
{
    public string Code { get; }
    public string Name { get; }

    public Language(string code, string name)
    {
        Code = code;
        Name = name;
    }

    /// <summary>Hazır dil listesi (ComboBox'larda gösterilir).</summary>
    public static readonly Language[] All =
    {
        new Language("tr", "Türkçe"),
        new Language("en", "İngilizce"),
        new Language("de", "Almanca"),
        new Language("fr", "Fransızca"),
        new Language("es", "İspanyolca"),
        new Language("it", "İtalyanca"),
        new Language("ru", "Rusça"),
        new Language("ar", "Arapça"),
        new Language("ja", "Japonca"),
    };

    // ComboBox listede bu metni gösterir
    public override string ToString() => Name;
}
