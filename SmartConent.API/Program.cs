using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.AI.TextAnalytics;
using Microsoft.AspNetCore.Mvc;
using SmartConent.API.Services;
using Sprache;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

var AZURE_KEY = configuration["AZURE_KEY"]
    ?? throw new ArgumentNullException("Please Provide AZURE_KEY!");
var AZURE_ENDPOINT = configuration["AZURE_ENDPOINT"]
    ?? throw new ArgumentNullException("Please Provide ENDPOINT!");

builder.Services.AddSingleton(_ => new TextAnalyticsClient(new Uri(AZURE_ENDPOINT), new AzureKeyCredential(AZURE_KEY)));

builder.Services.AddScoped<ILanguageAnalyzerService, LanguageAnalyzerService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://localhost:7186") // <-- Use your Blazor client URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });

});
var app = builder.Build();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/live", () => "Hello, SmartContent API!");

app.MapPost("api/analyze", async ([FromBody] SubmitContentRequest request, ILanguageAnalyzerService languageAnalyzerService) =>
{
    if (request is null)
        return Results.BadRequest(new { error = "Request body cannot be null." });

    var sentiment = await languageAnalyzerService.AnalysisSentimentAsync(request.text);
    var keyPhrase = await languageAnalyzerService.AnalysisKeyPhraseAsync(request.text);
    var namedEntity = await languageAnalyzerService.AnalysisNameEntityRecognitionAsync(request.text);
    var piiEntity = await languageAnalyzerService.AnalysisPersonallyIdentifiableAsync(request.text);

    var sentimentresponse = sentiment is not null
    ? $"The overall sentiment is with a confidence score of {sentiment.ConfidenceScores.Positive:P1} positive, {sentiment.ConfidenceScores.Neutral:P1} neutral, and {sentiment.ConfidenceScores.Negative:P1} negative."
    : "I'm sorry, I couldn't analyze the sentiment of the provided content.";

    var keyPhraseresponse = keyPhrase is not null && keyPhrase.Count() > 0
                    ? $"\nKey phrases identified: {string.Join(", ", keyPhrase)}."
                    : "\nNo key phrases were identified in the provided content.";

    var namedEntityresponse = namedEntity is not null && namedEntity.Count() > 0
        ? $"\nEntities recognized: {string.Join(", ", namedEntity.Select(e => $"{e.Text} {e.ConfidenceScore}"))}."
        : "\nNo entities were recognized in the provided content.";

    var piiEntityresponse = piiEntity is not null && piiEntity.Count() > 0
                ? $"\nEntities recognized: {string.Join(", ", piiEntity.Select(e => $"{e.Text} {e.ConfidenceScore}"))}."
        : "\nThe language of the provided content could not be detected.";

    return Results.Ok(new
    {
        sentiment = sentimentresponse,
        keyPhrases = keyPhraseresponse,
        namedEntities = namedEntityresponse,
        piiEntities = piiEntityresponse
    });
});
await app.RunAsync();

public record SubmitContentRequest([MaxLength(200)][Required()] string text);