using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillHubTree.Api.DTOs.SkillEdges;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class SkillEdgesController(ISkillEdgeService skillEdgeService) : ControllerBase
{
    [HttpPost("trees/{treeId:guid}/edges")]
    public async Task<ActionResult<SkillEdgeMutationResponseDTO>> Create(
        Guid treeId,
        CreateSkillEdgeRequestDTO request,
        CancellationToken ct)
    {
        var created = await skillEdgeService.CreateAsync(treeId, request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpDelete("edges/{edgeId:guid}")]
    public async Task<IActionResult> Delete(Guid edgeId, CancellationToken ct)
    {
        await skillEdgeService.DeleteAsync(edgeId, ct);
        return NoContent();
    }
}
