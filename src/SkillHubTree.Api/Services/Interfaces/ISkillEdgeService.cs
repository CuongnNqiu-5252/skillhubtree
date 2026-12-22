using SkillHubTree.Api.DTOs.SkillEdges;

namespace SkillHubTree.Api.Services.Interfaces;

public interface ISkillEdgeService
{
    Task<SkillEdgeMutationResponseDTO> CreateAsync(Guid treeId, CreateSkillEdgeRequestDTO request, CancellationToken ct = default);
    Task DeleteAsync(Guid edgeId, CancellationToken ct = default);
}
