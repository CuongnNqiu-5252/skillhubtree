namespace SkillHubTree.Api.Models;

public enum SkillNodeStatus
{
    Locked,
    Available,
    InProgress,
    Completed
}

public class SkillNode
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SkillTreeId { get; set; }
    public SkillTree SkillTree { get; set; } = null!;
    public required string Title { get; set; }
    public string? Description { get; set; }
    public SkillNodeStatus Status { get; set; }
    public int XpReward { get; set; } = 50;
    public double PositionX { get; set; }
    public double PositionY { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<SkillEdge> IncomingEdges { get; set; } = [];
    public List<SkillEdge> OutgoingEdges { get; set; } = [];
    public List<SkillResource> Resources { get; set; } = [];
}
