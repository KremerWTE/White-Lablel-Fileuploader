using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin;

public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IS3Service _s3Service;
    private readonly ILogger<DashboardModel> _logger;

    public string AdminEmail { get; set; } = string.Empty;
    public List<Upload> Uploads { get; set; } = new();
    public List<string> Domains { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchQuery { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterDomain { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public int TotalPages { get; set; }
    public int PageSize { get; set; } = 50;

    [BindProperty]
    public Guid DeleteUploadId { get; set; }

    public DashboardModel(ApplicationDbContext context, IS3Service s3Service, ILogger<DashboardModel> logger)
    {
        _context = context;
        _s3Service = s3Service;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        // Check admin session
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
        {
            return RedirectToPage("/Admin/Login");
        }

        AdminEmail = adminEmail;

        // Get all domains for filter dropdown
        Domains = await _context.ClientDomains
            .OrderBy(d => d.DomainName)
            .Select(d => d.DomainName)
            .ToListAsync();

        // Build query
        var query = _context.Uploads
            .Include(u => u.ClientDomain)
            .AsQueryable();

        // Apply search filter
        if (!string.IsNullOrEmpty(SearchQuery))
        {
            query = query.Where(u =>
                u.Email.Contains(SearchQuery) ||
                u.OriginalFileName.Contains(SearchQuery) ||
                u.FileName.Contains(SearchQuery));
        }

        // Apply domain filter
        if (!string.IsNullOrEmpty(FilterDomain))
        {
            query = query.Where(u => u.ClientDomain != null && u.ClientDomain.DomainName == FilterDomain);
        }

        // Get total count for pagination
        var totalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

        // Get paginated results
        Uploads = await query
            .OrderByDescending(u => u.UploadDate)
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        _logger.LogInformation("Admin {Email} viewing dashboard page {Page}", adminEmail, PageNumber);

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync()
    {
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
            return RedirectToPage("/Admin/Login");

        var upload = await _context.Uploads
            .Include(u => u.ClientDomain)
            .FirstOrDefaultAsync(u => u.UploadID == DeleteUploadId);

        if (upload == null)
            return RedirectToPage(new { SearchQuery, FilterDomain, PageNumber });

        // Delete S3 object (log warning if it fails — don't block the DB delete)
        try
        {
            await _s3Service.DeleteObjectAsync(upload.S3Path);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete S3 object {S3Path} for upload {Id} — continuing with DB delete",
                upload.S3Path, upload.UploadID);
        }

        // Decrement domain upload count
        if (upload.ClientDomain != null && upload.ClientDomain.TotalUploads > 0)
        {
            upload.ClientDomain.TotalUploads--;
        }

        _context.Uploads.Remove(upload);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin {Admin} deleted upload {Id} ({FileName})",
            adminEmail, upload.UploadID, upload.OriginalFileName);

        return RedirectToPage(new { SearchQuery, FilterDomain, PageNumber });
    }

    public string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }

    public string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2) return email;

        var username = parts[0];
        var domain = parts[1];

        if (username.Length <= 2)
        {
            return $"{username[0]}***@{domain}";
        }

        return $"{username[0]}***@{domain}";
    }
}
