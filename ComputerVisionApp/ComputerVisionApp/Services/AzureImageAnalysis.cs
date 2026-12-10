namespace ComputerVisionApp.Services
{
    using Azure;
    using Azure.AI.Vision.ImageAnalysis;

    public class AzureImageAnalysis : IImageAnalysis
    {
        private ILogger<AzureImageAnalysis> _logger;
        private IConfiguration _configuration;
        private readonly ImageAnalysisClient _imageAnalysisClient;

        public AzureImageAnalysis(ILogger<AzureImageAnalysis> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            var visionEndpoint = new Uri(_configuration.GetValue<string>("VISION_ENDPOINT"));
            var visionKey = _configuration.GetValue<string>("VISION_KEY");

            if (string.IsNullOrEmpty(visionEndpoint.ToString()) || string.IsNullOrEmpty(visionKey))
            {
                throw new InvalidOperationException("VISION_ENDPOINT and VISION_KEY must be set in the configuration.");
            }
            
            _imageAnalysisClient = new ImageAnalysisClient(
                visionEndpoint,
                new AzureKeyCredential(visionKey));
        }

        public async Task<ImageAnalysisResult> AnalyzeImageAsync(Stream imageStream)
        {
            try
            {
                await using var imageBuffer = new MemoryStream();
                await imageStream.CopyToAsync(imageBuffer);

                var imageBinaryData = BinaryData.FromBytes(imageBuffer.ToArray());
                var result = await _imageAnalysisClient.AnalyzeAsync(imageBinaryData, VisualFeatures.DenseCaptions);
                _logger.LogInformation("Image analysis completed successfully.");
                _logger.LogInformation($"{result.Value.ToString()}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing image.");
                throw;
            }
        }
    }
}
