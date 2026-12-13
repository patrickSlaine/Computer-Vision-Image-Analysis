using ComputerVisionApp.Services;
using Microsoft.Extensions.AI;

namespace ComputerVisionApp.Components.Pages
{
    public partial class AiImageProcessing
    {
        private readonly IAiChatService _aiChatService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        protected bool isProcessingComplete;
        protected ChatResponse response;
        public AiImageProcessing(IAiChatService aiChatService, IWebHostEnvironment webHostEnvironment)
        {
            _aiChatService = aiChatService;
            _webHostEnvironment = webHostEnvironment;
            isProcessingComplete = false;
        }

        public async Task UploadImageToProcessingWithAi()
        {
            // Example prompt for AI processing
            string prompt = "This is an image of Patrick Slaine, using the image metadata create a concise blog caption for this image. It must be a one sentence caption which focuses on the important details, picture of who, when it was taken, where it was";
            // Assuming you have the image data and MIME type from the uploaded image
            byte[] imageData = await GetUploadedImageDataAsync(); // Implement this method to get the uploaded image data
            string imageMimeType = "image/webp"; // Adjust based on the actual MIME type of the uploaded image
            response = await _aiChatService.GetResponseAsync(prompt, imageData, imageMimeType);
            // Handle the response as needed (e.g., display it in the UI)
            Console.WriteLine(response.ToString());
            isProcessingComplete = true;
        }

        private async Task<byte[]> GetUploadedImageDataAsync()
        {
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "kalkarriNp.webp");
            return await File.ReadAllBytesAsync(filePath);
        }
    }
}
