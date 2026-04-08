namespace complyai_ai_service.Models;

public class ComplianceIssue
{
    public string Title { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Recommendation { get; set; } = string.Empty;

    public string Reference { get; set; } = string.Empty;
}
