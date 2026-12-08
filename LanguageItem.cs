namespace YMH219_Translator;

public class LanguageItem
{
    public string Name { get; set; }
    public string Code { get; set; }
    public string SpeechCulturePrefix { get; set; }

    public LanguageItem(string name, string code, string speechCulturePrefix = "")
    {
        Name = name;
        Code = code;
        SpeechCulturePrefix = speechCulturePrefix;
    }

    public override string ToString()
    {
        return $"{Name} ({Code})";
    }
}
