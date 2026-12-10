using ComputerVisionApp.Services;
using Microsoft.JSInterop;

namespace ComputerVisionApp.Components.Pages
{
    public partial class Camera
    {
        private readonly IImageAnalysis _imageAnalysis;
        private bool isCameraRunning;
        private string? savedImagePath;

        public Camera(IImageAnalysis imageAnalysis)
        {
            _imageAnalysis = imageAnalysis;
        }

        public async ValueTask DisposeAsync()
        {
            await StopCamera();
        }

        private async Task StartCamera()
        {
            await JS.InvokeVoidAsync("cameraInterop.startVideo", "videoFeed");
            isCameraRunning = true;
        }

        private async Task TakePicture()
        {
            // Receive the binary Blob stream from JavaScript
            await using var streamRef = await JS.InvokeAsync<IJSStreamReference>(
                "cameraInterop.capturePhotoStream", "videoFeed", "captureCanvas");

            // Open a C# stream (allow up to 10 MB)
            await using var dataStream = await streamRef.OpenReadStreamAsync(maxAllowedSize: 10 * 1024 * 1024);

            // Save the photo to wwwroot/uploads
            var uploadsFolder = Path.Combine(Env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"photo_{DateTime.UtcNow:yyyyMMdd_HHmmss}.jpg";
            var fullPath = Path.Combine(uploadsFolder, fileName);

            await using var fileStream = File.Create(fullPath);
            await dataStream.CopyToAsync(fileStream);
            await fileStream.FlushAsync();
            fileStream.Position = 0;

            await _imageAnalysis.AnalyzeImageAsync(fileStream);

            // Update UI preview path
            savedImagePath = $"/uploads/{fileName}";
        }

        private async Task StopCamera()
        {
            if (isCameraRunning)
            {
                await JS.InvokeVoidAsync("cameraInterop.stopVideo", "videoFeed");
                isCameraRunning = false;
            }
        }
    }
}
