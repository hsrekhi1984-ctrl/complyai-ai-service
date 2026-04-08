using System.Text.Json;
using complyai_ai_service.Dtos;
using complyai_ai_service.Models;
using complyai_ai_service.Repositories;

namespace complyai_ai_service.Services;

public class AiProcessingService(
    IOpenAiService openAiService,
    IAiProcessingRecordRepository aiProcessingRecordRepository,
    ILogger<AiProcessingService> logger) : IAiProcessingService
{
    public async Task<AnalyzeDocumentResponse> AnalyzeDocumentAsync(AnalyzeDocumentRequest request, CancellationToken cancellationToken = default)
    {
        var schema = new
        {
            type = "object",
            additionalProperties = false,
            properties = new
            {
                summary = new { type = "string" },
                riskLevel = new { type = "string", @enum = new[] { "Low", "Medium", "High", "Critical" } },
                issues = new
                {
                    type = "array",
                    items = ComplianceIssueSchema()
                }
            },
            required = new[] { "summary", "riskLevel", "issues" }
        };

        var systemPrompt = """
            You are a compliance analysis assistant.
            Analyze the provided document text and return JSON only.
            Identify concrete compliance issues, their severity, short descriptions, recommended fixes, and any useful references.
            """;

        var userPrompt = $"Document type: {request.DocumentType}\n\nDocument text:\n{request.Text}";
        var rawJson = await openAiService.CreateStructuredResponseAsync("document_compliance_analysis", schema, systemPrompt, userPrompt, cancellationToken);

        var parsed = JsonSerializer.Deserialize<AnalyzeDocumentAiResult>(rawJson, JsonOptions()) ?? new AnalyzeDocumentAiResult();

        await aiProcessingRecordRepository.AddAsync(new AiProcessingRecord
        {
            Id = Guid.NewGuid(),
            OperationType = "analyze-document",
            InputText = request.Text,
            ResultJson = rawJson,
            Model = "openai",
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        logger.LogInformation("Persisted AI analysis result for analyze-document request.");

        return new AnalyzeDocumentResponse
        {
            Summary = parsed.Summary,
            RiskLevel = parsed.RiskLevel,
            Issues = parsed.Issues
        };
    }

    public async Task<GeneratePolicyResponse> GeneratePolicyAsync(GeneratePolicyRequest request, CancellationToken cancellationToken = default)
    {
        var schema = new
        {
            type = "object",
            additionalProperties = false,
            properties = new
            {
                policyTitle = new { type = "string" },
                policyText = new { type = "string" },
                issues = new
                {
                    type = "array",
                    items = ComplianceIssueSchema()
                }
            },
            required = new[] { "policyTitle", "policyText", "issues" }
        };

        var systemPrompt = """
            You are a compliance policy generation assistant.
            Produce a concise policy draft based on the user's context and return JSON only.
            Also include any likely compliance gaps or unresolved issues in structured form.
            """;

        var userPrompt = $"Policy type: {request.PolicyType}\n\nContext:\n{request.Text}";
        var rawJson = await openAiService.CreateStructuredResponseAsync("policy_generation_result", schema, systemPrompt, userPrompt, cancellationToken);

        var parsed = JsonSerializer.Deserialize<GeneratePolicyAiResult>(rawJson, JsonOptions()) ?? new GeneratePolicyAiResult();

        await aiProcessingRecordRepository.AddAsync(new AiProcessingRecord
        {
            Id = Guid.NewGuid(),
            OperationType = "generate-policy",
            InputText = request.Text,
            ResultJson = rawJson,
            Model = "openai",
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        logger.LogInformation("Persisted AI analysis result for generate-policy request.");

        return new GeneratePolicyResponse
        {
            PolicyTitle = parsed.PolicyTitle,
            PolicyText = parsed.PolicyText,
            Issues = parsed.Issues
        };
    }

    private static object ComplianceIssueSchema()
    {
        return new
        {
            type = "object",
            additionalProperties = false,
            properties = new
            {
                title = new { type = "string" },
                severity = new { type = "string", @enum = new[] { "Low", "Medium", "High", "Critical" } },
                description = new { type = "string" },
                recommendation = new { type = "string" },
                reference = new { type = "string" }
            },
            required = new[] { "title", "severity", "description", "recommendation", "reference" }
        };
    }

    private static JsonSerializerOptions JsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }
}
