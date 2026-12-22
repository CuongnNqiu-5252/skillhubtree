using SkillHubTree.Api.Models;

namespace SkillHubTree.Api.DTOs.SkillNode;

public record SkillNodeSummaryDTO
{
    public Guid Id { get; init; }
    public Guid SkillTreeId { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public SkillNodeStatus Status { get; init; }
    public int XpReward { get; init; }
    public double PositionX { get; init; }
    public double PositionY { get; init; }
    public DateTime? CompletedAt { get; init; }
}

public record NodeStatusChangeResponse
{
    public required SkillNodeSummaryDTO Node { get; init; }
    public List<SkillNodeSummaryDTO> AffectedNodes { get; init; } = [];
    public int UserTotalXp { get; init; }
    public int UserLevel { get; init; }
}

public record NodeBlockersResponse
{
    public required SkillNodeSummaryDTO TargetNode { get; init; }
    public bool IsLocked { get; init; }
    public List<SkillNodeSummaryDTO> DirectMissingPrerequisites { get; init; } = [];
    public List<SkillNodeSummaryDTO> AllMissingPrerequisites { get; init; } = [];
    public List<SkillNodeSummaryDTO> ActionableNodes { get; init; } = [];
}
