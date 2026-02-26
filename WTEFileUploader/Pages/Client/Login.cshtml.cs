using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Client;

public class LoginModel : PageModel
{
    private readonly IClientAuthService _clientAuthService;
    private readonly ILogger<LoginModel> _logger;

    [BindProperty]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string? OTPCode { get; set; }

    public bool OTPSent { get; set; }
    public string? ErrorMessage { get; set; }

    public LoginModel(IClientAuthService clientAuthService, ILogger<LoginModel> logger)
    {
        _clientAuthService = clientAuthService;
        _logger = logger;
    }

    public void OnGet()
    {
        HttpContext.Session.Remove("ClientEmail");
    }

    public async Task<IActionResult> OnPostSendOTPAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || !new EmailAddressAttribute().IsValid(Email))
        {
            ErrorMessage = "Please enter a valid email address.";
            return Page();
        }

        var sent = await _clientAuthService.SendOTPAsync(Email);

        if (!sent)
        {
            // Return same message whether domain unknown or inactive — no enumeration
            ErrorMessage = "This email address is not associated with an active portal account.";
            _logger.LogWarning("Client OTP request failed for: {Email}", Email);
            return Page();
        }

        OTPSent = true;
        HttpContext.Session.SetString("ClientEmailPending", Email.ToLowerInvariant());
        return Page();
    }

    public async Task<IActionResult> OnPostVerifyOTPAsync()
    {
        var pendingEmail = HttpContext.Session.GetString("ClientEmailPending");

        if (string.IsNullOrEmpty(pendingEmail))
        {
            ErrorMessage = "Session expired. Please request a new code.";
            return Page();
        }

        if (string.IsNullOrEmpty(OTPCode))
        {
            ErrorMessage = "Please enter the code from your email.";
            OTPSent = true;
            Email = pendingEmail;
            return Page();
        }

        var isValid = await _clientAuthService.ValidateOTPAsync(pendingEmail, OTPCode);

        if (!isValid)
        {
            ErrorMessage = "Invalid or expired code. Please try again.";
            OTPSent = true;
            Email = pendingEmail;
            return Page();
        }

        HttpContext.Session.SetString("ClientEmail", pendingEmail);
        HttpContext.Session.Remove("ClientEmailPending");

        _logger.LogInformation("Client logged in: {Email}", pendingEmail);
        return RedirectToPage("/Client/Dashboard");
    }
}
