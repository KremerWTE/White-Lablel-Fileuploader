using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Services;

public class AdminAuthService : IAdminAuthService
{
    private const string OTP_CHARS = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<AdminAuthService> _logger;

    public AdminAuthService(
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<AdminAuthService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public string GenerateOTP()
    {
        var code = new char[12];
        for (int i = 0; i < 12; i++)
        {
            code[i] = OTP_CHARS[RandomNumberGenerator.GetInt32(OTP_CHARS.Length)];
        }
        return FormatOTP(new string(code));
    }

    private string FormatOTP(string code)
    {
        // Remove any existing hyphens
        code = code.Replace("-", "");

        // Format as XXXX-XXXX-XXXX
        if (code.Length == 12)
        {
            return $"{code.Substring(0, 4)}-{code.Substring(4, 4)}-{code.Substring(8, 4)}";
        }

        return code;
    }

    public async Task<bool> SendOTPAsync(string adminEmail)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                _logger.LogWarning("OTP requested with null or empty email");
                return false;
            }

            // Verify admin exists and is active
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == adminEmail && a.IsActive);

            if (admin == null)
            {
                _logger.LogWarning("OTP requested for non-existent or inactive admin: {Email}", adminEmail);
                return false;
            }

            // Generate OTP
            var otp = GenerateOTP();

            // Store in database
            var token = new AdminLoginToken
            {
                AdminEmail = adminEmail,
                Token = otp,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                IsUsed = false
            };

            _context.AdminLoginTokens.Add(token);
            await _context.SaveChangesAsync();

            // Send email
            await _emailService.SendAdminOTPAsync(adminEmail, otp);

            _logger.LogInformation("OTP generated and sent to {Email}", adminEmail);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP to {Email}", adminEmail);
            return false;
        }
    }

    public async Task<bool> ValidateOTPAsync(string adminEmail, string code)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(code))
            {
                _logger.LogWarning("OTP validation attempted with null or empty parameters");
                return false;
            }

            // Normalize code (remove hyphens, uppercase)
            var normalizedCode = code.Replace("-", "").ToUpperInvariant();
            normalizedCode = FormatOTP(normalizedCode);

            // Find valid token
            var token = await _context.AdminLoginTokens
                .Where(t => t.AdminEmail == adminEmail
                         && t.Token == normalizedCode
                         && !t.IsUsed
                         && t.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefaultAsync();

            if (token == null)
            {
                _logger.LogWarning("Invalid OTP attempt for {Email}", adminEmail);
                return false;
            }

            // Mark as used
            token.IsUsed = true;

            // Update last login
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == adminEmail);
            if (admin != null)
            {
                admin.LastLoginDate = DateTime.UtcNow;
            }

            // Save all changes in one call
            await _context.SaveChangesAsync();

            _logger.LogInformation("OTP validated successfully for {Email}", adminEmail);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to validate OTP for {Email}", adminEmail);
            return false;
        }
    }
}
