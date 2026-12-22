namespace SkillHubTree.Api.Models;
public class SkillTree
{
    public Guid Id {get;set;} = Guid.NewGuid();
    public User Owner { get; set; } = null!;
    public string? Description {get;set;}
    public required string Title {get;set;}
    public Guid OwnerId {get;set;}
    public int Size {get;set;}
    public bool IsPublic {get;set;} = false;
    public Guid? ForkedFromTreeId {get;set;}
    public int CloneCount {get;set;}
    public required Guid? CategoryId {get;set;} 
    public Category? Category {get;set;}= null!;
    public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }= DateTime.UtcNow;
    public List<SkillNode> Nodes { get; set; } = [];
    public List<SkillEdge> Edges { get; set; } = [];

    public bool findNode(Guid nodeId)
    {
        foreach(SkillNode node in this.Nodes)
        {
            if(node.Id == node.Id)
            {
                return true;
            }
        }
        return false;
    }
}
