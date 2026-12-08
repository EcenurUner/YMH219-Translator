using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Speech.Synthesis;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Translator;

public class CeviriServisi : IDisposable
{
    private static readonly HttpClient httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    private SpeechSynthesizer? synthesizer;

    public CeviriServisi()
    {
        try
        {
            synthesizer = new SpeechSynthesizer();
            synthesizer.SetOutputToDefaultAudioDevice();
        }
        catch
        {
            synthesizer = null;
        }
    }

    public List<LanguageItem> GetSupportedLanguages()
    {
        return new List<LanguageItem>
        {
            new LanguageItem("Türkçe", "tr", "tr"),
            new LanguageItem("İngilizce", "en", "en"),
            new LanguageItem("Almanca", "de", "de"),
            new LanguageItem("Fransızca", "fr", "fr"),
            new LanguageItem("İspanyolca", "es", "es"),
            new LanguageItem("İtalyanca", "it", "it"),
            new LanguageItem("Rusça", "ru", "ru"),
            new LanguageItem("Arapça", "ar", "ar"),
            new LanguageItem("Japonca", "ja", "ja"),
            new LanguageItem("Korece", "ko", "ko")
        };
    }

    public async Task<TranslationEntry> TranslateAsync(string text, LanguageItem sourceLang, LanguageItem targetLang)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Lütfen çevrilecek bir metin veya kelime giriniz.");

        if (sourceLang.Code == targetLang.Code)
            throw new ArgumentException("Kaynak dil ve hedef dil aynı olamaz. Lütfen farklı diller seçiniz.");

        string encodedText = Uri.EscapeDataString(text.Trim());
        string apiUrl = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={sourceLang.Code}|{targetLang.Code}";

        try
        {
            using HttpResponseMessage response = await httpClient.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Çeviri sunucusu hata döndürdü (HTTP {(int)response.StatusCode}).");
            }

            string jsonResponse = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(jsonResponse);
            JsonElement root = doc.RootElement;

            int status = 200;
            if (root.TryGetProperty("responseStatus", out JsonElement statusElement))
            {
                if (statusElement.ValueKind == JsonValueKind.Number && statusElement.TryGetInt32(out int numStatus))
                    status = numStatus;
                else if (statusElement.ValueKind == JsonValueKind.String && int.TryParse(statusElement.GetString(), out int parsedStatus))
                    status = parsedStatus;
            }

            if (status != 200)
            {
                string details = root.TryGetProperty("responseDetails", out JsonElement detailEl)
                    ? detailEl.GetString() ?? "Bilinmeyen API hatası."
                    : "API isteği başarısız oldu.";
                throw new InvalidOperationException($"Çeviri servisi hatası ({status}): {details}");
            }

            string translatedText = string.Empty;
            if (root.TryGetProperty("responseData", out JsonElement responseData) &&
                responseData.TryGetProperty("translatedText", out JsonElement textElement))
            {
                translatedText = WebUtility.HtmlDecode(textElement.GetString() ?? string.Empty);
            }

            var alternatives = new List<string>();
            if (root.TryGetProperty("matches", out JsonElement matchesElement) &&
                matchesElement.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement matchItem in matchesElement.EnumerateArray())
                {
                    if (matchItem.TryGetProperty("translation", out JsonElement altEl))
                    {
                        string altText = WebUtility.HtmlDecode(altEl.GetString() ?? string.Empty).Trim();
                        if (!string.IsNullOrWhiteSpace(altText) &&
                            !altText.Equals(translatedText, StringComparison.OrdinalIgnoreCase) &&
                            !alternatives.Contains(altText, StringComparer.OrdinalIgnoreCase))
                        {
                            alternatives.Add(altText);
                        }
                    }

                    if (alternatives.Count >= 5)
                        break;
                }
            }

            return new TranslationEntry
            {
                SourceText = text.Trim(),
                TranslatedText = translatedText,
                SourceLang = sourceLang.Code.ToUpperInvariant(),
                TargetLang = targetLang.Code.ToUpperInvariant(),
                AlternativeMatches = alternatives,
                TranslatedAt = DateTime.Now
            };
        }
        catch (HttpRequestException)
        {
            throw new Exception("İnternet bağlantısı kurulamadı veya çeviri API sunucusuna erişilemiyor. Lütfen ağ bağlantınızı kontrol ediniz.");
        }
        catch (TaskCanceledException)
        {
            throw new Exception("Çeviri isteği zaman aşımına uğradı. İnternet bağlantınız yavaş veya kesik olabilir.");
        }
        catch (JsonException)
        {
            throw new Exception("Çeviri servisinden gelen JSON verisi çözümlenemedi.");
        }
    }

    public bool SpeakText(string text, string culturePrefix)
    {
        if (synthesizer == null || string.IsNullOrWhiteSpace(text))
            return false;

        try
        {
            synthesizer.SpeakAsyncCancelAll();

            if (!string.IsNullOrWhiteSpace(culturePrefix))
            {
                var matchingVoice = synthesizer.GetInstalledVoices()
                    .FirstOrDefault(v => v.Enabled && v.VoiceInfo.Culture.TwoLetterISOLanguageName.Equals(culturePrefix, StringComparison.OrdinalIgnoreCase));

                if (matchingVoice != null)
                    synthesizer.SelectVoice(matchingVoice.VoiceInfo.Name);
            }

            synthesizer.SpeakAsync(text);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void SaveHistoryToFile(IEnumerable<TranslationEntry> history, string filePath)
    {
        using var writer = new StreamWriter(filePath, false, new UTF8Encoding(true));
        writer.WriteLine("=================================================");
        writer.WriteLine("YMH219 - ÇOK DİLLİ SÖZLÜK VE ÇEVİRİ GEÇMİŞİ");
        writer.WriteLine($"Kayıt Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine("=================================================");
        writer.WriteLine();

        foreach (var item in history)
        {
            writer.WriteLine($"[{item.TranslatedAt:dd.MM.yyyy HH:mm:ss}] {item.SourceLang} -> {item.TargetLang}");
            writer.WriteLine($"Kaynak : {item.SourceText}");
            writer.WriteLine($"Çeviri : {item.TranslatedText}");
            if (item.AlternativeMatches.Count > 0)
            {
                writer.WriteLine($"Alternatifler: {string.Join(", ", item.AlternativeMatches)}");
            }
            writer.WriteLine("-------------------------------------------------");
        }
    }

    public void Dispose()
    {
        synthesizer?.SpeakAsyncCancelAll();
        synthesizer?.Dispose();
        synthesizer = null;
    }
}