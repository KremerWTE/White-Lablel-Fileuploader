using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin
{
    public class HealthCheckModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IS3Service _s3Service;
        private readonly ILogger<HealthCheckModel> _logger;

        public HealthCheckModel(
            ApplicationDbContext context,
            IConfiguration configuration,
            IS3Service s3Service,
            ILogger<HealthCheckModel> logger)
        {
            _context = context;
            _configuration = configuration;
            _s3Service = s3Service;
            _logger = logger;
        }

        // Health check results
        public bool HasRunCheck { get; set; }
        public DateTime? CheckTime { get; set; }
        public bool OverallHealthy { get; set; }

        // Database health
        public bool DatabaseHealthy { get; set; }
        public string DatabaseMessage { get; set; } = string.Empty;
        public string DatabaseDetails { get; set; } = string.Empty;
        public List<HealthCheckItem> DatabaseChecks { get; set; } = new();

        // S3 health
        public bool S3Healthy { get; set; }
        public string S3Message { get; set; } = string.Empty;
        public string S3Details { get; set; } = string.Empty;
        public List<HealthCheckItem> S3Checks { get; set; } = new();

        // SMTP health
        public bool SmtpHealthy { get; set; }
        public string SmtpMessage { get; set; } = string.Empty;
        public string SmtpDetails { get; set; } = string.Empty;
        public List<HealthCheckItem> SmtpChecks { get; set; } = new();

        public IActionResult OnGet()
        {
            // Verify admin session (consistent with Login and Dashboard)
            var adminEmail = HttpContext.Session.GetString("AdminEmail");
            if (string.IsNullOrEmpty(adminEmail))
            {
                return RedirectToPage("/Admin/Login");
            }

            HasRunCheck = false;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Verify admin session (consistent with Login and Dashboard)
            var adminEmail = HttpContext.Session.GetString("AdminEmail");
            if (string.IsNullOrEmpty(adminEmail))
            {
                return RedirectToPage("/Admin/Login");
            }

            HasRunCheck = true;
            CheckTime = DateTime.UtcNow;

            // Run all health checks
            await CheckDatabaseHealthAsync();
            await CheckS3HealthAsync();
            CheckSmtpHealth();

            // Determine overall health
            OverallHealthy = DatabaseHealthy && S3Healthy && SmtpHealthy;

            return Page();
        }

        private async Task CheckDatabaseHealthAsync()
        {
            try
            {
                _logger.LogInformation("Running database health check");

                // Try to connect to database with timeout
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var canConnect = await _context.Database.CanConnectAsync(cts.Token);

                if (canConnect)
                {
                    // Get database name for details
                    var connectionString = _configuration.GetConnectionString("DefaultConnection");
                    var dbName = ExtractDatabaseName(connectionString);

                    DatabaseHealthy = true;
                    DatabaseMessage = "Database connection successful";
                    DatabaseDetails = $"Connected to: {dbName}";

                    _logger.LogInformation("Database health check passed");
                }
                else
                {
                    DatabaseHealthy = false;
                    DatabaseMessage = "Database connection failed";
                    DatabaseDetails = "Unable to connect to database";

                    _logger.LogWarning("Database health check failed: Cannot connect");
                }
            }
            catch (OperationCanceledException)
            {
                DatabaseHealthy = false;
                DatabaseMessage = "Database connection timeout";
                DatabaseDetails = "Connection attempt timed out after 5 seconds";

                _logger.LogWarning("Database health check failed: Timeout");
            }
            catch (Exception ex)
            {
                DatabaseHealthy = false;
                DatabaseMessage = "Database connection error";
                DatabaseDetails = $"Error: {ex.Message}";

                _logger.LogError(ex, "Database health check failed with exception");
            }
        }

        private async Task CheckS3HealthAsync()
        {
            S3Checks.Clear();

            try
            {
                _logger.LogInformation("Running S3 health check");

                var awsAccessKey = _configuration["AWS:AccessKey"];
                var awsSecretKey = _configuration["AWS:SecretKey"];
                var bucketName = _configuration["AWS:S3:BucketName"];
                var region = _configuration["AWS:S3:Region"];

                // Check 1: Configuration present
                var configPassed = !string.IsNullOrEmpty(awsAccessKey) &&
                                   !string.IsNullOrEmpty(awsSecretKey) &&
                                   !string.IsNullOrEmpty(bucketName) &&
                                   !string.IsNullOrEmpty(region);

                S3Checks.Add(new HealthCheckItem
                {
                    Name = "Configuration Present",
                    Passed = configPassed,
                    Details = configPassed
                        ? $"Bucket: {bucketName}, Region: {region}"
                        : "Missing configuration values"
                });

                if (!configPassed)
                {
                    S3Healthy = false;
                    S3Message = "S3 configuration incomplete";
                    S3Details = "See check items below for details";
                    _logger.LogWarning("S3 health check failed: Missing configuration");
                    return;
                }

                // Check 2: S3 Connectivity
                try
                {
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

                    // Try to generate a pre-signed URL (doesn't actually upload, just verifies credentials/connectivity)
                    var testFileName = $"health-check-test-{Guid.NewGuid()}.txt";
                    await _s3Service.GeneratePreSignedUploadUrlAsync(testFileName, "text/plain");

                    S3Checks.Add(new HealthCheckItem
                    {
                        Name = "S3 Connectivity",
                        Passed = true,
                        Details = "Successfully connected to AWS S3"
                    });

                    S3Healthy = true;
                    S3Message = "All S3 checks passed";
                    S3Details = $"Connected to bucket: {bucketName} in region: {region}";

                    _logger.LogInformation("S3 health check passed - connectivity verified");
                }
                catch (Exception ex)
                {
                    S3Checks.Add(new HealthCheckItem
                    {
                        Name = "S3 Connectivity",
                        Passed = false,
                        Details = $"Cannot connect: {ex.Message}"
                    });

                    S3Healthy = false;
                    S3Message = "S3 connectivity failed";
                    S3Details = "See check items below for details";

                    _logger.LogWarning(ex, "S3 health check failed: Cannot connect to S3");
                }
            }
            catch (Exception ex)
            {
                S3Healthy = false;
                S3Message = "S3 health check error";
                S3Details = $"Error: {ex.Message}";

                _logger.LogError(ex, "S3 health check failed with exception");
            }
        }

        private void CheckSmtpHealth()
        {
            try
            {
                _logger.LogInformation("Running SMTP health check");

                var smtpHost = _configuration["Email:SmtpHost"];
                var smtpPort = _configuration["Email:SmtpPort"];
                var smtpUser = _configuration["Email:SmtpUser"];
                var smtpPassword = _configuration["Email:SmtpPassword"];
                var fromEmail = _configuration["Email:FromEmail"];

                var missingConfig = new List<string>();

                if (string.IsNullOrEmpty(smtpHost))
                    missingConfig.Add("SMTP Host");
                if (string.IsNullOrEmpty(smtpPort))
                    missingConfig.Add("SMTP Port");
                if (string.IsNullOrEmpty(smtpUser))
                    missingConfig.Add("SMTP Username");
                if (string.IsNullOrEmpty(smtpPassword))
                    missingConfig.Add("SMTP Password");
                if (string.IsNullOrEmpty(fromEmail))
                    missingConfig.Add("From Email");

                if (missingConfig.Any())
                {
                    SmtpHealthy = false;
                    SmtpMessage = "SMTP configuration incomplete";
                    SmtpDetails = $"Missing: {string.Join(", ", missingConfig)}";

                    _logger.LogWarning("SMTP health check failed: Missing configuration - {MissingConfig}",
                        string.Join(", ", missingConfig));
                }
                else
                {
                    SmtpHealthy = true;
                    SmtpMessage = "SMTP configuration complete";
                    SmtpDetails = $"Host: {smtpHost}:{smtpPort}, User: {smtpUser}";

                    _logger.LogInformation("SMTP health check passed");
                }
            }
            catch (Exception ex)
            {
                SmtpHealthy = false;
                SmtpMessage = "SMTP configuration check error";
                SmtpDetails = $"Error: {ex.Message}";

                _logger.LogError(ex, "SMTP health check failed with exception");
            }
        }

        private string ExtractDatabaseName(string? connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
                return "Unknown";

            try
            {
                // Try to extract database name from connection string
                var parts = connectionString.Split(';');
                foreach (var part in parts)
                {
                    var keyValue = part.Split('=');
                    if (keyValue.Length == 2)
                    {
                        var key = keyValue[0].Trim().ToLower();
                        if (key == "database" || key == "initial catalog")
                        {
                            return keyValue[1].Trim();
                        }
                    }
                }
            }
            catch
            {
                // Ignore parsing errors
            }

            return "Unknown";
        }
    }

    public class HealthCheckItem
    {
        public string Name { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public string? Details { get; set; }
    }
}
