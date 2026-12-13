namespace ComputerVisionApp.Services
{
    using Microsoft.Extensions.AI;

    public interface IAiChatService
    {
        public Task<ChatResponse> GetResponseAsync(string prompt, CancellationToken cancellationToken = default);

        public Task<ChatResponse> GetResponseAsync(string prompt, byte[] imageData, string imageMimeType, CancellationToken cancellationToken = default);
    }
}
