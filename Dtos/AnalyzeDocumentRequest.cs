using System.ComponentModel.DataAnnotations;

namespace complyai_ai_service.Dtos;

public class AnalyzeDocumentRequest
{
    [Required]
    [MinLength(10)]
    public string Text { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DocumentType { get; set; } = "compliance-document";
}
