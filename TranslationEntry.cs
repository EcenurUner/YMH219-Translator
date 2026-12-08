using System;
using System.Collections.Generic;

namespace YMH219_Translator;

public class TranslationEntry
{
    public string SourceText { get; set; } = string.Empty;
    public string TranslatedText { get; set; } = string.Empty;
    public string SourceLang { get; set; } = string.Empty;
    public string TargetLang { get; set; } = string.Empty;
    public List<string> AlternativeMatches { get; set; } = new();
    public DateTime TranslatedAt { get; set; } = DateTime.Now;

    public override string ToString()
    {
        string shortSource = SourceText.Length > 28 ? SourceText.Substring(0, 28) + "..." : SourceText;
        string shortTarget = TranslatedText.Length > 28 ? TranslatedText.Substring(0, 28) + "..." : TranslatedText;
        return $"[{TranslatedAt:HH:mm:ss}] ({SourceLang}->{TargetLang}) {shortSource} => {shortTarget}";
    }
}
