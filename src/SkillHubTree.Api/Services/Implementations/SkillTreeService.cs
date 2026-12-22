using Microsoft.EntityFrameworkCore;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Data;
using SkillHubTree.Api.DTOs.SkillTrees;
using SkillHubTree.Api.Mappings;
using SkillHubTree.Api.Models;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;

public class SkillTreeService(AppDbContext dbContext, ICurrentUserService currentUserService) : ISkillTreeService
{
    public async Task<List<SkillTreeSummaryResponseDTO>> GetMyTreesAsync(CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        return await dbContext.SkillTrees
            .AsNoTracking()
            .Where(t => t.OwnerId == userId)
            .OrderByDescending(t => t.UpdatedAt)
            .Select(SkillTreeMappings.ToSummaryExpression)
            .ToListAsync(ct);
    }

    public async Task<List<SkillTreeSummaryResponseDTO>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        var userExists = await dbContext.Users.AnyAsync(u => u.Id == userId, ct);
        if (!userExists)
        {
            throw new NotFoundException("Không tìm thấy người dùng.");
        }

        var isOwner = currentUserService.UserId == userId;

        return await dbContext.SkillTrees
            .AsNoTracking()
            .Where(t => t.OwnerId == userId && (isOwner || t.IsPublic))
            .OrderByDescending(t => t.UpdatedAt)
            .Select(SkillTreeMappings.ToSummaryExpression)
            .ToListAsync(ct);
    }

    public async Task<SkillHubTreeDetailResponseDTO> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tree = await dbContext.SkillTrees
            .AsNoTracking()
            .Include(t => t.Owner)
            .Include(t => t.Category)
            .Include(t => t.Nodes)
            .Include(t => t.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (!tree.IsPublic && tree.OwnerId != currentUserService.UserId)
        {
            if (currentUserService.UserId is null)
            {
                throw new UnauthorizedAccessException("Vui lòng đăng nhập để xem cây kỹ năng riêng tư.");
            }

            throw new ForbiddenException("Bạn không có quyền xem cây kỹ năng này.");
        }

        return tree.ToDetailDto();
    }

    public async Task<SkillHubTreeDetailResponseDTO> CreateAsync(SkillTreeCreateRequestDTO request, CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var title = request.Title.Trim();
        if (string.IsNullOrEmpty(title))
        {
            throw new BadRequestException("Tiêu đề cây kỹ năng không được để trống.");
        }

        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("Không tìm thấy người dùng.");

        var category = await dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.CategoryId, ct)
            ?? throw new NotFoundException("Không tìm thấy danh mục.");

        var now = DateTime.UtcNow;
        var skillTree = new SkillTree
        {
            OwnerId = user.Id,
            Title = title,
            CategoryId = category.Id,
            IsPublic = request.IsPublic,
            Description = request.Description?.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.SkillTrees.Add(skillTree);
        await dbContext.SaveChangesAsync(ct);

        return skillTree.ToDetailDto(user, category);
    }

    public async Task<SkillHubTreeDetailResponseDTO> UpdateAsync(Guid id, SkillTreeUpdateRequest request, CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var title = request.Title.Trim();
        if (string.IsNullOrEmpty(title))
        {
            throw new BadRequestException("Tiêu đề cây kỹ năng không được để trống.");
        }

        var tree = await dbContext.SkillTrees
            .Include(t => t.Owner)
            .Include(t => t.Nodes)
            .Include(t => t.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (tree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền chỉnh sửa cây kỹ năng này.");
        }

        var category = await dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.CategoryId, ct)
            ?? throw new NotFoundException("Không tìm thấy danh mục.");

        tree.Title = title;
        tree.Description = request.Description?.Trim();
        tree.CategoryId = category.Id;
        tree.IsPublic = request.IsPublic;
        tree.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return tree.ToDetailDto(category: category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var tree = await dbContext.SkillTrees
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Không tìm thấy cây kỹ năng.");

        if (tree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền xóa cây kỹ năng này.");
        }

        dbContext.SkillTrees.Remove(tree);
        await dbContext.SaveChangesAsync(ct);
    }
}
