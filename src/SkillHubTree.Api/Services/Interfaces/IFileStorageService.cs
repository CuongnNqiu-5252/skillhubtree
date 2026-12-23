namespace SkillHubTree.Api.Services.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadAsync(Stream fileStream, string fileKey, string contentType, CancellationToken ct = default);
    Task<string> GetPresignedUrlAsync(string fileKey, TimeSpan? expiry = null);
    Task DeleteAsync(string fileKey, CancellationToken ct = default);
}
