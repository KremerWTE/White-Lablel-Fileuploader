using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WTEFileUploader.Data;
using AdminUser = WTEFileUploader.Data.Models.Admin;

namespace WTEFileUploader.Pages.Admin;

public class AdminsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminsModel> _logger;

    public List<AdminUser> AdminUsers { get; set; } = new();
    public string? CurrentAdminEmail { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [MaxLength(255)]
    public string? NewEmail { get; set; }

    [BindProperty]
    public Guid TargetAdminId { get; set; }

    public string? SuccessMessage { get; set; }
    public string? ErrorMessage  { get; set; }

    public AdminsModel(ApplicationDbContext context, ILogger<AdminsModel> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(string? success, string? error)
    {
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
            return RedirectToPage("/Admin/Login");

        CurrentAdminEmail = adminEmail;
        SuccessMessage = success;
        ErrorMessage   = error;

        AdminUsers = await _context.Admins
            .OrderBy(a => a.Email)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
            return RedirectToPage("/Admin/Login");

        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(NewEmail))
            return await ReloadWithError("A valid email address is required.");

        var normalized = NewEmail.Trim().ToLowerInvariant();

        var exists = await _context.Admins.AnyAsync(a => a.Email == normalized);
        if (exists)
            return await ReloadWithError($"{normalized} is already in the admin list.");

        _context.Admins.Add(new AdminUser
        {
            Email    = normalized,
            IsActive = true
        });
        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin {By} added new admin: {New}", adminEmail, normalized);
        return RedirectToPage(new { success = $"{normalized} added." });
    }

    public async Task<IActionResult> OnPostToggleAsync()
    {
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
            return RedirectToPage("/Admin/Login");

        var target = await _context.Admins.FindAsync(TargetAdminId);
        if (target == null)
            return await ReloadWithError("Admin not found.");

        // Prevent self-deactivation
        if (target.Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase) && target.IsActive)
            return await ReloadWithError("You cannot deactivate your own account.");

        target.IsActive = !target.IsActive;
        await _context.SaveChangesAsync();

        var action = target.IsActive ? "activated" : "deactivated";
        _logger.LogInformation("Admin {By} {Action} admin: {Target}", adminEmail, action, target.Email);
        return RedirectToPage(new { success = $"{target.Email} {action}." });
    }

    public async Task<IActionResult> OnPostRemoveAsync()
    {
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
            return RedirectToPage("/Admin/Login");

        var target = await _context.Admins.FindAsync(TargetAdminId);
        if (target == null)
            return await ReloadWithError("Admin not found.");

        // Prevent self-removal
        if (target.Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase))
            return await ReloadWithError("You cannot remove your own account.");

        var removedEmail = target.Email;
        _context.Admins.Remove(target);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin {By} removed admin: {Target}", adminEmail, removedEmail);
        return RedirectToPage(new { success = $"{removedEmail} removed." });
    }

    private async Task<IActionResult> ReloadWithError(string message)
    {
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        CurrentAdminEmail = adminEmail;
        ErrorMessage = message;

        AdminUsers = await _context.Admins
            .OrderBy(a => a.Email)
            .ToListAsync();

        return Page();
    }
}
