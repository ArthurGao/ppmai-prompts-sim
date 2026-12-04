namespace PPMai.Service.Translation;

public class TranslationService(IChatClientFactory clients)
{
    private const string SystemTemplate = @"Translate the Process Picture Map steps below from {0} into {1}.
Keep step numbers, values, units and part numbers exactly as written.
Use the safety terms of the customer's glossary; never soften a warning.
If a term has no entry in the glossary, keep the English term in brackets after your translation.";

    public Task<string> TranslateAsync(string steps, string from, string to) =>
        clients.Default.CompleteAsync(string.Format(SystemTemplate, from, to), steps);

    public void EnsureSupported(string language)
    {
        if (!SupportedLanguages.Contains(language))
            throw new NotSupportedException($"Language {language} is not supported by PPMai translation yet, ask an administrator.");
    }

    private static readonly HashSet<string> SupportedLanguages = ["en", "de", "fr", "es", "ja", "zh"];
}
