using System.ComponentModel.DataAnnotations;

namespace SkillHubTree.Api.DTOs.SkillTrees;

public record SkillTreeCreateRequestDTO
(
    [MaxLength(1000)]
    string? Description,
    [Required, MaxLength(120)]
    string Title,
    Guid CategoryId,
    bool IsPublic
);

public record SkillTreeUpdateRequest(
    Guid CategoryId,
    [Required, MaxLength(120)]
    string Title,
    [MaxLength(1000)]
    string? Description,
    bool IsPublic
);