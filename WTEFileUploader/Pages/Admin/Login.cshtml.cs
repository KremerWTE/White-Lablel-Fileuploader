using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin;

public class LoginModel : PageModel
{
    private readonly IAdminAuthService _adminAuthService;
    private readonly ILogger<LoginModel> _logger;

    [BindProperty]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string? OTPCode { get; set; }

    public bool OTPSent { get; set; }
    public string? ErrorMessage { get; set; }

    public LoginModel(IAdminAuthService adminAuthService, ILogger<LoginModel> logger)
    {
        _adminAuthService = adminAuthService;
        _logger = logger;
    }

    public void OnGet()
    {
        // Clear any existing admin session
        HttpContext.Session.Remove("AdminEmail");
    }

    public async Task<IActionResult> OnPostSendOTPAsync()
    {
        if (string.IsNullOrEmpty(Email) || !new EmailAddressAttribute().IsValid(Email))
        {
            ErrorMessage = "Please enter a valid email address";
            return Page();
        }

        var sent = await _adminAuthService.SendOTPAsync(Email);

        if (!sent)
        {
            ErrorMessage = "This email is not authorized for admin access";
            _logger.LogWarning("Unauthorized admin login attempt: {Email}", Email);
            return Page();
        }

        OTPSent = true;
        HttpContext.Session.SetString("AdminEmailPending", Email);

        _logger.LogInformation("OTP sent to admin email: {Email}", Email);

        return Page();
    }

    public async Task<IActionResult> OnPostVerifyOTPAsync()
    {
        var pendingEmail = HttpContext.Session.GetString("AdminEmailPending");

        if (string.IsNullOrEmpty(pendingEmail))
        {
            ErrorMessage = "Session expired. Please request a new code.";
            return Page();
        }

        if (string.IsNullOrEmpty(OTPCode))
        {
            ErrorMessage = "Please enter the code from your email";
            OTPSent = true;
            Email = pendingEmail;
            return Page();
        }

        var isValid = await _adminAuthService.ValidateOTPAsync(pendingEmail, OTPCode);

        if (!isValid)
        {
            ErrorMessage = "Invalid or expired code. Please try again.";
            OTPSent = true;
            Email = pendingEmail;
            _logger.LogWarning("Invalid OTP attempt for admin: {Email}", pendingEmail);
            return Page();
        }

        // Set admin session
        HttpContext.Session.SetString("AdminEmail", pendingEmail);
        HttpContext.Session.Remove("AdminEmailPending");

        _logger.LogInformation("Admin logged in successfully: {Email}", pendingEmail);

        return RedirectToPage("/Admin/Dashboard");
    }
}
