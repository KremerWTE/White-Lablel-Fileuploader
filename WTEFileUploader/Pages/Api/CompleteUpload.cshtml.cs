using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;
using WTEFileUploader.Services;
using WTEFileUploader.Utils;

namespace WTEFileUploader.Pages.Api;

[IgnoreAntiforgeryToken]
public class CompleteUploadModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<CompleteUploadModel> _logger;
    private readonly IConfiguration _configuration;

    public CompleteUploadModel(
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<CompleteUploadModel> logger,
        IConfiguration configuration)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<IActionResult> OnPostAsync([FromBody] CompleteUploadRequest request)
    {
        var sw = Stopwatch.StartNew();

        _logger.LogInformation("CompleteUpload API called for file: {FileName}, size: {FileSize}",
            request?.FileName ?? "null", request?.FileSize ?? 0);

        try
        {
            // Get IP address from session (rate limiting already checked at email submission)
            var ipAddress = HttpContext.Session.GetString("UserIP");
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            }

            // Verify session
            var email = HttpContext.Session.GetString("UserEmail");
            _logger.LogDebug("Session email: {Email}", email ?? "null");

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(ipAddress))
            {
                sw.Stop();
                _logger.LogWarning("Session expired or missing, request completed in {ElapsedMs}ms", sw.ElapsedMilliseconds);
                return StatusCode(401, new { error = "Session expired. Please start over." });
            }

            // Create logging scope with context for all operations
            using (_logger.BeginScope(LoggingExtensions.CreateUploadScope(
                uploadId: null, // Will be set after upload is created
                email: email,
                ipAddress: ipAddress,
                fileName: request.FileName)))
            {
                _logger.LogInformation("Completing upload for {FileName}", request.FileName);

                // Validate email format and extract domain
                if (!email.Contains('@'))
                {
                    sw.Stop();
                    _logger.LogError("Invalid email format, request completed in {ElapsedMs}ms", sw.ElapsedMilliseconds);
                    return StatusCode(400, new { error = "Invalid email format" });
                }

                var domain = email.Split('@')[1];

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
                        _logger.LogInformation("Domain was created by concurrent request, retrieving existing record");

                        // Clear context to avoid tracking conflicts
                        _context.ChangeTracker.Clear();

                        clientDomain = await _context.ClientDomains
                            .FirstOrDefaultAsync(d => d.DomainName == domain);

                        if (clientDomain == null)
                        {
                            sw.Stop();
                            _logger.LogError("Failed to retrieve domain after concurrent creation, request completed in {ElapsedMs}ms",
                                sw.ElapsedMilliseconds);
                            return StatusCode(500, new { error = "Failed to process upload" });
                        }
                    }
                }

                // IsActive check (belt-and-suspenders — GetPresignedUrl also checks)
                if (clientDomain != null && !clientDomain.IsActive)
                {
                    sw.Stop();
                    _logger.LogWarning("Upload rejected — domain {Domain} is inactive, request completed in {ElapsedMs}ms",
                        domain, sw.ElapsedMilliseconds);
                    return StatusCode(403, new { error = "Uploads are not accepted from this domain." });
                }

                // Validate file size (per-domain limit if set, otherwise global)
                long maxFileSizeBytes = clientDomain?.MaxFileSizeMb.HasValue == true
                    ? (long)clientDomain.MaxFileSizeMb.Value * 1024 * 1024
                    : _configuration.GetValue<long>("Upload:MaxFileSizeBytes", 5368709120);

                if (request.FileSize > maxFileSizeBytes)
                {
                    sw.Stop();
                    _logger.LogWarning("File size {FileSize} exceeds maximum {MaxSize}, request completed in {ElapsedMs}ms",
                        request.FileSize, maxFileSizeBytes, sw.ElapsedMilliseconds);
                    var limitDisplay = clientDomain?.MaxFileSizeMb.HasValue == true
                        ? $"{clientDomain.MaxFileSizeMb.Value} MB"
                        : $"{maxFileSizeBytes / (1024 * 1024 * 1024)} GB";
                    return StatusCode(400, new { error = $"File size exceeds maximum allowed size of {limitDisplay}" });
                }

                // Increment upload count
                clientDomain.TotalUploads++;

                // Create upload record
                var upload = new Upload
                {
                    Email = email,
                    FileName = request.FileName,
                    OriginalFileName = request.OriginalFileName,
                    FileSize = request.FileSize,
                    Notes = request.Notes,
                    S3Path = request.S3Path,
                    IPAddress = ipAddress,
                    DomainID = clientDomain.DomainID,
                    UploadDate = DateTime.UtcNow
                };

                _context.Uploads.Add(upload);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Upload recorded with ID: {UploadID}", upload.UploadID);

                // Load ClientDomain for email
                upload.ClientDomain = clientDomain;

                // Log client-side upload performance metrics
                if (request.UploadDurationMs.HasValue && request.UploadSpeedMBps.HasValue)
                {
                    var fileSizeMB = request.FileSize / (1024.0 * 1024.0);
                    _logger.LogInformation(
                        "Client Upload Performance: {FileName} - Size: {FileSize:F2} MB, Duration: {Duration}ms, Speed: {Speed:F2} MB/s, Start: {StartTime}, End: {EndTime}",
                        request.OriginalFileName,
                        fileSizeMB,
                        request.UploadDurationMs.Value,
                        request.UploadSpeedMBps.Value,
                        request.UploadStartTime ?? "N/A",
                        request.UploadEndTime ?? "N/A"
                    );

                    // Warn if upload speed is slow
                    if (request.UploadSpeedMBps.Value < 0.5)
                    {
                        _logger.LogWarning(
                            "Slow client upload speed: {Speed:F2} MB/s for {FileName} (target: >0.5 MB/s)",
                            request.UploadSpeedMBps.Value,
                            request.OriginalFileName
                        );
                    }
                }

                // Send emails asynchronously (fire-and-forget)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendUploadConfirmationAsync(email, request.OriginalFileName);
                        await _emailService.SendSalesNotificationAsync(upload);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to send emails for upload {UploadID}", upload.UploadID);
                    }
                });

                sw.Stop();
                _logger.LogInformation("CompleteUpload completed successfully for {FileName} in {ElapsedMs}ms",
                    request.FileName, sw.ElapsedMilliseconds);

                if (sw.ElapsedMilliseconds > 1000)
                {
                    _logger.LogWarning("Slow upload completion: {ElapsedMs}ms for {FileName} (target: <1000ms)",
                        sw.ElapsedMilliseconds, request.FileName);
                }

                return new JsonResult(new { success = true, uploadId = upload.UploadID });
            } // End of logging scope
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to complete upload after {ElapsedMs}ms", sw.ElapsedMilliseconds);
            return StatusCode(500, new { error = "Failed to complete upload" });
        }
    }
}

public class CompleteUploadRequest
{
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? Notes { get; set; }
    public string S3Path { get; set; } = string.Empty;
    public string? UploadStartTime { get; set; }
    public string? UploadEndTime { get; set; }
    public long? UploadDurationMs { get; set; }
    public double? UploadSpeedMBps { get; set; }
}
