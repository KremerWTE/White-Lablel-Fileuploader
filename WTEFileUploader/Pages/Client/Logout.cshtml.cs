using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WTEFileUploader.Pages.Client;

public class LogoutModel : PageModel
{
    public IActionResult OnGet()
    {
        HttpContext.Session.Remove("ClientEmail");
        HttpContext.Session.Remove("ClientEmailPending");
        return RedirectToPage("/Client/Login");
    }
}
