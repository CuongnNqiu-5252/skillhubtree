namespace SkillHubTree.Api.DTOs.SkillTrees;

using SkillHubTree.Api.DTOs.SkillEdges;
using SkillHubTree.Api.DTOs.SkillNode;
using SkillHubTree.Api.DTOs.Users;

public record SkillTreeSummaryResponseDTO
{
    public Guid Id { get; init; }
    public Guid OwnerId { get; init; }
    public required UserSumaryResponse Owner { get; init; }
    public Guid? CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public bool IsPublic { get; init; }
    public int TotalNodes { get; init; }
    public int CompletedNodes { get; init; }
    public double CompletionPercent =>
        TotalNodes == 0 ? 0 : Math.Round((double)CompletedNodes / TotalNodes * 100, 1);
    public int CloneCount { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record SkillHubTreeDetailResponseDTO
{
    public Guid Id { get; init; }
    public Guid OwnerId { get; init; }
    public required UserSumaryResponse Owner { get; init; }
    public string? CategoryName { get; init; }
    public Guid? CategoryId { get; init; }
    public bool IsPublic { get; init; }
    public int TotalNodes { get; init; }
    public int CompletedNodes { get; init; }
    public double CompletionPercent { get; init; }
    public int CloneCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public List<SkillNodeSummaryDTO> Nodes { get; init; } = [];
    public List<SkillEdgeSumaryResponseDTO> Edges { get; init; } = [];
    public Guid? ForkedFromTreeId { get; init; }
}