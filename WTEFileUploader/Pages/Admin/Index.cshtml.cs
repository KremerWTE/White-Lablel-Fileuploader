using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WTEFileUploader.Pages.Admin;

public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        // Check admin session
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
        {
            return RedirectToPage("/Admin/Login");
        }

        // Redirect /Admin to /Admin/Dashboard
        return RedirectToPage("/Admin/Dashboard");
    }
}
