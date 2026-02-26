using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Services;

public class ClientAuthService : IClientAuthService
{
    private const string OTP_CHARS = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<ClientAuthService> _logger;

    public ClientAuthService(
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<ClientAuthService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<bool> SendOTPAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return false;

        var domain = email.Split('@')[1].ToLowerInvariant();

        var clientDomain = await _context.ClientDomains
            .FirstOrDefaultAsync(d => d.DomainName == domain && d.IsActive);

        if (clientDomain == null)
        {
            _logger.LogWarning("Client OTP requested for unknown or inactive domain: {Domain}", domain);
            return false;
        }

        var otp = GenerateOTP();

        _context.AdminLoginTokens.Add(new AdminLoginToken
        {
            AdminEmail = email.ToLowerInvariant(),
            Token      = otp,
            ExpiresAt  = DateTime.UtcNow.AddMinutes(15),
            IsUsed     = false
        });
        await _context.SaveChangesAsync();

        await _emailService.SendAdminOTPAsync(email, otp);

        _logger.LogInformation("Client OTP sent to {Email} (domain: {Domain})", email, domain);
        return true;
    }

    public async Task<bool> ValidateOTPAsync(string email, string code)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(code))
            return false;

        var normalizedEmail = email.ToLowerInvariant();
        var normalizedCode  = FormatOTP(code.Replace("-", "").ToUpperInvariant());

        var token = await _context.AdminLoginTokens
            .Where(t => t.AdminEmail == normalizedEmail
                     && t.Token == normalizedCode
                     && !t.IsUsed
                     && t.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();

        if (token == null)
        {
            _logger.LogWarning("Invalid client OTP attempt for {Email}", email);
            return false;
        }

        token.IsUsed = true;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Client OTP validated for {Email}", email);
        return true;
    }

    private string GenerateOTP()
    {
        var code = new char[12];
        for (int i = 0; i < 12; i++)
            code[i] = OTP_CHARS[RandomNumberGenerator.GetInt32(OTP_CHARS.Length)];
        return FormatOTP(new string(code));
    }

    private static string FormatOTP(string code)
    {
        code = code.Replace("-", "");
        return code.Length == 12
            ? $"{code[..4]}-{code[4..8]}-{code[8..12]}"
            : code;
    }
}
