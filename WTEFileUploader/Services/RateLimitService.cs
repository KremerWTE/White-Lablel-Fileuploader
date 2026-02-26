using Microsoft.Extensions.Caching.Memory;

namespace WTEFileUploader.Services;

public class RateLimitService : IRateLimitService
{
    private const string CacheKeyPrefix = "rate_limit_";
    private readonly IMemoryCache _cache;
    private readonly int _maxUploadsPerHour;
    private readonly ILogger<RateLimitService> _logger;

    public RateLimitService(
        IMemoryCache cache,
        IConfiguration configuration,
        ILogger<RateLimitService> logger)
    {
        _cache = cache;
        _logger = logger;

        var configValue = configuration["RateLimit:MaxUploadsPerHour"] ?? "10";
        if (!int.TryParse(configValue, out _maxUploadsPerHour) || _maxUploadsPerHour <= 0)
        {
            _logger.LogWarning("Invalid RateLimit:MaxUploadsPerHour value '{Value}', using default of 10", configValue);
            _maxUploadsPerHour = 10;
        }
    }

    public bool IsAllowed(string ipAddress, int? maxUploadsOverride = null)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            _logger.LogWarning("Rate limit check called with null or empty IP address");
            return false;
        }

        var limit = maxUploadsOverride > 0 ? maxUploadsOverride.Value : _maxUploadsPerHour;
        var cacheKey = $"{CacheKeyPrefix}{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime>? uploadTimes))
            uploadTimes = new List<DateTime>();

        // Remove uploads older than 1 hour (sliding window)
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        uploadTimes = uploadTimes!.Where(t => t > oneHourAgo).ToList();

        if (uploadTimes.Count >= limit)
        {
            _logger.LogWarning("Rate limit exceeded for IP {IPAddress} (limit={Limit})", ipAddress, limit);
            return false;
        }

        uploadTimes.Add(DateTime.UtcNow);
        _cache.Set(cacheKey, uploadTimes, new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromHours(1)));

        _logger.LogDebug("Rate limit check passed for IP {IPAddress} ({Count}/{Limit})", ipAddress, uploadTimes.Count, limit);
        return true;
    }

    public int GetRemainingAttempts(string ipAddress, int? maxUploadsOverride = null)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            _logger.LogWarning("GetRemainingAttempts called with null or empty IP address");
            return 0;
        }

        var limit = maxUploadsOverride > 0 ? maxUploadsOverride.Value : _maxUploadsPerHour;
        var cacheKey = $"{CacheKeyPrefix}{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime>? uploadTimes))
            return limit;

        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentUploads = uploadTimes!.Count(t => t > oneHourAgo);
        return Math.Max(0, limit - recentUploads);
    }
}
