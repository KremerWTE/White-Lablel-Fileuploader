using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin;

public class DownloadFileModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IS3Service _s3Service;
    private readonly ILogger<DownloadFileModel> _logger;

    public DownloadFileModel(ApplicationDbContext context, IS3Service s3Service, ILogger<DownloadFileModel> logger)
    {
        _context = context;
        _s3Service = s3Service;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(Guid uploadId)
    {
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
            return RedirectToPage("/Admin/Login");

        var upload = await _context.Uploads.FindAsync(uploadId);
        if (upload == null)
            return NotFound();

        var presignedUrl = _s3Service.GeneratePreSignedDownloadUrl(upload.S3Path, upload.OriginalFileName);

        _logger.LogInformation("Admin {Admin} downloaded file {FileName} (upload {Id})",
            adminEmail, upload.OriginalFileName, uploadId);

        return Redirect(presignedUrl);
    }
}
