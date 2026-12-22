using SkillHubTree.Api.DTOs.SkillTrees;

namespace SkillHubTree.Api.Services.Interfaces;

public interface ISkillTreeService
{
    Task<List<SkillTreeSummaryResponseDTO>> GetMyTreesAsync(CancellationToken ct = default);
    Task<List<SkillTreeSummaryResponseDTO>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<SkillHubTreeDetailResponseDTO> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SkillHubTreeDetailResponseDTO> CreateAsync(SkillTreeCreateRequestDTO request, CancellationToken ct = default);
    Task<SkillHubTreeDetailResponseDTO> UpdateAsync(Guid id, SkillTreeUpdateRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
