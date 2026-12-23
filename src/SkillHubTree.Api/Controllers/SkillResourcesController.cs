using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillHubTree.Api.DTOs.SkillResources;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Controllers;

[ApiController]
[Route("api")]
public class SkillResourcesController(ISkillResourceService skillResourceService) : ControllerBase
{
    [HttpGet("nodes/{nodeId:guid}/resources")]
    public async Task<ActionResult<List<SkillResourceResponse>>> GetByNodeId(Guid nodeId, CancellationToken ct)
    {
        var resources = await skillResourceService.GetByNodeIdAsync(nodeId, ct);
        return Ok(resources);
    }

    [Authorize]
    [HttpPost("nodes/{nodeId:guid}/resources")]
    public async Task<ActionResult<SkillResourceResponse>> Create(
        Guid nodeId,
        CreateSkillResourceRequest request,
        CancellationToken ct)
    {
        var created = await skillResourceService.CreateAsync(nodeId, request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [Authorize]
    [HttpPost("nodes/{nodeId:guid}/resources/upload")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<SkillResourceResponse>> UploadFile(
        Guid nodeId,
        [FromForm] UploadSkillResourceFileRequest request,
        CancellationToken ct)
    {
        var created = await skillResourceService.UploadFileAsync(nodeId, request, ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [Authorize]
    [HttpPut("resources/{resourceId:guid}")]
    public async Task<ActionResult<SkillResourceResponse>> Update(
        Guid resourceId,
        UpdateSkillResourceRequest request,
        CancellationToken ct)
    {
        var updated = await skillResourceService.UpdateAsync(resourceId, request, ct);
        return Ok(updated);
    }

    [Authorize]
    [HttpDelete("resources/{resourceId:guid}")]
    public async Task<IActionResult> Delete(Guid resourceId, CancellationToken ct)
    {
        await skillResourceService.DeleteAsync(resourceId, ct);
        return NoContent();
    }
}
