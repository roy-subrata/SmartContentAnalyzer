using System.Net.Http.Json;

namespace SmartContent.Web
{
    public class ContentAnalyzerService(HttpClient client)
    {
        private readonly HttpClient client = client;

        public async Task<AnalysisResult> AnalyzeContentAsync(ContentRequest request)
        {
            try
            {
                var response = await client.PostAsJsonAsync("api/analyze", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<AnalysisResult>();

                if (result == null)
                {
                    throw new InvalidOperationException("The API returned a null AnalysisResult.");
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during call api for AnalyzeContentAsync :.", ex);
                throw;
            }
        }
    }

    public record ContentRequest(string text);

    public record AnalysisResult(string sentiment,string keyPhrases,string namedEntities,string piiEntities);
   
 
}
