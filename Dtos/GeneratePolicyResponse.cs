namespace complyai_ai_service.Dtos;

public class GeneratePolicyResponse
{
    public string PolicyTitle { get; set; } = string.Empty;

    public string PolicyText { get; set; } = string.Empty;

    public IReadOnlyCollection<ComplianceIssueResponse> Issues { get; set; } = Array.Empty<ComplianceIssueResponse>();
}
