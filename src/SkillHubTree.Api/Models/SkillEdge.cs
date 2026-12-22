namespace SkillHubTree.Api.Models;

public class SkillEdge
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SkillTreeId { get; set; }
    public SkillTree SkillTree { get; set; } = null!;
    public Guid PrerequisiteNodeId { get; set; }
    public SkillNode PrerequisiteNode { get; set; } = null!;
    public Guid TargetNodeId { get; set; }
    public SkillNode TargetNode { get; set; } = null!;
}
