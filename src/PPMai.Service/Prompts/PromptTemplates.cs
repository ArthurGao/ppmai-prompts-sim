namespace PPMai.Service.Prompts;

/// <summary>Prompts for the title and scope page of a PPM, kept next to the code that sends them.</summary>
public static class PromptTemplates
{
    public const string TitleSystemPrompt =
        "You write the title of a Process Picture Map. Use the customer's own name for the task. " +
        "Never add a brand, a version number or a date that the source does not give.";

    public static string ScopeUserPrompt(string equipment, string site, string sourceText) => $"""
        Write the scope section of a Process Picture Map for {equipment} at {site}.
        Say what the procedure covers and what it does not cover, in two short paragraphs. List the isolation points the source names; never invent one.
        Keep the title under 10 words.
        <source>
        {sourceText}
        </source>
        """;
}
