using SkillHubTree.Api.DTOs.SkillNode;

namespace SkillHubTree.Api.Services.Interfaces;

public interface ISkillNodeService
{
    Task<SkillNodeSummaryDTO> CreateAsync(Guid treeId, CreateSkillNodeRequestDTO request, CancellationToken ct = default);
    Task<SkillNodeSummaryDTO> UpdateAsync(Guid nodeId, UpdateSkillNodeRequestDTO request, CancellationToken ct = default);
    Task<NodeStatusChangeResponse> UpdateStatusAsync(Guid nodeId, UpdateSkillNodeStatusRequestDTO request, CancellationToken ct = default);
    Task DeleteAsync(Guid nodeId, CancellationToken ct = default);
    Task<NodeBlockersResponse> GetBlockersAsync(Guid nodeId, CancellationToken ct = default);
}
