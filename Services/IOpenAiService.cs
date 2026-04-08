namespace complyai_ai_service.Services;

public interface IOpenAiService
{
    Task<string> CreateStructuredResponseAsync(
        string schemaName,
        object schema,
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);
}
