using WTEFileUploader.Data;

namespace WTEFileUploader.Services;

public class TokenCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TokenCleanupService> _logger;

    public TokenCleanupService(IServiceProvider serviceProvider, ILogger<TokenCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Token Cleanup Service started");

        // Wait 30 seconds before first cleanup to allow application to fully start
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredTokensAsync();

                // Run every hour
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Token Cleanup Service");

                // Wait before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Token Cleanup Service stopped");
    }

    private async Task CleanupExpiredTokensAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Delete tokens older than 1 hour
        var cutoff = DateTime.UtcNow.AddHours(-1);
        var expiredTokens = context.AdminLoginTokens
            .Where(t => t.ExpiresAt < cutoff)
            .ToList();

        if (expiredTokens.Any())
        {
            context.AdminLoginTokens.RemoveRange(expiredTokens);
            await context.SaveChangesAsync();

            _logger.LogInformation("Cleaned up {Count} expired admin login tokens", expiredTokens.Count);
        }
    }
}
