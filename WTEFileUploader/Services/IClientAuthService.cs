namespace WTEFileUploader.Services;

public interface IClientAuthService
{
    /// <summary>
    /// Sends an OTP to the given email if its domain exists in ClientDomains and is active.
    /// Returns false if the domain is unknown or inactive.
    /// </summary>
    Task<bool> SendOTPAsync(string email);

    /// <summary>
    /// Validates the OTP code for the given email. Returns true and updates LastLoginDate on success.
    /// </summary>
    Task<bool> ValidateOTPAsync(string email, string code);
}
