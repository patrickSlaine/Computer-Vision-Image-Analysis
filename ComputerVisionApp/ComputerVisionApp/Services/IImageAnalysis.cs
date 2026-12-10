using Azure.AI.Vision.ImageAnalysis;

namespace ComputerVisionApp.Services
{
    public interface IImageAnalysis
    {
        Task<ImageAnalysisResult> AnalyzeImageAsync(Stream imageStream);
    }
}
