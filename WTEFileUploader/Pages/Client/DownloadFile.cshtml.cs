using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Client;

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
        var clientEmail = HttpContext.Session.GetString("ClientEmail");
        if (string.IsNullOrEmpty(clientEmail))
            return RedirectToPage("/Client/Login");

        var domainName = clientEmail.Contains('@') ? clientEmail.Split('@')[1].ToLowerInvariant() : null;
        if (domainName == null)
            return RedirectToPage("/Client/Login");

        // Verify the upload belongs to the client's domain (prevents IDOR)
        var upload = await _context.Uploads
            .Include(u => u.ClientDomain)
            .FirstOrDefaultAsync(u => u.UploadID == uploadId);

        if (upload == null)
            return NotFound();

        if (upload.ClientDomain?.DomainName != domainName)
        {
            _logger.LogWarning("Client {Email} attempted to download upload {Id} from domain {Domain} — denied",
                clientEmail, uploadId, upload.ClientDomain?.DomainName);
            return Forbid();
        }

        var presignedUrl = _s3Service.GeneratePreSignedDownloadUrl(upload.S3Path, upload.OriginalFileName);

        _logger.LogInformation("Client {Email} downloaded file {FileName} (upload {Id})",
            clientEmail, upload.OriginalFileName, uploadId);

        return Redirect(presignedUrl);
    }
}
