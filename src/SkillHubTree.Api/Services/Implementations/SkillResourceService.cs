using Microsoft.EntityFrameworkCore;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Data;
using SkillHubTree.Api.DTOs.SkillResources;
using SkillHubTree.Api.Models;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;

public class SkillResourceService(
    AppDbContext dbContext,
    ICurrentUserService currentUserService,
    IFileStorageService fileStorageService) : ISkillResourceService
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".md", ".txt"
    };

    public async Task<List<SkillResourceResponse>> GetByNodeIdAsync(Guid nodeId, CancellationToken ct = default)
    {
        var nodeInfo = await dbContext.SkillNodes
            .AsNoTracking()
            .Where(n => n.Id == nodeId)
            .Select(n => new { n.Id, n.SkillTree.OwnerId, n.SkillTree.IsPublic })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

        var isOwner = currentUserService.UserId == nodeInfo.OwnerId;
        if (!nodeInfo.IsPublic && !isOwner)
        {
            if (currentUserService.UserId is null)
            {
                throw new UnauthorizedAccessException("Vui lòng đăng nhập để xem tài liệu của cây riêng tư.");
            }

            throw new ForbiddenException("Bạn không có quyền xem tài liệu của kỹ năng này.");
        }

        var query = dbContext.SkillResources
            .AsNoTracking()
            .Where(r => r.SkillNodeId == nodeId);

        // Keep personal notes private when non-owners view a public tree
        if (!isOwner)
        {
            query = query.Where(r => r.Type != ResourceType.Note);
        }

        var resources = await query
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(ct);

        var responses = new List<SkillResourceResponse>(resources.Count);
        foreach (var resource in resources)
        {
            responses.Add(await ToResponseAsync(resource));
        }

        return responses;
    }

    // public async Task<SkillResourceResponse> CreateAsync(
    //     Guid nodeId,
    //     CreateSkillResourceRequest request,
    //     CancellationToken ct = default)
    // {
    //     var userId = currentUserService.GetRequiredUserId();

    //     if (request.Type == ResourceType.File)
    //     {
    //         throw new BadRequestException("Để tải lên tệp tin, vui lòng dùng endpoint POST /api/nodes/{nodeId}/resources/upload.");
    //     }

    //     var (title, url, noteContent) = ValidateLinkOrNote(
    //         request.Title, request.Type, request.Url, request.NoteContent);

    //     var node = await dbContext.SkillNodes
    //         .Include(n => n.SkillTree)
    //         .FirstOrDefaultAsync(n => n.Id == nodeId, ct)
    //         ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

    //     if (node.SkillTree.OwnerId != userId)
    //     {
    //         throw new ForbiddenException("Bạn không có quyền thêm tài liệu vào kỹ năng này.");
    //     }

    //     var resource = new SkillResource
    //     {
    //         SkillNodeId = node.Id,
    //         Title = title,
    //         Type = request.Type,
    //         Url = url,
    //         NoteContent = noteContent,
    //         CreatedAt = DateTime.UtcNow
    //     };

    //     dbContext.SkillResources.Add(resource);
    //     node.SkillTree.UpdatedAt = DateTime.UtcNow;

    //     await dbContext.SaveChangesAsync(ct);

    //     return await ToResponseAsync(resource);
    // }
    public async Task<SkillResourceResponse> CreateAsync(Guid nodeId, CreateSkillResourceRequest req, CancellationToken ct = default)
    {
        var currentUserId = currentUserService.GetRequiredUserId();
        var node = await dbContext.SkillNodes
                    .Include(n=>n.SkillTree)
                    .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Không tìm thấy node");
        if(!node.SkillTree.Owner.Equals(currentUserId))
        {
            throw new ForbiddenException("Bạn không được phép");
        }
        var (title, url, noteContent) = ValidateLinkOrNote(req.Title, req.Type, req.Url, req.NoteContent);
        SkillResource skillResource = new SkillResource
        {
            SkillNodeId = node.Id,
            Title = title,
            Url = url,
            NoteContent = noteContent,
            CreatedAt = DateTime.UtcNow
        };
        dbContext.SkillResources.Add(skillResource);
        node.SkillTree.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);
        return await ToResponseAsync(skillResource);
    }
    public async Task<SkillResourceResponse> UploadFileAsync(
        Guid nodeId,
        UploadSkillResourceFileRequest request,
        CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var title = request.Title.Trim();
        if (string.IsNullOrEmpty(title))
        {
            throw new BadRequestException("Tiêu đề tài liệu không được để trống.");
        }

        var file = request.File;
        if (file is null || file.Length == 0)
        {
            throw new BadRequestException("Tệp tin tải lên không được để trống.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new BadRequestException("Kích thước tệp tin không được vượt quá 10 MB.");
        }

        var originalFileName = Path.GetFileName(file.FileName);
        var extension = Path.GetExtension(originalFileName);
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new BadRequestException(
                $"Định dạng tệp không được hỗ trợ. Chỉ chấp nhận: {string.Join(", ", AllowedExtensions)}.");
        }

        var node = await dbContext.SkillNodes
            .Include(n => n.SkillTree)
            .FirstOrDefaultAsync(n => n.Id == nodeId, ct)
            ?? throw new NotFoundException("Không tìm thấy kỹ năng.");

        if (node.SkillTree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền tải tệp tin lên kỹ năng này.");
        }

        var safeFileName = originalFileName.Replace(' ', '_');
        var fileKey = $"nodes/{nodeId}/{Guid.NewGuid()}_{safeFileName}";
        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        await using (var stream = file.OpenReadStream())
        {
            await fileStorageService.UploadAsync(stream, fileKey, contentType, ct);
        }

        var resource = new SkillResource
        {
            SkillNodeId = node.Id,
            Title = title,
            Type = ResourceType.File,
            NoteContent = request.NoteContent?.Trim(),
            FileKey = fileKey,
            FileName = originalFileName,
            ContentType = contentType,
            FileSizeBytes = file.Length,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            dbContext.SkillResources.Add(resource);
            node.SkillTree.UpdatedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(ct);
        }
        catch
        {
            // Clean up uploaded object if DB save fails so no orphan file remains in MinIO
            await fileStorageService.DeleteAsync(fileKey, ct);
            throw;
        }

        return await ToResponseAsync(resource);
    }

    public async Task<SkillResourceResponse> UpdateAsync(
        Guid resourceId,
        UpdateSkillResourceRequest request,
        CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var resource = await dbContext.SkillResources
            .Include(r => r.SkillNode)
                .ThenInclude(n => n.SkillTree)
            .FirstOrDefaultAsync(r => r.Id == resourceId, ct)
            ?? throw new NotFoundException("Không tìm thấy tài liệu.");

        if (resource.SkillNode.SkillTree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền chỉnh sửa tài liệu này.");
        }

        if (resource.Type == ResourceType.File)
        {
            if (request.Type.HasValue && request.Type.Value != ResourceType.File)
            {
                throw new BadRequestException("Không thể đổi loại của tài liệu dạng tệp tin. Hãy xóa và tạo mới.");
            }

            var fileTitle = request.Title.Trim();
            if (string.IsNullOrEmpty(fileTitle))
            {
                throw new BadRequestException("Tiêu đề tài liệu không được để trống.");
            }

            resource.Title = fileTitle;
            resource.NoteContent = request.NoteContent?.Trim();
        }
        else
        {
            var nextType = request.Type ?? resource.Type;
            if (nextType == ResourceType.File)
            {
                throw new BadRequestException("Không thể chuyển tài liệu liên kết/ghi chú sang dạng tệp tin.");
            }

            var (title, url, noteContent) = ValidateLinkOrNote(
                request.Title, nextType, request.Url, request.NoteContent);

            resource.Title = title;
            resource.Type = nextType;
            resource.Url = url;
            resource.NoteContent = noteContent;
        }

        resource.SkillNode.SkillTree.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);

        return await ToResponseAsync(resource);
    }

    public async Task DeleteAsync(Guid resourceId, CancellationToken ct = default)
    {
        var userId = currentUserService.GetRequiredUserId();

        var resource = await dbContext.SkillResources
            .Include(r => r.SkillNode)
                .ThenInclude(n => n.SkillTree)
            .FirstOrDefaultAsync(r => r.Id == resourceId, ct)
            ?? throw new NotFoundException("Không tìm thấy tài liệu.");

        if (resource.SkillNode.SkillTree.OwnerId != userId)
        {
            throw new ForbiddenException("Bạn không có quyền xóa tài liệu này.");
        }

        var fileKey = resource.FileKey;

        dbContext.SkillResources.Remove(resource);
        resource.SkillNode.SkillTree.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(fileKey))
        {
            await fileStorageService.DeleteAsync(fileKey, ct);
        }
    }

    private static (string Title, string? Url, string? NoteContent) ValidateLinkOrNote(
        string rawTitle,
        ResourceType type,
        string? rawUrl,
        string? rawNoteContent)
    {
        var title = rawTitle.Trim();
        if (string.IsNullOrEmpty(title))
        {
            throw new BadRequestException("Tiêu đề tài liệu không được để trống.");
        }

        var url = string.IsNullOrWhiteSpace(rawUrl) ? null : rawUrl.Trim();
        var noteContent = string.IsNullOrWhiteSpace(rawNoteContent) ? null : rawNoteContent.Trim();

        if (type == ResourceType.Note)
        {
            if (noteContent is null)
            {
                throw new BadRequestException("Nội dung ghi chú không được để trống đối với loại Note.");
            }

            if (url is not null && !IsValidHttpUrl(url))
            {
                throw new BadRequestException("Đường dẫn URL không hợp lệ (chỉ chấp nhận http hoặc https).");
            }
        }
        else
        {
            if (url is null || !IsValidHttpUrl(url))
            {
                throw new BadRequestException("Tài liệu dạng liên kết bắt buộc có URL hợp lệ (http hoặc https).");
            }
        }

        return (title, url, noteContent);
    }

    private static bool IsValidHttpUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    private async Task<SkillResourceResponse> ToResponseAsync(SkillResource resource)
    {
        var resolvedUrl = !string.IsNullOrWhiteSpace(resource.FileKey)
            ? await fileStorageService.GetPresignedUrlAsync(resource.FileKey)
            : resource.Url;

        return new SkillResourceResponse
        {
            Id = resource.Id,
            SkillNodeId = resource.SkillNodeId,
            Title = resource.Title,
            Type = resource.Type,
            Url = resolvedUrl,
            NoteContent = resource.NoteContent,
            FileName = resource.FileName,
            ContentType = resource.ContentType,
            FileSizeBytes = resource.FileSizeBytes,
            CreatedAt = resource.CreatedAt
        };
    }
}
