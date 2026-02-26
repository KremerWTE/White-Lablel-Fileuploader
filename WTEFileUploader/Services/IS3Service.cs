using WTEFileUploader.Services.Models;

namespace WTEFileUploader.Services;

public interface IS3Service
{
    Task<PreSignedUrlResponse> GeneratePreSignedUploadUrlAsync(string originalFileName, string contentType);
    string GeneratePreSignedDownloadUrl(string s3Path, string? originalFileName = null);
    Task<S3UploadResponse> UploadFileAsync(Stream fileStream, string originalFileName, string contentType);
    Task DeleteObjectAsync(string s3Path);
}
