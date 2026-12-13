using Microsoft.Extensions.AI;

namespace ComputerVisionApp.Services
{
    public class OllamaChatService : IAiChatService
    {
        private readonly IChatClient _chatClient;

        public OllamaChatService(IChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        public async Task<ChatResponse> GetResponseAsync(string prompt, CancellationToken cancellationToken = default)
        {
            List<AIContent> contents = new List<AIContent>();
            contents.Add(new TextContent(prompt));

            var message = new ChatMessage(ChatRole.User, contents);


            var chatResponse = await _chatClient.GetResponseAsync(message);
            return chatResponse;
        }

        public async Task<ChatResponse> GetResponseAsync(string prompt, byte[] imageData, string imageMimeType, CancellationToken cancellationToken = default)
        {
            List<AIContent> contents = new List<AIContent>();
            contents.Add(new TextContent(prompt));

            if (imageData is { Length: > 0 } && !string.IsNullOrWhiteSpace(imageMimeType))
            {
                contents.Add(new DataContent(imageData, imageMimeType));
            }

            var message = new ChatMessage(ChatRole.User, contents);

            var chatResponse = await _chatClient.GetResponseAsync(message);
            return chatResponse;
        }
    }
}
