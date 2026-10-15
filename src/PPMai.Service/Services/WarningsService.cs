using OpenAI.Chat;

namespace PPMai.Service.Services;

public class WarningsService
{
    private readonly ChatClient _chat;
    public WarningsService(ChatClient chat) => _chat = chat;

    public Task<ClientResult<ChatCompletion>> ExtractAsync(string sourceText) =>
        _chat.CompleteChatAsync(
            ChatMessage.CreateSystemMessage(@"List every warning, caution and item of personal protective equipment
in the source. For each one return the step it belongs to, the level (DANGER, WARNING, CAUTION, NOTE)
and the exact wording of the source. Do not soften, merge or reword a safety statement:
regulated customers audit the wording."),
            ChatMessage.CreateUserMessage(sourceText));
}
