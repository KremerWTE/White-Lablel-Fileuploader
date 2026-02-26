using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Pages.Client;

public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DashboardModel> _logger;

    public string ClientEmail    { get; set; } = string.Empty;
    public string DomainName     { get; set; } = string.Empty;
    public ClientDomain? Domain  { get; set; }

    public List<Upload> Uploads  { get; set; } = new();
    public int PageSize          { get; set; } = 50;
    public int TotalPages        { get; set; }

    // Summary stats
    public int    TotalFiles     { get; set; }
    public long   TotalBytes     { get; set; }
    public DateTime? FirstUpload { get; set; }
    public DateTime? LastUpload  { get; set; }

    [BindProperty(SupportsGet = true)] public string? SearchQuery  { get; set; }
    [BindProperty(SupportsGet = true)] public int     PageNumber   { get; set; } = 1;

    public DashboardModel(ApplicationDbContext context, ILogger<DashboardModel> logger)
    {
        _context = context;
        _logger  = logger;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var clientEmail = HttpContext.Session.GetString("ClientEmail");
        if (string.IsNullOrEmpty(clientEmail))
            return RedirectToPage("/Client/Login");

        ClientEmail = clientEmail;
        DomainName  = clientEmail.Contains('@') ? clientEmail.Split('@')[1] : string.Empty;

        Domain = await _context.ClientDomains
            .FirstOrDefaultAsync(d => d.DomainName == DomainName);

        if (Domain == null || !Domain.IsActive)
        {
            HttpContext.Session.Remove("ClientEmail");
            return RedirectToPage("/Client/Login");
        }

        // Base query — scoped to this domain only
        var query = _context.Uploads
            .Where(u => u.DomainID == Domain.DomainID)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            query = query.Where(u =>
                u.Email.Contains(SearchQuery) ||
                u.OriginalFileName.Contains(SearchQuery) ||
                (u.Notes != null && u.Notes.Contains(SearchQuery)));
        }

        // Summary stats (always across all uploads, ignoring search/pagination)
        var allUploads = _context.Uploads.Where(u => u.DomainID == Domain.DomainID);
        TotalFiles  = await allUploads.CountAsync();
        TotalBytes  = await allUploads.SumAsync(u => (long?)u.FileSize) ?? 0;
        FirstUpload = await allUploads.OrderBy(u => u.UploadDate).Select(u => (DateTime?)u.UploadDate).FirstOrDefaultAsync();
        LastUpload  = await allUploads.OrderByDescending(u => u.UploadDate).Select(u => (DateTime?)u.UploadDate).FirstOrDefaultAsync();

        var totalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

        Uploads = await query
            .OrderByDescending(u => u.UploadDate)
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        _logger.LogInformation("Client {Email} viewed dashboard (domain: {Domain}, page: {Page})",
            clientEmail, DomainName, PageNumber);

        return Page();
    }

    public string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1) { order++; len /= 1024; }
        return $"{len:0.##} {sizes[order]}";
    }
}
