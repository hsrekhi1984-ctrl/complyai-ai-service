namespace complyai_ai_service.Options;

public class OpenAiOptions
{
    public const string SectionName = "OpenAi";
    public const string ApiKeyEnvironmentVariable = "OPENAI_API_KEY";

    public string BaseUrl { get; set; } = "https://api.openai.com/v1/responses";

    public string Model { get; set; } = "gpt-4o-mini";
}
