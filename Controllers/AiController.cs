using complyai_ai_service.Dtos;
using complyai_ai_service.Services;
using Microsoft.AspNetCore.Mvc;

namespace complyai_ai_service.Controllers;

[ApiController]
[Route("ai")]
public class AiController(IAiProcessingService aiProcessingService) : ControllerBase
{
    [HttpPost("analyze-document")]
    public async Task<ActionResult<AnalyzeDocumentResponse>> AnalyzeDocument([FromBody] AnalyzeDocumentRequest request, CancellationToken cancellationToken)
    {
        var response = await aiProcessingService.AnalyzeDocumentAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost("generate-policy")]
    public async Task<ActionResult<GeneratePolicyResponse>> GeneratePolicy([FromBody] GeneratePolicyRequest request, CancellationToken cancellationToken)
    {
        var response = await aiProcessingService.GeneratePolicyAsync(request, cancellationToken);
        return Ok(response);
    }
}
