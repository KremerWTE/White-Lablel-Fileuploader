namespace WTEFileUploader.Utils;

/// <summary>
/// Utility methods for logging with PII protection and context management
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Masks an email address to protect PII while maintaining readability
    /// Example: john.doe@company.com -> jo***e@company.com
    /// </summary>
    /// <param name="email">The email address to mask</param>
    /// <returns>Masked email address</returns>
    public static string MaskEmail(string? email)
    {
        if (string.IsNullOrEmpty(email) || !email.Contains('@'))
            return email ?? string.Empty;

        var parts = email.Split('@');
        var localPart = parts[0];
        var domain = parts[1];

        // Show first 2 chars + last char of local part
        if (localPart.Length <= 3)
            return $"{localPart[0]}***@{domain}";

        var masked = $"{localPart.Substring(0, 2)}***{localPart[localPart.Length - 1]}@{domain}";
        return masked;
    }

    /// <summary>
    /// Extracts the domain from an email address
    /// Example: john.doe@company.com -> company.com
    /// </summary>
    /// <param name="email">The email address</param>
    /// <returns>Domain portion of email, or empty string if invalid</returns>
    public static string ExtractDomain(string? email)
    {
        if (string.IsNullOrEmpty(email) || !email.Contains('@'))
            return string.Empty;

        return email.Split('@')[1];
    }

    /// <summary>
    /// Creates a logging scope dictionary with upload context information
    /// </summary>
    /// <param name="uploadId">Upload ID (can be null for pre-upload operations)</param>
    /// <param name="email">User email</param>
    /// <param name="ipAddress">Client IP address</param>
    /// <param name="fileName">File name (optional)</param>
    /// <returns>Dictionary for use with logger.BeginScope()</returns>
    public static Dictionary<string, object> CreateUploadScope(
        Guid? uploadId,
        string email,
        string ipAddress,
        string? fileName = null)
    {
        var scope = new Dictionary<string, object>
        {
            ["UserEmail"] = MaskEmail(email),
            ["UserDomain"] = ExtractDomain(email),
            ["IPAddress"] = ipAddress
        };

        if (uploadId.HasValue)
        {
            scope["UploadId"] = uploadId.Value.ToString();
        }

        if (!string.IsNullOrEmpty(fileName))
        {
            scope["FileName"] = fileName;
        }

        return scope;
    }
}
