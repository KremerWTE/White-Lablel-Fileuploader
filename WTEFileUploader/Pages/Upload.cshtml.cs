using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WTEFileUploader.Pages;

public class UploadModel : PageModel
{
    public string UserEmail { get; set; } = string.Empty;
    public string MaskedEmail { get; set; } = string.Empty;
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
    public long MaxFileSizeBytes { get; set; }

    private readonly IConfiguration _configuration;

    public UploadModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IActionResult OnGet()
    {
        // Check if email exists in session
        var email = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(email))
        {
            return RedirectToPage("/Index");
        }

        UserEmail = email;
        MaskedEmail = MaskEmail(email);
        AllowedExtensions = _configuration.GetSection("Upload:AllowedExtensions").Get<string[]>()
            ?? new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png", ".zip" };
        MaxFileSizeBytes = long.Parse(_configuration["Upload:MaxFileSizeBytes"] ?? "5368709120");

        return Page();
    }

    private string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2) return email;

        var username = parts[0];
        var domain = parts[1];

        if (username.Length <= 2)
        {
            return $"{username[0]}***@{domain}";
        }

        return $"{username.Substring(0, 3)}***@{domain}";
    }
}
