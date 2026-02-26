using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Api;

/// <summary>
/// DEPRECATED: This endpoint is deprecated and will be removed in a future version.
/// Use the new flow instead: GetPresignedUrl -> Direct S3 Upload -> CompleteUpload
/// This endpoint uploads files through the server, which is inefficient for large files.
/// </summary>
[Obsolete("This endpoint is deprecated. Use GetPresignedUrl + direct S3 upload + CompleteUpload instead.")]
[IgnoreAntiforgeryToken]
[RequestSizeLimit(5368709120)] // 5GB
[RequestFormLimits(MultipartBodyLengthLimit = 5368709120)]
public class UploadFileModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IS3Service _s3Service;
    private readonly IEmailService _emailService;
    private readonly IRateLimitService _rateLimitService;
    private readonly ILogger<UploadFileModel> _logger;
    private readonly IConfiguration _configuration;

    public UploadFileModel(
        ApplicationDbContext context,
        IS3Service s3Service,
        IEmailService emailService,
        IRateLimitService rateLimitService,
        ILogger<UploadFileModel> logger,
        IConfiguration configuration)
    {
        _context = context;
        _s3Service = s3Service;
        _emailService = emailService;
        _rateLimitService = rateLimitService;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<IActionResult> OnPostAsync(IFormFile file, string? notes)
    {
        _logger.LogWarning("⚠️ DEPRECATED: UploadFile endpoint called for file: {FileName}. This endpoint is deprecated and should not be used. Use GetPresignedUrl + direct S3 upload + CompleteUpload instead.", file?.FileName ?? "null");

        try
        {
            // Check rate limit
            var ipAddress = HttpContext.Session.GetString("UserIP");
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            }

            _logger.LogDebug("Checking rate limit for IP: {IPAddress}", ipAddress);

            if (!_rateLimitService.IsAllowed(ipAddress))
            {
                _logger.LogWarning("Rate limit exceeded for IP: {IPAddress}", ipAddress);
                return StatusCode(429, new { error = "Rate limit exceeded. Please try again later." });
            }

            // Verify session
            var email = HttpContext.Session.GetString("UserEmail");
            _logger.LogDebug("Session email: {Email}", email ?? "null");

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(ipAddress))
            {
                _logger.LogWarning("Session expired or missing for IP: {IPAddress}", ipAddress);
                return StatusCode(401, new { error = "Session expired. Please start over." });
            }

            // Validate file
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("No file provided in request");
                return StatusCode(400, new { error = "No file provided" });
            }

            _logger.LogInformation("Processing upload for {FileName} ({FileSize} bytes) from {Email}",
                file.FileName, file.Length, email);

            // Validate file size
            var maxFileSizeBytes = _configuration.GetValue<long>("Upload:MaxFileSizeBytes", 5368709120);
            if (file.Length > maxFileSizeBytes)
            {
                _logger.LogWarning("File size {FileSize} exceeds maximum {MaxSize} for file {FileName}",
                    file.Length, maxFileSizeBytes, file.FileName);
                return StatusCode(400, new { error = $"File size exceeds maximum allowed size of {maxFileSizeBytes / (1024 * 1024 * 1024)} GB" });
            }

            // Validate file extension
            var allowedExtensions = _configuration.GetSection("Upload:AllowedExtensions").Get<string[]>()
                ?? new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png", ".zip" };

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(fileExtension) || !allowedExtensions.Contains(fileExtension))
            {
                _logger.LogWarning("Invalid file extension: {Extension} for file {FileName}", fileExtension, file.FileName);
                return StatusCode(400, new { error = $"File type not allowed. Allowed types: {string.Join(", ", allowedExtensions)}" });
            }

            // Validate email format and extract domain
            if (!email.Contains('@'))
            {
                _logger.LogError("Invalid email format: {Email}", email);
                return StatusCode(400, new { error = "Invalid email format" });
            }

            var domain = email.Split('@')[1];

            // Upload to S3
            _logger.LogInformation("Uploading {FileName} to S3...", file.FileName);

            using var stream = file.OpenReadStream();
            var s3Response = await _s3Service.UploadFileAsync(
                stream,
                file.FileName,
                file.ContentType ?? "application/octet-stream");

            if (!s3Response.Success)
            {
                _logger.LogError("S3 upload failed for {FileName}", file.FileName);
                return StatusCode(500, new { error = "Failed to upload file to storage" });
            }

            _logger.LogInformation("File uploaded to S3: {S3Path}", s3Response.S3Path);

            // Get or create client domain with race condition handling
            var clientDomain = await _context.ClientDomains
                .FirstOrDefaultAsync(d => d.DomainName == domain);

            if (clientDomain == null)
            {
                try
                {
                    clientDomain = new ClientDomain
                    {
                        DomainName = domain,
                        FirstSeenDate = DateTime.UtcNow,
                        TotalUploads = 0
                    };
                    _context.ClientDomains.Add(clientDomain);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Created new client domain: {Domain}", domain);
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("unique", StringComparison.OrdinalIgnoreCase) == true)
                {
                    // Handle race condition: another request created the domain
                    _logger.LogInformation("Domain {Domain} was created by concurrent request, retrieving existing record", domain);

                    // Clear context to avoid tracking conflicts
                    _context.ChangeTracker.Clear();

                    clientDomain = await _context.ClientDomains
                        .FirstOrDefaultAsync(d => d.DomainName == domain);

                    if (clientDomain == null)
                    {
                        _logger.LogError("Failed to retrieve domain {Domain} after concurrent creation", domain);
                        return StatusCode(500, new { error = "Failed to process upload" });
                    }
                }
            }

            // Increment upload count
            clientDomain.TotalUploads++;

            // Create upload record
            var upload = new Upload
            {
                Email = email,
                FileName = s3Response.FileName,
                OriginalFileName = file.FileName,
                FileSize = file.Length,
                Notes = notes,
                S3Path = s3Response.S3Path,
                IPAddress = ipAddress,
                DomainID = clientDomain.DomainID,
                UploadDate = DateTime.UtcNow
            };

            _context.Uploads.Add(upload);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Upload recorded: {UploadID} from {Email}", upload.UploadID, email);

            // Load ClientDomain for email
            upload.ClientDomain = clientDomain;

            // Send emails asynchronously (fire-and-forget)
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendUploadConfirmationAsync(email, file.FileName);
                    await _emailService.SendSalesNotificationAsync(upload);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send emails for upload {UploadID}", upload.UploadID);
                }
            });

            return new JsonResult(new { success = true, uploadId = upload.UploadID });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process upload for {FileName}", file?.FileName ?? "unknown");
            return StatusCode(500, new { error = "Failed to process upload" });
        }
    }
}
