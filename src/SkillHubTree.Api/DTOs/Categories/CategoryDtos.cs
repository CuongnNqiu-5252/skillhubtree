using System.ComponentModel.DataAnnotations;

namespace SkillHubTree.Api.DTOs.Categories;

public record CreateCategoryRequest(
    [Required, MaxLength(40)] string Name,
    [MaxLength(50)] string? Slug = null,
    [MaxLength(250)] string? Description = null
);

public record UpdateCategoryRequest(
    [Required, MaxLength(40)] string Name,
    [MaxLength(50)] string? Slug = null,
    [MaxLength(250)] string? Description = null
);

public record CategoryResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    int TreeCount
);
