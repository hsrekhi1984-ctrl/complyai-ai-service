namespace complyai_ai_service.Dtos;

public class GeneratePolicyAiResult
{
    public string PolicyTitle { get; set; } = string.Empty;

    public string PolicyText { get; set; } = string.Empty;

    public List<ComplianceIssueResponse> Issues { get; set; } = new();
}
