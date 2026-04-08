namespace complyai_ai_service.Dtos;

public class AnalyzeDocumentResponse
{
    public string Summary { get; set; } = string.Empty;

    public string RiskLevel { get; set; } = string.Empty;

    public IReadOnlyCollection<ComplianceIssueResponse> Issues { get; set; } = Array.Empty<ComplianceIssueResponse>();
}
