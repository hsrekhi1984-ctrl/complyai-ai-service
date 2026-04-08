using complyai_ai_service.Models;

namespace complyai_ai_service.Repositories;

public interface IAiProcessingRecordRepository
{
    Task<AiProcessingRecord> AddAsync(AiProcessingRecord record, CancellationToken cancellationToken = default);
}
