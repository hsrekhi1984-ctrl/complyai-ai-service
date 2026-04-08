namespace complyai_ai_service.Models;

public class AiProcessingRecord
{
    public Guid Id { get; set; }

    public string OperationType { get; set; } = string.Empty;

    public string InputText { get; set; } = string.Empty;

    public string ResultJson { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
