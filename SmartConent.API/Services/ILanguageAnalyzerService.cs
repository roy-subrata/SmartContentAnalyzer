using Azure.AI.TextAnalytics;

public interface ILanguageAnalyzerService
{
    Task<DocumentSentiment> AnalysisSentimentAsync(string text);
    Task<KeyPhraseCollection> AnalysisKeyPhraseAsync(string text);
    Task<CategorizedEntityCollection> AnalysisNameEntityRecognitionAsync(string text);
    Task<PiiEntityCollection> AnalysisPersonallyIdentifiableAsync(string text);
}
