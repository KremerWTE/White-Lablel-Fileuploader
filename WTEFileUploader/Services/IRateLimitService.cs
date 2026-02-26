namespace WTEFileUploader.Services;

public interface IRateLimitService
{
    bool IsAllowed(string ipAddress, int? maxUploadsOverride = null);
    int GetRemainingAttempts(string ipAddress, int? maxUploadsOverride = null);
}
