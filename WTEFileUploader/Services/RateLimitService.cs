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

    public bool IsAllowed(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            _logger.LogWarning("Rate limit check called with null or empty IP address");
            return false;
        }

        var cacheKey = $"{CacheKeyPrefix}{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime>? uploadTimes))
        {
            uploadTimes = new List<DateTime>();
        }

        // Remove uploads older than 1 hour (sliding window)
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        uploadTimes = uploadTimes!.Where(t => t > oneHourAgo).ToList();

        // Check if limit exceeded
        if (uploadTimes.Count >= _maxUploadsPerHour)
        {
            _logger.LogWarning("Rate limit exceeded for IP {IPAddress}", ipAddress);
            return false;
        }

        // Record this attempt
        uploadTimes.Add(DateTime.UtcNow);

        // Update cache
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(1));
        _cache.Set(cacheKey, uploadTimes, cacheOptions);

        _logger.LogDebug("Rate limit check passed for IP {IPAddress} ({Count}/{Max})",
            ipAddress, uploadTimes.Count, _maxUploadsPerHour);

        return true;
    }

    public int GetRemainingAttempts(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            _logger.LogWarning("GetRemainingAttempts called with null or empty IP address");
            return 0;
        }

        var cacheKey = $"{CacheKeyPrefix}{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime>? uploadTimes))
        {
            return _maxUploadsPerHour;
        }

        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentUploads = uploadTimes!.Count(t => t > oneHourAgo);

        return Math.Max(0, _maxUploadsPerHour - recentUploads);
    }
}
