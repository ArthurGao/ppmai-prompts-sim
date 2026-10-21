using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace PPMai.Service.Review;

public class ConsistencyCheckFunction(IChatCompletionService chat)
{
    public async Task<string> CheckAsync(string source, string draft, CancellationToken ct)
    {
        var history = new ChatHistory();
        history.AddSystemMessage(
            "You compare a PPM draft with its source procedure. Report every warning, caution or " +
            "value that is missing from the draft, changed, or invented. Ignore wording that keeps the meaning. Answer in JSON: " +
            "[{\"step\": n, \"problem\": \"missing|changed|invented\", \"text\": \"...\"}].");
        history.AddUserMessage($"<source>{source}</source>\n<draft>{draft}</draft>");
        var reply = await chat.GetChatMessageContentAsync(history, cancellationToken: ct);
        return reply.Content ?? "[]";
    }
}
