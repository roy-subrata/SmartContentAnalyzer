using Azure.AI.TextAnalytics;

namespace SmartConent.API.Services
{
    public class LanguageAnalyzerService(
        ILogger<LanguageAnalyzerService> logger,
        TextAnalyticsClient textAnalyticsClient) : ILanguageAnalyzerService
    {
        public async Task<KeyPhraseCollection> AnalysisKeyPhraseAsync(string text)
        {
            try
            {
                logger.LogInformation("Starting key phrase analysis.");
                var response = await textAnalyticsClient.ExtractKeyPhrasesAsync(text);
                logger.LogInformation("Key phrase analysis completed successfully.");
                return response.Value;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during key phrase analysis.");
                throw;
            }
        }

        public async Task<CategorizedEntityCollection> AnalysisNameEntityRecognitionAsync(string text)
        {
            try
            {
                logger.LogInformation("Starting name entity recognition analysis.");
                var response = await textAnalyticsClient.RecognizeEntitiesAsync(text);
                logger.LogInformation("Name entity recognition analysis completed successfully.");
                return response.Value;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during name entity recognition analysis");
                throw;
            }
        }

        public async Task<PiiEntityCollection> AnalysisPersonallyIdentifiableAsync(string text)
        {
            try
            {
                logger.LogInformation("Starting personal idenetifieable analysis.");
                var response = await textAnalyticsClient.RecognizePiiEntitiesAsync(text);
                logger.LogInformation("Personal idenetifieable analysis completed successfully.");
                return response.Value;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during personal idenetifieable analysis");
                throw;
            }
        }

        public async Task<DocumentSentiment> AnalysisSentimentAsync(string text)
        {
            try
            {
                logger.LogInformation("Starting sentiment analysis.");
                var response = await textAnalyticsClient.AnalyzeSentimentAsync(text);
                logger.LogInformation("Sentiment analysis completed successfully.");
                return response.Value;

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
