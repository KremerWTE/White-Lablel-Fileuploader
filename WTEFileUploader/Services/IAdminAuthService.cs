namespace WTEFileUploader.Services;

public interface IAdminAuthService
{
    string GenerateOTP();
    Task<bool> SendOTPAsync(string adminEmail);
    Task<bool> ValidateOTPAsync(string adminEmail, string code);
}
