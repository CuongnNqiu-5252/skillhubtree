using System.Linq.Expressions;
using SkillHubTree.Api.DTOs.SkillEdges;
using SkillHubTree.Api.DTOs.SkillNode;
using SkillHubTree.Api.DTOs.SkillTrees;
using SkillHubTree.Api.DTOs.Users;
using SkillHubTree.Api.Models;

namespace SkillHubTree.Api.Mappings;

public static class SkillTreeMappings
{
    public static UserSumaryResponse ToSummaryDto(this User user) =>
        new(user.Id, user.Username, user.Email);

    public static SkillNodeSummaryDTO ToSummaryDto(this SkillNode node) =>
    new()
    {
        Id = node.Id,
        SkillTreeId = node.SkillTreeId,
        Title = node.Title,
        Description = node.Description,
        Status = node.Status,
        XpReward = node.XpReward,
        PositionX = node.PositionX,
        PositionY = node.PositionY,
        CompletedAt = node.CompletedAt
    };

    public static SkillEdgeSumaryResponseDTO ToSummaryDto(this SkillEdge edge) =>
        new(edge.Id, edge.PrerequisiteNodeId, edge.TargetNodeId);

    /// <summary>
    /// Dùng trực tiếp trong EF Core .Select(SkillTreeMappings.ToSummaryExpression)
    /// để dịch sang SQL tối ưu (chỉ SELECT cột cần thiết và COUNT trực tiếp ở PostgreSQL).
    /// Dùng chung được cho cả GET /api/trees và GET /api/hub/trees.
    /// </summary>
    public static Expression<Func<SkillTree, SkillTreeSummaryResponseDTO>> ToSummaryExpression =>
        t => new SkillTreeSummaryResponseDTO
        {
            Id = t.Id,
            OwnerId = t.OwnerId,
            Owner = new UserSumaryResponse(t.Owner.Id, t.Owner.Username, t.Owner.Email),
            CategoryId = t.CategoryId,
            CategoryName = t.Category != null ? t.Category.Name : null,
            Title = t.Title,
            Description = t.Description,
            IsPublic = t.IsPublic,
            TotalNodes = t.Nodes.Count,
            CompletedNodes = t.Nodes.Count(n => n.Status == SkillNodeStatus.Completed),
            CloneCount = t.CloneCount,
            UpdatedAt = t.UpdatedAt
        };

    /// <summary>
    /// Map Entity SkillTree đã tải trong RAM sang DTO tóm tắt.
    /// </summary>
    public static SkillTreeSummaryResponseDTO ToSummaryDto(
        this SkillTree tree,
        User? owner = null,
        Category? category = null)
    {
        var resolvedOwner = owner ?? tree.Owner;
        var resolvedCategory = category ?? tree.Category;

        return new SkillTreeSummaryResponseDTO
        {
            Id = tree.Id,
            OwnerId = tree.OwnerId,
            Owner = resolvedOwner.ToSummaryDto(),
            CategoryId = tree.CategoryId,
            CategoryName = resolvedCategory?.Name,
            Title = tree.Title,
            Description = tree.Description,
            IsPublic = tree.IsPublic,
            TotalNodes = tree.Nodes.Count,
            CompletedNodes = tree.Nodes.Count(n => n.Status == SkillNodeStatus.Completed),
            CloneCount = tree.CloneCount,
            UpdatedAt = tree.UpdatedAt
        };
    }

    /// <summary>
    /// Map Entity SkillTree sang DTO chi tiết (dùng chung cho Create, GetById, Update, Hub, Fork).
    /// - Khi Create: gọi skillTree.ToDetailDto(user, category)
    /// - Khi GetById (đã Include Owner, Category, Nodes, Edges): gọi skillTree.ToDetailDto()
    /// </summary>
    public static SkillHubTreeDetailResponseDTO ToDetailDto(
        this SkillTree tree,
        User? owner = null,
        Category? category = null)
    {
        var resolvedOwner = owner ?? tree.Owner;
        var resolvedCategory = category ?? tree.Category;

        var totalNodes = tree.Nodes.Count;
        var completedNodes = tree.Nodes.Count(n => n.Status == SkillNodeStatus.Completed);

        return new SkillHubTreeDetailResponseDTO
        {
            Id = tree.Id,
            OwnerId = tree.OwnerId,
            Owner = resolvedOwner.ToSummaryDto(),
            CategoryId = tree.CategoryId,
            CategoryName = resolvedCategory?.Name,
            IsPublic = tree.IsPublic,
            TotalNodes = totalNodes,
            CompletedNodes = completedNodes,
            CompletionPercent = CalculateCompletionPercent(totalNodes, completedNodes),
            CloneCount = tree.CloneCount,
            CreatedAt = tree.CreatedAt,
            UpdatedAt = tree.UpdatedAt,
            Title = tree.Title,
            Description = tree.Description,
            Nodes = tree.Nodes.Select(n => n.ToSummaryDto()).ToList(),
            Edges = tree.Edges.Select(e => e.ToSummaryDto()).ToList(),
            ForkedFromTreeId = tree.ForkedFromTreeId
        };
    }

    private static double CalculateCompletionPercent(int totalNodes, int completedNodes) =>
        totalNodes == 0 ? 0 : Math.Round((double)completedNodes / totalNodes * 100, 1);
}
