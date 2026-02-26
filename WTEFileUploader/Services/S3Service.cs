using System.Diagnostics;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using WTEFileUploader.Services.Models;

namespace WTEFileUploader.Services;

public class S3Service : IS3Service, IDisposable
{
    private readonly IAmazonS3 _s3Client;
    private readonly string _bucketName;
    private readonly string _folder;
    private readonly ILogger<S3Service> _logger;

    public S3Service(IConfiguration configuration, ILogger<S3Service> logger)
    {
        _logger = logger;

        var accessKey = configuration["AWS:AccessKey"] ?? throw new InvalidOperationException("AWS AccessKey not configured");
        var secretKey = configuration["AWS:SecretKey"] ?? throw new InvalidOperationException("AWS SecretKey not configured");
        var region = configuration["AWS:Region"] ?? throw new InvalidOperationException("AWS Region not configured");
        _bucketName = configuration["AWS:S3:BucketName"] ?? throw new InvalidOperationException("AWS S3 BucketName not configured");
        _folder = configuration["AWS:S3:Folder"] ?? "assets";

        var credentials = new Amazon.Runtime.BasicAWSCredentials(accessKey, secretKey);
        var regionEndpoint = RegionEndpoint.GetBySystemName(region);
        if (regionEndpoint == null)
            throw new InvalidOperationException($"Invalid AWS Region: {region}");

        // Configure S3 client to use virtual-hosted-style URLs (required for S3)
        // Path-style URLs are deprecated and cause signature mismatches
        var config = new AmazonS3Config
        {
            RegionEndpoint = regionEndpoint,
            ForcePathStyle = false  // Use virtual-hosted-style: bucket-name.s3.amazonaws.com
        };

        _s3Client = new AmazonS3Client(credentials, config);
    }

    public async Task<PreSignedUrlResponse> GeneratePreSignedUploadUrlAsync(string originalFileName, string contentType)
    {
        var sw = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(originalFileName))
            throw new ArgumentException("File name cannot be empty", nameof(originalFileName));
        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException("Content type cannot be empty", nameof(contentType));

        // Sanitize filename to prevent path traversal
        originalFileName = Path.GetFileName(originalFileName);

