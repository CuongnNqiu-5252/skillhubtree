using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SkillHubTree.Api.Models;

namespace SkillHubTree.Api.DTOs.SkillResources;

public record CreateSkillResourceRequest
{
    [Required, MaxLength(150)]
    public required string Title { get; init; }

    public ResourceType Type { get; init; }

    [MaxLength(500)]
    public string? Url { get; init; }

    public string? NoteContent { get; init; }
}

// Class with { get; set; } works best with ASP.NET Core [FromForm] file binding
public class UploadSkillResourceFileRequest
{
    [Required, MaxLength(150)]
    public required string Title { get; set; }

    [Required]
    public required IFormFile File { get; set; }

    public string? NoteContent { get; set; }
}

public record UpdateSkillResourceRequest
{
    [Required, MaxLength(150)]
    public required string Title { get; init; }

    public ResourceType? Type { get; init; }

    [MaxLength(500)]
    public string? Url { get; init; }

    public string? NoteContent { get; init; }
}

public record SkillResourceResponse
{
    public Guid Id { get; init; }
    public Guid SkillNodeId { get; init; }
    public required string Title { get; init; }
    public ResourceType Type { get; init; }
    public string? Url { get; init; }
    public string? NoteContent { get; init; }
    public string? FileName { get; init; }
    public string? ContentType { get; init; }
    public long? FileSizeBytes { get; init; }
    public DateTime CreatedAt { get; init; }
}