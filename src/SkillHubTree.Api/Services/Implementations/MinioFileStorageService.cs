using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Microsoft.Extensions.Options;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;

public class MinioFileStorageService(
    IAmazonS3 s3Client,
    IOptions<StorageSettings> options) : IFileStorageService
{
    private readonly StorageSettings _settings = options.Value;

    public async Task<string> UploadAsync(
        Stream fileStream,
        string fileKey,
        string contentType,
        CancellationToken ct = default)
    {
        // 1. Auto-create bucket on first upload if it doesn't exist yet
        if (!await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, _settings.BucketName))
        {
            await s3Client.PutBucketAsync(new PutBucketRequest { BucketName = _settings.BucketName }, ct);
        }

        // 2. Upload stream to MinIO
        var request = new PutObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = fileKey,
            InputStream = fileStream,
            ContentType = contentType
        };

        await s3Client.PutObjectAsync(request, ct);
        return fileKey;
    }

    public Task<string> GetPresignedUrlAsync(string fileKey, TimeSpan? expiry = null)
    {
        // Important for local MinIO: match HTTP vs HTTPS from Endpoint!
        var protocol = _settings.Endpoint.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            ? Protocol.HTTPS
            : Protocol.HTTP;

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _settings.BucketName,
            Key = fileKey,
            Verb = HttpVerb.GET,
            Protocol = protocol,
            Expires = DateTime.UtcNow.Add(expiry ?? TimeSpan.FromMinutes(15))
        };

        return s3Client.GetPreSignedURLAsync(request);
    }

    public Task DeleteAsync(string fileKey, CancellationToken ct = default)
        => s3Client.DeleteObjectAsync(_settings.BucketName, fileKey, ct);
}