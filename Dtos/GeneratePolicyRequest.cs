using System.ComponentModel.DataAnnotations;

namespace complyai_ai_service.Dtos;

public class GeneratePolicyRequest
{
    [Required]
    [MinLength(10)]
    public string Text { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PolicyType { get; set; } = string.Empty;
}
