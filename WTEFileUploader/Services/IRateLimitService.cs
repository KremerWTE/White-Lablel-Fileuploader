namespace WTEFileUploader.Services;

public interface IRateLimitService
{
    bool IsAllowed(string ipAddress);
    int GetRemainingAttempts(string ipAddress);
}
