using Microsoft.EntityFrameworkCore;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Data;
using SkillHubTree.Api.DTOs.SkillNode;
using SkillHubTree.Api.Mappings;
using SkillHubTree.Api.Models;
using SkillHubTree.Api.Services.Domain;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;

public class SkillNodeService(AppDbContext dbContext, ICurrentUserService currentUserService) : ISkillNodeService
{
    public async Task<SkillNodeSummaryDTO> CreateAsync(
        Guid treeId,
        CreateSkillNodeRequestDTO request,
        CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var title = request.Title.Trim();
        if (string.IsNullOrEmpty(title))
        {
            throw new BadRequestException("Tên kỹ năng không được để trống.");
        }

        if (request.XpReward < 0)
        {
            throw new BadRequestException("Điểm XP thưởng không được nhỏ hơn 0.");
        }

        var tree = await dbContext.SkillTrees
            .FirstOrDefaultAsync(t => t.Id == treeId, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (tree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền chỉnh sửa cây kỹ năng này.");
        }

        var node = new SkillNode
        {
            SkillTreeId = tree.Id,
            Title = title,
            Description = request.Description?.Trim(),
            Status = SkillNodeStatus.Available,
            XpReward = request.XpReward,
            PositionX = request.PositionX,
            PositionY = request.PositionY
        };

        dbContext.SkillNodes.Add(node);
        tree.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return node.ToSummaryDto();
    }

    public async Task<SkillNodeSummaryDTO> UpdateAsync(
        Guid nodeId,
        UpdateSkillNodeRequestDTO request,
        CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var title = request.Title.Trim();
        if (string.IsNullOrEmpty(title))
        {
            throw new BadRequestException("Tên kỹ năng không được để trống.");
        }

        if (request.XpReward < 0)
        {
            throw new BadRequestException("Điểm XP thưởng không được nhỏ hơn 0.");
        }

        var node = await dbContext.SkillNodes
            .Include(n => n.SkillTree)
                .ThenInclude(t => t.Owner)
            .FirstOrDefaultAsync(n => n.Id == nodeId, ct)
            ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

        if (node.SkillTree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền chỉnh sửa kỹ năng này.");
        }

        if (node.Status == SkillNodeStatus.Completed && request.XpReward != node.XpReward)
        {
            var xpDelta = request.XpReward - node.XpReward;
            node.SkillTree.Owner.TotalXp = Math.Max(0, node.SkillTree.Owner.TotalXp + xpDelta);
        }

        node.Title = title;
        node.Description = request.Description?.Trim();
        node.XpReward = request.XpReward;
        node.PositionX = request.PositionX;
        node.PositionY = request.PositionY;
        node.SkillTree.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return node.ToSummaryDto();
    }

    public async Task<NodeStatusChangeResponse> UpdateStatusAsync(
        Guid nodeId,
        UpdateSkillNodeStatusRequestDTO request,
        CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        if (request.Status == SkillNodeStatus.Locked)
        {
            throw new BadRequestException("Trạng thái Locked do hệ thống tự quản lý dựa trên điều kiện tiên quyết.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

        var treeId = await dbContext.SkillNodes
            .AsNoTracking()
            .Where(n => n.Id == nodeId)
            .Select(n => (Guid?)n.SkillTreeId)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

        var tree = await dbContext.SkillTrees
            .Include(t => t.Owner)
            .Include(t => t.Nodes)
            .Include(t => t.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == treeId, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (tree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền cập nhật tiến độ cho kỹ năng này.");
        }

        var nodesById = tree.Nodes.ToDictionary(n => n.Id);
        var node = nodesById[nodeId];

        if (node.Status == SkillNodeStatus.Locked)
        {
            throw new BadRequestException("Kỹ năng này đang bị khóa. Hãy hoàn thành tất cả điều kiện tiên quyết trước.");
        }

        // Idempotent: gửi lại trạng thái giống hiện tại thì không cộng/trừ XP lần 2
        if (request.Status == node.Status)
        {
            await transaction.CommitAsync(ct);
            return new NodeStatusChangeResponse
            {
                Node = node.ToSummaryDto(),
                AffectedNodes = [],
                UserTotalXp = tree.Owner.TotalXp,
                UserLevel = tree.Owner.Level
            };
        }

        var directChildIds = tree.Edges
            .Where(e => e.PrerequisiteNodeId == nodeId)
            .Select(e => e.TargetNodeId)
            .Distinct()
            .ToList();

        var affectedNodes = new List<SkillNode>();

        if (request.Status == SkillNodeStatus.Completed)
        {
            node.Status = SkillNodeStatus.Completed;
            node.CompletedAt = DateTime.UtcNow;
            tree.Owner.TotalXp += node.XpReward;

            foreach (var childId in directChildIds)
            {
                var child = nodesById[childId];
                if (child.Status == SkillNodeStatus.Locked &&
                    SkillTreeGraphEvaluator.AreAllPrerequisitesCompleted(childId, nodesById, tree.Edges))
                {
                    child.Status = SkillNodeStatus.Available;
                    affectedNodes.Add(child);
                }
            }
        }
        else if (node.Status == SkillNodeStatus.Completed)
        {
            var completedChildren = directChildIds
                .Select(id => nodesById[id])
                .Where(c => c.Status == SkillNodeStatus.Completed)
                .ToList();

            if (completedChildren.Count > 0)
            {
                var childNames = string.Join(", ", completedChildren.Select(c => $"\"{c.Title}\""));
                throw new BadRequestException(
                    $"Không thể bỏ hoàn thành vì các kỹ năng phụ thuộc đã hoàn thành: {childNames}. Hãy bỏ hoàn thành chúng trước.");
            }

            node.Status = request.Status;
            node.CompletedAt = null;
            tree.Owner.TotalXp = Math.Max(0, tree.Owner.TotalXp - node.XpReward);

            foreach (var childId in directChildIds)
            {
                var child = nodesById[childId];
                if (child.Status is SkillNodeStatus.Available or SkillNodeStatus.InProgress)
                {
                    child.Status = SkillNodeStatus.Locked;
                    affectedNodes.Add(child);
                }
            }
        }
        else
        {
            // Available <-> InProgress
            node.Status = request.Status;
        }

        tree.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return new NodeStatusChangeResponse
        {
            Node = node.ToSummaryDto(),
            AffectedNodes = affectedNodes.Select(n => n.ToSummaryDto()).ToList(),
            UserTotalXp = tree.Owner.TotalXp,
            UserLevel = tree.Owner.Level
        };
    }

    public async Task DeleteAsync(Guid nodeId, CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var treeId = await dbContext.SkillNodes
            .AsNoTracking()
            .Where(n => n.Id == nodeId)
            .Select(n => (Guid?)n.SkillTreeId)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

        var tree = await dbContext.SkillTrees
            .Include(t => t.Owner)
            .Include(t => t.Nodes)
            .Include(t => t.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == treeId, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (tree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền xóa kỹ năng này.");
        }

        var node = tree.Nodes.FirstOrDefault(n => n.Id == nodeId)
            ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

        var directChildIds = tree.Edges
            .Where(e => e.PrerequisiteNodeId == nodeId)
            .Select(e => e.TargetNodeId)
            .Distinct()
            .ToList();

        if (node.Status == SkillNodeStatus.Completed)
        {
            tree.Owner.TotalXp = Math.Max(0, tree.Owner.TotalXp - node.XpReward);
        }

        var edgesToRemove = tree.Edges
            .Where(e => e.PrerequisiteNodeId == nodeId || e.TargetNodeId == nodeId)
            .ToList();

        var remainingEdges = tree.Edges
            .Where(e => e.PrerequisiteNodeId != nodeId && e.TargetNodeId != nodeId)
            .ToList();

        var remainingNodesById = tree.Nodes
            .Where(n => n.Id != nodeId)
            .ToDictionary(n => n.Id);

        dbContext.SkillEdges.RemoveRange(edgesToRemove);
        dbContext.SkillNodes.Remove(node);

        foreach (var childId in directChildIds)
        {
            if (remainingNodesById.TryGetValue(childId, out var child) &&
                child.Status == SkillNodeStatus.Locked &&
                SkillTreeGraphEvaluator.AreAllPrerequisitesCompleted(childId, remainingNodesById, remainingEdges))
            {
                child.Status = SkillNodeStatus.Available;
            }
        }

        tree.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<NodeBlockersResponse> GetBlockersAsync(Guid nodeId, CancellationToken ct = default)
    {
        var treeId = await dbContext.SkillNodes
            .AsNoTracking()
            .Where(n => n.Id == nodeId)
            .Select(n => (Guid?)n.SkillTreeId)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

        var tree = await dbContext.SkillTrees
            .AsNoTracking()
            .Include(t => t.Nodes)
            .Include(t => t.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == treeId, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (!tree.IsPublic && tree.OwnerId != currentUserService.UserId)
        {
            if (currentUserService.UserId is null)
            {
                throw new UnauthorizedAccessException("Vui lòng đăng nhập để xem cây kỹ năng riêng tư.");
            }

            throw new ForbiddenException("Bạn không có quyền xem kỹ năng này.");
        }

        var nodesById = tree.Nodes.ToDictionary(n => n.Id);
        var targetNode = nodesById[nodeId];

        var (directMissing, allMissing, actionable) =
            SkillTreeGraphEvaluator.GetMissingBlockers(nodeId, nodesById, tree.Edges);

        return new NodeBlockersResponse
        {
            TargetNode = targetNode.ToSummaryDto(),
            IsLocked = targetNode.Status == SkillNodeStatus.Locked,
            DirectMissingPrerequisites = directMissing.Select(n => n.ToSummaryDto()).ToList(),
            AllMissingPrerequisites = allMissing.Select(n => n.ToSummaryDto()).ToList(),
            ActionableNodes = actionable.Select(n => n.ToSummaryDto()).ToList()
        };
    }
}
