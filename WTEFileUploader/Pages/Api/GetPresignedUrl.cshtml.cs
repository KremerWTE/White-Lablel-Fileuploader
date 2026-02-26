using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WTEFileUploader.Data;
using WTEFileUploader.Services;
using WTEFileUploader.Utils;

namespace WTEFileUploader.Pages.Api;

[IgnoreAntiforgeryToken]
public class GetPresignedUrlModel : PageModel
{
    private readonly IS3Service _s3Service;
    private readonly ILogger<GetPresignedUrlModel> _logger;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;

    public GetPresignedUrlModel(
        IS3Service s3Service,
        ILogger<GetPresignedUrlModel> logger,
        IConfiguration configuration,
        ApplicationDbContext context)
    {
        _s3Service = s3Service;
        _logger = logger;
        _configuration = configuration;
        _context = context;
    }

    public async Task<IActionResult> OnPostAsync([FromBody] PresignedUrlRequest request)
    {
        var sw = Stopwatch.StartNew();

        _logger.LogInformation("GetPresignedUrl API called for file: {FileName}", request?.FileName ?? "null");

        try
        {
            // Verify session (rate limiting already checked at email submission)
            var email = HttpContext.Session.GetString("UserEmail");
            _logger.LogDebug("Session email: {Email}", email ?? "null");

            if (string.IsNullOrEmpty(email))
            {
                sw.Stop();
                _logger.LogWarning("Session expired or missing, request completed in {ElapsedMs}ms", sw.ElapsedMilliseconds);
                return StatusCode(401, new { error = "Session expired. Please start over." });
            }

            // Get IP address for logging context
            var ipAddress = HttpContext.Session.GetString("UserIP")
                ?? HttpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown";

            // Create logging scope with context
            using (_logger.BeginScope(LoggingExtensions.CreateUploadScope(
                uploadId: null,
                email: email,
                ipAddress: ipAddress,
                fileName: request.FileName)))
            {
                // Validate request
                if (string.IsNullOrEmpty(request.FileName) || string.IsNullOrEmpty(request.ContentType))
                {
                    sw.Stop();
                    _logger.LogWarning("Invalid request - FileName: {FileName}, ContentType: {ContentType}, request completed in {ElapsedMs}ms",
                        request.FileName ?? "null", request.ContentType ?? "null", sw.ElapsedMilliseconds);
                    return StatusCode(400, new { error = "Invalid request" });
                }

                // Resolve client domain for per-domain checks
                var domainName = email.Contains('@') ? email.Split('@')[1] : null;
                var clientDomain = domainName != null
                    ? _context.ClientDomains.FirstOrDefault(d => d.DomainName == domainName)
                    : null;

                // IsActive check
                if (clientDomain != null && !clientDomain.IsActive)
                {
                    sw.Stop();
                    _logger.LogWarning("Upload rejected — domain {Domain} is inactive, request completed in {ElapsedMs}ms",
                        domainName, sw.ElapsedMilliseconds);
                    return StatusCode(403, new { error = "Uploads are not accepted from this domain." });
                }

                // Resolve allowed extensions (per-domain or global)
                string[] allowedExtensions;
                if (clientDomain?.AllowedExtensions != null)
                {
                    allowedExtensions = clientDomain.AllowedExtensions
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                }
                else
                {
                    allowedExtensions = _configuration.GetSection("Upload:AllowedExtensions").Get<string[]>()
                        ?? new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png", ".zip" };
                }

                var fileExtension = Path.GetExtension(request.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(fileExtension) || !allowedExtensions.Contains(fileExtension))
                {
                    sw.Stop();
                    _logger.LogWarning("Invalid file extension: {Extension}, request completed in {ElapsedMs}ms",
                        fileExtension, sw.ElapsedMilliseconds);
                    return StatusCode(400, new { error = $"File type not allowed. Allowed types: {string.Join(", ", allowedExtensions)}" });
                }

                _logger.LogInformation("Generating pre-signed URL for {FileName}", request.FileName);

                // Generate pre-signed URL
                var response = await _s3Service.GeneratePreSignedUploadUrlAsync(request.FileName, request.ContentType);

                sw.Stop();
                _logger.LogInformation("Pre-signed URL generated successfully for {FileName}, S3 path: {S3Path} in {ElapsedMs}ms",
                    request.FileName, response.S3Path, sw.ElapsedMilliseconds);

                if (sw.ElapsedMilliseconds > 1000)
                {
                    _logger.LogWarning("Slow pre-signed URL request: {ElapsedMs}ms for {FileName} (target: <1000ms)",
                        sw.ElapsedMilliseconds, request.FileName);
                }

                return new JsonResult(new
                {
                    presignedUrl = response.PresignedUrl,
                    s3Path = response.S3Path,
                    fileName = response.FileName
                });
            } // End of logging scope
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to generate pre-signed URL after {ElapsedMs}ms", sw.ElapsedMilliseconds);
            return StatusCode(500, new { error = "Failed to generate upload URL" });
        }
    }
}

public class PresignedUrlRequest
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}
