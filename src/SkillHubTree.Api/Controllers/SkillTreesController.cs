using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillHubTree.Api.DTOs.SkillTrees;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Controllers;

[ApiController]
[Route("api/trees")]
public class SkillTreesController(ISkillTreeService skillTreeService) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<SkillTreeSummaryResponseDTO>>> GetMyTrees(CancellationToken ct)
    {
        var trees = await skillTreeService.GetMyTreesAsync(ct);
        return Ok(trees);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<List<SkillTreeSummaryResponseDTO>>> GetByUserId(Guid userId, CancellationToken ct)
    {
        var trees = await skillTreeService.GetByUserIdAsync(userId, ct);
        return Ok(trees);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SkillHubTreeDetailResponseDTO>> GetById(Guid id, CancellationToken ct)
    {
        var tree = await skillTreeService.GetByIdAsync(id, ct);
        return Ok(tree);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<SkillHubTreeDetailResponseDTO>> Create(
        SkillTreeCreateRequestDTO request,
        CancellationToken ct)
    {
        var created = await skillTreeService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SkillHubTreeDetailResponseDTO>> Update(
        Guid id,
        SkillTreeUpdateRequest request,
        CancellationToken ct)
    {
        var updated = await skillTreeService.UpdateAsync(id, request, ct);
        return Ok(updated);
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await skillTreeService.DeleteAsync(id, ct);
        return NoContent();
    }
}
