namespace SkillHubTree.Api.Models;

public class Category
{
    public Guid Id {get;set;} = Guid.NewGuid();
    public required string Name {get;set;}
    public required string Slug {get;set;}
    public string? Description {get;set;}
    public List<SkillTree> SkillTrees{get;set;}=[];

}