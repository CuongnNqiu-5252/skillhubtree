using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillHubTree.Api.DTOs.SkillNode;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Controllers;

[ApiController]
[Route("api")]
public class SkillNodesController(ISkillNodeService skillNodeService) : ControllerBase
{
    [Authorize]
    [HttpPost("trees/{treeId:guid}/nodes")]
    public async Task<ActionResult<SkillNodeSummaryDTO>> Create(
        Guid treeId,
        CreateSkillNodeRequestDTO request,
        CancellationToken ct)
    {
        var created = await skillNodeService.CreateAsync(treeId, request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [Authorize]
    [HttpPut("nodes/{nodeId:guid}")]
    public async Task<ActionResult<SkillNodeSummaryDTO>> Update(
        Guid nodeId,
        UpdateSkillNodeRequestDTO request,
        CancellationToken ct)
    {
        var updated = await skillNodeService.UpdateAsync(nodeId, request, ct);
        return Ok(updated);
    }

    [Authorize]
    [HttpPatch("nodes/{nodeId:guid}/status")]
    public async Task<ActionResult<NodeStatusChangeResponse>> UpdateStatus(
        Guid nodeId,
        UpdateSkillNodeStatusRequestDTO request,
        CancellationToken ct)
    {
        var result = await skillNodeService.UpdateStatusAsync(nodeId, request, ct);
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("nodes/{nodeId:guid}")]
    public async Task<IActionResult> Delete(Guid nodeId, CancellationToken ct)
    {
        await skillNodeService.DeleteAsync(nodeId, ct);
        return NoContent();
    }

    [HttpGet("nodes/{nodeId:guid}/blockers")]
    public async Task<ActionResult<NodeBlockersResponse>> GetBlockers(Guid nodeId, CancellationToken ct)
    {
        var blockers = await skillNodeService.GetBlockersAsync(nodeId, ct);
        return Ok(blockers);
    }
}
