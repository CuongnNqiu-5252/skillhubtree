using SkillHubTree.Api.DTOs.SkillResources;

namespace SkillHubTree.Api.Services.Interfaces;

public interface ISkillResourceService
{
    Task<List<SkillResourceResponse>> GetByNodeIdAsync(Guid nodeId, CancellationToken ct = default);
    Task<SkillResourceResponse> CreateAsync(Guid nodeId, CreateSkillResourceRequest request, CancellationToken ct = default);
    Task<SkillResourceResponse> UploadFileAsync(Guid nodeId, UploadSkillResourceFileRequest request, CancellationToken ct = default);
    Task<SkillResourceResponse> UpdateAsync(Guid resourceId, UpdateSkillResourceRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid resourceId, CancellationToken ct = default);
}