        try
        {
            _logger.LogDebug("Generating pre-signed upload URL for {FileName}", originalFileName);
            // Generate GUID for unique filename
            var guid = Guid.NewGuid().ToString();
            var extension = Path.GetExtension(originalFileName);
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            var fileNameWithGuid = $"{fileNameWithoutExt}-{guid}{extension}";

            // Build S3 path with date structure: assets/YYYY/MM/DD/filename-guid.ext
            var now = DateTime.UtcNow;
            var s3Path = $"{_folder}/{now:yyyy}/{now:MM}/{now:dd}/{fileNameWithGuid}";

            // Generate pre-signed PUT URL (15-minute expiration)
            // IMPORTANT: ContentType must be included to match what the client sends
            // If the client sends a Content-Type header, it must match the pre-signed URL signature
            var request = new GetPreSignedUrlRequest
            {
                BucketName = _bucketName,
                Key = s3Path,
                Verb = HttpVerb.PUT,
                ContentType = contentType,
                Expires = DateTime.UtcNow.AddMinutes(15)
            };

            var presignedUrl = _s3Client.GetPreSignedURL(request);

            sw.Stop();
            _logger.LogInformation("Generated pre-signed upload URL for {FileName} at {S3Path} in {ElapsedMs}ms",
                originalFileName, s3Path, sw.ElapsedMilliseconds);

            if (sw.ElapsedMilliseconds > 500)
            {
                _logger.LogWarning("Slow pre-signed URL generation: {ElapsedMs}ms for {FileName} (target: <500ms)",
                    sw.ElapsedMilliseconds, originalFileName);
            }

            return await Task.FromResult(new PreSignedUrlResponse
            {
                PresignedUrl = presignedUrl,
                S3Path = s3Path,
                FileName = fileNameWithGuid
            });
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to generate pre-signed upload URL for {FileName} after {ElapsedMs}ms",
                originalFileName, sw.ElapsedMilliseconds);
            throw;
        }
    }

    public string GeneratePreSignedDownloadUrl(string s3Path, string? originalFileName = null)
    {
        var sw = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(s3Path))
            throw new ArgumentException("S3 path cannot be empty", nameof(s3Path));

        try
        {
            _logger.LogDebug("Generating pre-signed download URL for {S3Path}", s3Path);
            // Generate pre-signed GET URL (5-minute expiration)
            // Force download with Content-Disposition header instead of opening in browser
            var request = new GetPreSignedUrlRequest
            {
                BucketName = _bucketName,
                Key = s3Path,
                Verb = HttpVerb.GET,
                Expires = DateTime.UtcNow.AddMinutes(5),
                ResponseHeaderOverrides = new ResponseHeaderOverrides
                {
                    ContentDisposition = string.IsNullOrWhiteSpace(originalFileName)
                        ? "attachment"
                        : $"attachment; filename=\"{originalFileName}\""
                }
            };

            var presignedUrl = _s3Client.GetPreSignedURL(request);

            sw.Stop();
            _logger.LogInformation("Generated pre-signed download URL for {S3Path} with filename {FileName} in {ElapsedMs}ms",
                s3Path, originalFileName ?? "unknown", sw.ElapsedMilliseconds);

            if (sw.ElapsedMilliseconds > 500)
            {
                _logger.LogWarning("Slow pre-signed download URL generation: {ElapsedMs}ms for {S3Path} (target: <500ms)",
                    sw.ElapsedMilliseconds, s3Path);
            }

            return presignedUrl;
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to generate pre-signed download URL for {S3Path} after {ElapsedMs}ms",
                s3Path, sw.ElapsedMilliseconds);
            throw;
        }
    }

    public async Task<S3UploadResponse> UploadFileAsync(Stream fileStream, string originalFileName, string contentType)
    {
        var sw = Stopwatch.StartNew();

        if (fileStream == null || fileStream.Length == 0)
            throw new ArgumentException("File stream cannot be empty", nameof(fileStream));

        if (string.IsNullOrWhiteSpace(originalFileName))
            throw new ArgumentException("File name cannot be empty", nameof(originalFileName));

        // Sanitize filename to prevent path traversal
        originalFileName = Path.GetFileName(originalFileName);

        try
        {
            _logger.LogInformation("Starting S3 upload for {FileName}, size: {FileSize} bytes",
                originalFileName, fileStream.Length);
            // Generate GUID for unique filename
            var guid = Guid.NewGuid().ToString();
            var extension = Path.GetExtension(originalFileName);
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            var fileNameWithGuid = $"{fileNameWithoutExt}-{guid}{extension}";

            // Build S3 path with date structure: assets/YYYY/MM/DD/filename-guid.ext
            var now = DateTime.UtcNow;
            var s3Path = $"{_folder}/{now:yyyy}/{now:MM}/{now:dd}/{fileNameWithGuid}";

            // Upload to S3
            var putRequest = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = s3Path,
                InputStream = fileStream,
                ContentType = contentType
            };

            var response = await _s3Client.PutObjectAsync(putRequest);

            sw.Stop();
            var fileSizeMB = fileStream.Length / (1024.0 * 1024.0);
            _logger.LogInformation("Uploaded file to S3: {S3Path}, Original: {OriginalFileName}, Size: {FileSize:F2} MB in {ElapsedMs}ms ({Speed:F2} MB/s)",
                s3Path, originalFileName, fileSizeMB, sw.ElapsedMilliseconds, fileSizeMB / (sw.ElapsedMilliseconds / 1000.0));

            // Warn if upload is slower than expected (< 1 MB/s)
            var speedMBps = fileSizeMB / (sw.ElapsedMilliseconds / 1000.0);
            if (speedMBps < 1.0)
            {
                _logger.LogWarning("Slow S3 upload: {Speed:F2} MB/s for {FileName} (target: >1 MB/s)",
                    speedMBps, originalFileName);
            }

            return new S3UploadResponse
            {
                S3Path = s3Path,
                FileName = fileNameWithGuid,
                Success = true
            };
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to upload file {FileName} to S3 after {ElapsedMs}ms",
                originalFileName, sw.ElapsedMilliseconds);
            throw;
        }
    }

    public async Task DeleteObjectAsync(string s3Path)
    {
        if (string.IsNullOrWhiteSpace(s3Path))
            throw new ArgumentException("S3 path cannot be empty", nameof(s3Path));

        _logger.LogInformation("Deleting S3 object: {S3Path}", s3Path);
        await _s3Client.DeleteObjectAsync(_bucketName, s3Path);
        _logger.LogInformation("Deleted S3 object: {S3Path}", s3Path);
    }

    public void Dispose()
    {
        _s3Client?.Dispose();
    }
}
