namespace SkillHubTree.Api.Models;

public enum ResourceType
{
    Article,
    Video,
    Course,
    Documentation,
    Note,
    File
}

public class SkillResource
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SkillNodeId { get; set; }
    public SkillNode SkillNode { get; set; } = null!;
    public required string Title { get; set; }
    public ResourceType Type { get; set; }
    public string? Url { get; set; }
    public string? NoteContent { get; set; }
    public string? FileKey {get; set;}
    public string? FileName {get;set;}
    public string? ContentType {get;set;}
    public long? FileSizeBytes{get; init;} 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
