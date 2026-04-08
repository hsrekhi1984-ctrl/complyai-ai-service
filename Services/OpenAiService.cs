using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using complyai_ai_service.Exceptions;
using complyai_ai_service.Options;
using Microsoft.Extensions.Options;

namespace complyai_ai_service.Services;

public class OpenAiService(
    HttpClient httpClient,
    IOptions<OpenAiOptions> options,
    ILogger<OpenAiService> logger) : IOpenAiService
{
    public async Task<string> CreateStructuredResponseAsync(
        string schemaName,
        object schema,
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        var apiKey = Environment.GetEnvironmentVariable(OpenAiOptions.ApiKeyEnvironmentVariable);

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException($"OpenAI API key is not configured. Set the {OpenAiOptions.ApiKeyEnvironmentVariable} environment variable before using this service.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, settings.BaseUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var payload = new
        {
            model = settings.Model,
            input = new object[]
            {
                new
                {
                    role = "system",
                    content = new object[]
                    {
                        new { type = "input_text", text = systemPrompt }
                    }
                },
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "input_text", text = userPrompt }
                    }
                }
            },
            text = new
            {
                format = new
                {
                    type = "json_schema",
                    name = schemaName,
                    strict = true,
                    schema
                }
            }
        };

        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("OpenAI API call failed with status {StatusCode}. Body: {Body}", (int)response.StatusCode, responseText);
            throw new ExternalServiceException("OpenAI API request failed.");
        }

        logger.LogInformation("OpenAI API request succeeded. RequestId: {RequestId}", response.Headers.TryGetValues("x-request-id", out var values) ? values.FirstOrDefault() : "n/a");

        return ExtractOutputText(responseText);
    }

    private static string ExtractOutputText(string responseText)
    {
        using var document = JsonDocument.Parse(responseText);
        var root = document.RootElement;

        if (root.TryGetProperty("output_text", out var outputText) && outputText.ValueKind == JsonValueKind.String)
        {
            return outputText.GetString() ?? string.Empty;
        }

        if (root.TryGetProperty("output", out var outputArray) && outputArray.ValueKind == JsonValueKind.Array)
        {
            foreach (var outputItem in outputArray.EnumerateArray())
            {
                if (!outputItem.TryGetProperty("content", out var contentArray) || contentArray.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var contentItem in contentArray.EnumerateArray())
                {
                    if (contentItem.TryGetProperty("text", out var textElement) && textElement.ValueKind == JsonValueKind.String)
                    {
                        return textElement.GetString() ?? string.Empty;
                    }

                    if (contentItem.TryGetProperty("refusal", out var refusalElement) && refusalElement.ValueKind == JsonValueKind.String)
                    {
                        throw new ExternalServiceException($"OpenAI refused the request: {refusalElement.GetString()}");
                    }
                }
            }
        }

        throw new ExternalServiceException("OpenAI API returned no structured text output.");
    }
}
