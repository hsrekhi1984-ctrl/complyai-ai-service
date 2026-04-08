namespace complyai_ai_service.Dtos;

public class AnalyzeDocumentAiResult
{
    public string Summary { get; set; } = string.Empty;

    public string RiskLevel { get; set; } = string.Empty;

    public List<ComplianceIssueResponse> Issues { get; set; } = new();
}
