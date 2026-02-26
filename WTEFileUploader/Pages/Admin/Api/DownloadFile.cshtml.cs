using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin.Api;

public class DownloadFileModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IS3Service _s3Service;
    private readonly ILogger<DownloadFileModel> _logger;

    public DownloadFileModel(
        ApplicationDbContext context,
        IS3Service s3Service,
        ILogger<DownloadFileModel> logger)
    {
        _context = context;
        _s3Service = s3Service;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(Guid uploadId)
    {
        // Check admin session
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
        {
            return Unauthorized();
        }

        // Get upload record
        var upload = await _context.Uploads.FindAsync(uploadId);
        if (upload == null)
        {
            return NotFound();
        }

        // Generate pre-signed download URL with Content-Disposition header to force download
        var downloadUrl = _s3Service.GeneratePreSignedDownloadUrl(upload.S3Path, upload.OriginalFileName);

        _logger.LogInformation("Admin {AdminEmail} downloading file {UploadID} ({FileName})",
            adminEmail, uploadId, upload.OriginalFileName);

        // Redirect to S3 download URL
        return Redirect(downloadUrl);
    }
}
