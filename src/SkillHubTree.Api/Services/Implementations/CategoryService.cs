using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Data;
using SkillHubTree.Api.DTOs.Categories;
using SkillHubTree.Api.Models;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;

public partial class CategoryService(AppDbContext dbContext) : ICategoryService
{
    public async Task<List<CategoryResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(
                c.Id,
                c.Name,
                c.Slug,
                c.Description,
                c.SkillTrees.Count))
            .ToListAsync(ct);
    }

    public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponse(
                c.Id,
                c.Name,
                c.Slug,
                c.Description,
                c.SkillTrees.Count))
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy danh mục.");
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        var name = request.Name.Trim();
        if (string.IsNullOrEmpty(name))
        {
            throw new BadRequestException("Tên danh mục không được để trống.");
        }

        var slug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? name : request.Slug);
        if (string.IsNullOrEmpty(slug))
        {
            throw new BadRequestException("Slug không hợp lệ.");
        }

        await EnsureUniqueAsync(name, slug, excludeId: null, ct);

        var category = new Category
        {
            Name = name,
            Slug = slug,
            Description = request.Description?.Trim()
        };

        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync(ct);

        return new CategoryResponse(category.Id, category.Name, category.Slug, category.Description, 0);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken ct = default)
    {
        var category = await dbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException("Không tìm thấy danh mục.");

        var name = request.Name.Trim();
        if (string.IsNullOrEmpty(name))
        {
            throw new BadRequestException("Tên danh mục không được để trống.");
        }

        var slug = GenerateSlug(string.IsNullOrWhiteSpace(request.Slug) ? name : request.Slug);
        if (string.IsNullOrEmpty(slug))
        {
            throw new BadRequestException("Slug không hợp lệ.");
        }

        await EnsureUniqueAsync(name, slug, excludeId: id, ct);

        category.Name = name;
        category.Slug = slug;
        category.Description = request.Description?.Trim();

        await dbContext.SaveChangesAsync(ct);

        var treeCount = await dbContext.SkillTrees.CountAsync(t => t.CategoryId == id, ct);
        return new CategoryResponse(category.Id, category.Name, category.Slug, category.Description, treeCount);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var category = await dbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException("Không tìm thấy danh mục.");

        // Khớp với DeleteBehavior.Restrict trong AppDbContext: chặn xóa nếu vẫn còn cây kỹ năng dùng danh mục này
        var hasTrees = await dbContext.SkillTrees.AnyAsync(t => t.CategoryId == id, ct);
        if (hasTrees)
        {
            throw new ConflictException("Không thể xóa danh mục đang có cây kỹ năng sử dụng.");
        }

        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync(ct);
    }

    private async Task EnsureUniqueAsync(string name, string slug, Guid? excludeId, CancellationToken ct)
    {
        var normalizedName = name.ToLowerInvariant();

        var exists = await dbContext.Categories.AnyAsync(
            c => (!excludeId.HasValue || c.Id != excludeId.Value) &&
                 (c.Name.ToLower() == normalizedName || c.Slug == slug),
            ct);

        if (exists)
        {
            throw new ConflictException("Tên hoặc slug danh mục đã tồn tại.");
        }
    }

    private static string GenerateSlug(string input)
    {
        // Chuyển tiếng Việt có dấu -> không dấu (vd: "Lập trình Web" -> "lap-trinh-web")
        var decomposed = input.Trim().ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var slug = NonAlphanumericRegex().Replace(sb.ToString(), "-").Trim('-');
        return slug.Length <= 50 ? slug : slug[..50].TrimEnd('-');
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericRegex();
}
