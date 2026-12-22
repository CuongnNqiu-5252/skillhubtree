using Microsoft.EntityFrameworkCore;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Data;
using SkillHubTree.Api.DTOs.SkillEdges;
using SkillHubTree.Api.Mappings;
using SkillHubTree.Api.Models;
using SkillHubTree.Api.Services.Domain;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;

public class SkillEdgeService(AppDbContext dbContext, ICurrentUserService currentUserService) : ISkillEdgeService
{
    public async Task<SkillEdgeMutationResponseDTO> CreateAsync(
        Guid treeId,
        CreateSkillEdgeRequestDTO request,
        CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        if (request.PrerequisiteNodeId == request.TargetNodeId)
        {
            throw new BadRequestException("Một kỹ năng không thể tự làm điều kiện tiên quyết của chính nó.");
        }

        var tree = await dbContext.SkillTrees
            .Include(t => t.Nodes)
            .Include(t => t.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == treeId, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (tree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền chỉnh sửa cây kỹ năng này.");
        }

        var nodesById = tree.Nodes.ToDictionary(n => n.Id);
        if (!nodesById.TryGetValue(request.PrerequisiteNodeId, out var prerequisiteNode) ||
            !nodesById.TryGetValue(request.TargetNodeId, out var targetNode))
        {
            throw new NotFoundException("Không tìm thấy kỹ năng tiên quyết hoặc kỹ năng đích trong cây này.");
        }

        var alreadyExists = tree.Edges.Any(e =>
            e.PrerequisiteNodeId == request.PrerequisiteNodeId &&
            e.TargetNodeId == request.TargetNodeId);

        if (alreadyExists)
        {
            throw new ConflictException("Liên kết tiên quyết giữa hai kỹ năng này đã tồn tại.");
        }

        if (SkillTreeGraphEvaluator.WouldCreateCycle(tree.Edges, request.PrerequisiteNodeId, request.TargetNodeId))
        {
            throw new BadRequestException("Không thể tạo liên kết vì sẽ tạo thành vòng lặp (cycle) trong cây kỹ năng.");
        }

        if (prerequisiteNode.Status != SkillNodeStatus.Completed)
        {
            if (targetNode.Status is SkillNodeStatus.InProgress or SkillNodeStatus.Completed)
            {
                throw new BadRequestException(
                    "Không thể thêm điều kiện chưa hoàn thành chặn trước kỹ năng đang học hoặc đã hoàn thành.");
            }

            if (targetNode.Status == SkillNodeStatus.Available)
            {
                targetNode.Status = SkillNodeStatus.Locked;
            }
        }

        var edge = new SkillEdge
        {
            SkillTreeId = tree.Id,
            PrerequisiteNodeId = request.PrerequisiteNodeId,
            TargetNodeId = request.TargetNodeId
        };

        dbContext.SkillEdges.Add(edge);
        tree.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return new SkillEdgeMutationResponseDTO
        {
            Edge = edge.ToSummaryDto(),
            TargetNode = targetNode.ToSummaryDto()
        };
    }

    public async Task DeleteAsync(Guid edgeId, CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var edgeInfo = await dbContext.SkillEdges
            .AsNoTracking()
            .Where(e => e.Id == edgeId)
            .Select(e => new { e.Id, e.SkillTreeId })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy liên kết.");

        var tree = await dbContext.SkillTrees
            .Include(t => t.Nodes)
            .Include(t => t.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == edgeInfo.SkillTreeId, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (tree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền chỉnh sửa cây kỹ năng này.");
        }

        var edge = tree.Edges.FirstOrDefault(e => e.Id == edgeId)
            ?? throw new NotFoundException("Không tìm thấy liên kết.");

        var nodesById = tree.Nodes.ToDictionary(n => n.Id);
        var targetNode = nodesById[edge.TargetNodeId];

        dbContext.SkillEdges.Remove(edge);

        var remainingEdges = tree.Edges.Where(e => e.Id != edgeId);
        if (targetNode.Status == SkillNodeStatus.Locked &&
            SkillTreeGraphEvaluator.AreAllPrerequisitesCompleted(targetNode.Id, nodesById, remainingEdges))
        {
            targetNode.Status = SkillNodeStatus.Available;
        }

        tree.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);
    }
}
