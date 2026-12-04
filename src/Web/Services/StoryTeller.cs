using OpenAI.Chat;

namespace Web.Services;

public sealed class StoryTeller(ChatClient chatClient) : IStoryTeller
{
    private const string SystemPrompt = """
        Eres un cuentacuentos. Escribe en español un cuento breve (150-250 palabras) sobre la idea del usuario,
        con título y para todos los públicos. Devuelve solo el título y el cuento.
        """;

    public async Task<string> GenerateAsync(string idea, CancellationToken cancellationToken)
    {
        ChatMessage[] messages =
        [
            new SystemChatMessage(SystemPrompt),
            new UserChatMessage(idea)
        ];

        var completion = await chatClient.CompleteChatAsync(
            messages,
            cancellationToken: cancellationToken);

        var story = completion.Value.Content.FirstOrDefault()?.Text;
        if (string.IsNullOrWhiteSpace(story))
        {
            throw new InvalidOperationException("Microsoft Foundry returned an empty story.");
        }

        return story;
    }
}
