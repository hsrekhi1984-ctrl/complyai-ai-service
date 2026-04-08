using complyai_ai_service.Models;
using Microsoft.EntityFrameworkCore;

namespace complyai_ai_service.Data;

public class AiProcessingDbContext(DbContextOptions<AiProcessingDbContext> options) : DbContext(options)
{
    public DbSet<AiProcessingRecord> AiProcessingRecords => Set<AiProcessingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiProcessingRecord>(entity =>
        {
            entity.ToTable("ai_processing_records");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.OperationType).IsRequired().HasMaxLength(100);
            entity.Property(item => item.InputText).IsRequired();
            entity.Property(item => item.ResultJson).IsRequired();
            entity.Property(item => item.Model).IsRequired().HasMaxLength(100);
            entity.Property(item => item.CreatedAt).IsRequired();
        });
    }
}
