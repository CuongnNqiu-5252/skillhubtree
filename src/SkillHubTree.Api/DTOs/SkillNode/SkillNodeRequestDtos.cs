using System.ComponentModel.DataAnnotations;
using SkillHubTree.Api.Models;

namespace SkillHubTree.Api.DTOs.SkillNode;

public record CreateSkillNodeRequestDTO(
    [Required, MaxLength(120)]
    string Title,
    [MaxLength(1000)]
    string? Description,
    double PositionX = 0,
    double PositionY = 0,
    [Range(0, 10000)]
    int XpReward = 50
);

public record UpdateSkillNodeRequestDTO(
    [Required, MaxLength(120)]
    string Title,
    [MaxLength(1000)]
    string? Description,
    double PositionX = 0,
    double PositionY = 0,
    [Range(0, 10000)]
    int XpReward = 50
);

public record UpdateSkillNodeStatusRequestDTO(
    SkillNodeStatus Status
);
