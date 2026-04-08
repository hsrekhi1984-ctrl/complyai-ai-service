using complyai_ai_service.Dtos;

namespace complyai_ai_service.Services;

public interface IAiProcessingService
{
    Task<AnalyzeDocumentResponse> AnalyzeDocumentAsync(AnalyzeDocumentRequest request, CancellationToken cancellationToken = default);

    Task<GeneratePolicyResponse> GeneratePolicyAsync(GeneratePolicyRequest request, CancellationToken cancellationToken = default);
}
