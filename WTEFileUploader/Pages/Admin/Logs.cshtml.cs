using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin
{
    public class LogsModel : PageModel
    {
        private readonly ILogReader _logReader;
        private readonly ILogger<LogsModel> _logger;

        public LogsModel(ILogReader logReader, ILogger<LogsModel> logger)
        {
            _logReader = logReader;
            _logger = logger;
        }

        // Filter parameters
        [BindProperty(SupportsGet = true)]
        public new int Page { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 100;

        [BindProperty(SupportsGet = true)]
        public string LogLevel { get; set; } = "All";

        [BindProperty(SupportsGet = true)]
        public string Category { get; set; } = "All";

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? StartDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? EndDate { get; set; }

        // Results
        public LogReadResult? LogResult { get; set; }
        public List<string> AvailableLogFiles { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            // Verify admin session (consistent with Login and Dashboard)
            var adminEmail = HttpContext.Session.GetString("AdminEmail");
            if (string.IsNullOrEmpty(adminEmail))
            {
                return RedirectToPage("/Admin/Login");
            }

            try
            {
                // Get available log files
                AvailableLogFiles = await _logReader.GetAvailableLogFilesAsync();

                // Read logs with filters
                var options = new LogReadOptions
                {
                    Page = Page,
                    PageSize = PageSize,
                    LogLevel = LogLevel,
                    Category = Category,
                    SearchTerm = SearchTerm,
                    StartDate = StartDate,
                    EndDate = EndDate
                };

                LogResult = await _logReader.ReadLogsAsync(options);

                _logger.LogInformation("Admin {AdminEmail} viewed logs - Page: {Page}, Level: {LogLevel}, Search: {SearchTerm}",
                    adminEmail, Page, LogLevel, SearchTerm ?? "none");

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading logs for admin {AdminEmail}", adminEmail);
                TempData["ErrorMessage"] = "Failed to load logs. Please try again.";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDownloadAsync()
        {
            // Verify admin session
            var adminEmail = HttpContext.Session.GetString("AdminEmail");
            if (string.IsNullOrEmpty(adminEmail))
            {
                return RedirectToPage("/Admin/Login");
            }

            try
            {
                // Read logs with current filters (no pagination)
                var options = new LogReadOptions
                {
                    Page = 1,
                    PageSize = 10000, // Get a large number for download
                    LogLevel = LogLevel,
                    Category = Category,
                    SearchTerm = SearchTerm,
                    StartDate = StartDate,
                    EndDate = EndDate
                };

                var result = await _logReader.ReadLogsAsync(options);

                // Create text file content
                var content = string.Join("\n", result.Entries.Select(e => e.FullText));
                var bytes = System.Text.Encoding.UTF8.GetBytes(content);

                _logger.LogInformation("Admin {AdminEmail} downloaded logs - {EntryCount} entries", adminEmail, result.Entries.Count);

                // Return file
                var fileName = $"logs-{DateTime.UtcNow:yyyyMMdd-HHmmss}.txt";
                return File(bytes, "text/plain", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading logs for admin {AdminEmail}", adminEmail);
                TempData["ErrorMessage"] = "Failed to download logs. Please try again.";
                return RedirectToPage();
            }
        }
    }
}
