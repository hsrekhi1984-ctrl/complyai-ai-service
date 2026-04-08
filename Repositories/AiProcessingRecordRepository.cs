using complyai_ai_service.Data;
using complyai_ai_service.Models;

namespace complyai_ai_service.Repositories;

public class AiProcessingRecordRepository(AiProcessingDbContext dbContext) : IAiProcessingRecordRepository
{
    public async Task<AiProcessingRecord> AddAsync(AiProcessingRecord record, CancellationToken cancellationToken = default)
    {
        dbContext.AiProcessingRecords.Add(record);
        await dbContext.SaveChangesAsync(cancellationToken);
        return record;
    }
}
