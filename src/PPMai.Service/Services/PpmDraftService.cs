using System.Text;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace PPMai.Service.Services;

/// <summary>Turns a customer's existing procedure into a Process Picture Map draft.</summary>
public class PpmDraftService
{
    private readonly ChatClient _chat;
    private readonly IPromptStore _prompts;
    private readonly ILogger<PpmDraftService> _logger;

    // Used when the prompt store has no active version (first deploy, store unreachable).
    private const string FallbackSystemPrompt = """
        You are PPMai, the assistant inside PPM Visual Documents.
        Turn the customer's procedure into a Process Picture Map draft: short numbered steps, one action each.
        Work only from the source. Never invent a step, a value, a part number or a warning.
        If the source is unclear, add a note for the author instead of guessing.
        """;

    public PpmDraftService(ChatClient chat, IPromptStore prompts, ILogger<PpmDraftService> logger)
    {
        _chat = chat;
        _prompts = prompts;
        _logger = logger;
    }

    public string BuildUserPrompt(SourceDocument doc, TenantSettings tenant)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Convert the procedure below into numbered steps for a Process Picture Map.");
        sb.AppendLine("Write one action per step and keep the order of the source.");
        sb.AppendLine($"Use the customer's house style "{tenant.StyleName}" and their document number format {tenant.DocNumberFormat}.");
        sb.AppendLine("<source>");
        sb.AppendLine(doc.Text);
        sb.AppendLine("</source>");
        return sb.ToString();
    }

    public async Task<string> DraftAsync(SourceDocument doc, TenantSettings tenant, CancellationToken ct)
    {
        _logger.LogInformation("Drafting PPM steps for tenant {TenantId} from document {DocumentId}", tenant.Id, doc.Id);
        var reply = await _chat.CompleteChatAsync(
            new SystemChatMessage(FallbackSystemPrompt),
            new UserChatMessage(BuildUserPrompt(doc, tenant)));
        return reply.Value.Content[0].Text;
    }
}
