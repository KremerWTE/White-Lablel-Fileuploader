using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using WTEFileUploader.Config;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;
using WTEFileUploader.Utils;

namespace WTEFileUploader.Services;

public class EmailService : IEmailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUser;
    private readonly string _smtpPassword;
    private readonly string _fromAddress;
    private readonly string _salesEmail;
    private readonly ILogger<EmailService> _logger;
    private readonly BrandingSettings _globalBranding;
    private readonly ApplicationDbContext _db;

    public EmailService(IConfiguration configuration, IOptions<BrandingSettings> branding, ILogger<EmailService> logger, ApplicationDbContext db)
    {
        _logger = logger;
        _globalBranding = branding.Value;
        _db = db;
        _smtpHost = configuration["Email:SmtpHost"] ?? throw new InvalidOperationException("SMTP Host not configured");

        var smtpPortString = configuration["Email:SmtpPort"] ?? "587";
        if (!int.TryParse(smtpPortString, out _smtpPort))
        {
            throw new InvalidOperationException($"Invalid SMTP Port configuration: {smtpPortString}");
        }

        _smtpUser = configuration["Email:SmtpUser"] ?? throw new InvalidOperationException("SMTP User not configured");
        _smtpPassword = configuration["Email:SmtpPassword"] ?? throw new InvalidOperationException("SMTP Password not configured");
        _fromAddress = configuration["Email:FromAddress"] ?? throw new InvalidOperationException("From Address not configured");
        _salesEmail = configuration["Email:SalesEmail"] ?? throw new InvalidOperationException("Sales Email not configured");
    }

    public async Task SendUploadConfirmationAsync(string toEmail, string fileName)
    {
        var sw = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(toEmail))
            throw new ArgumentException("Email address is required", nameof(toEmail));
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required", nameof(fileName));

        try
        {
            _logger.LogDebug("Sending upload confirmation email to {MaskedEmail} for {FileName}",
                LoggingExtensions.MaskEmail(toEmail), fileName);

            var domain = toEmail.Contains('@') ? toEmail.Split('@')[1] : null;
            var branding = GetBrandingForDomain(domain);

            var template = await LoadTemplateAsync("upload-confirmation.html", branding);
            var body = template
                .Replace("{{fileName}}", fileName)
                .Replace("{{uploadDate}}", DateTime.UtcNow.ToString("MMMM dd, yyyy h:mm tt"));

            await SendEmailAsync(toEmail, $"File Upload Confirmation – {branding.CompanyName}", body, branding.CompanyName);

            sw.Stop();
            _logger.LogInformation("Sent upload confirmation email to {MaskedEmail} for {FileName} in {ElapsedMs}ms",
                LoggingExtensions.MaskEmail(toEmail), fileName, sw.ElapsedMilliseconds);

            if (sw.ElapsedMilliseconds > 2000)
            {
                _logger.LogWarning("Slow email delivery: {ElapsedMs}ms for upload confirmation to {MaskedEmail} (target: <2000ms)",
                    sw.ElapsedMilliseconds, LoggingExtensions.MaskEmail(toEmail));
            }
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to send upload confirmation email to {MaskedEmail} after {ElapsedMs}ms",
                LoggingExtensions.MaskEmail(toEmail), sw.ElapsedMilliseconds);
            throw;
        }
    }

    public async Task SendSalesNotificationAsync(Upload upload)
    {
        var sw = Stopwatch.StartNew();

        if (upload == null)
            throw new ArgumentNullException(nameof(upload));

        try
        {
            _logger.LogDebug("Sending sales notification email for upload {UploadID} from {MaskedEmail}",
                upload.UploadID, LoggingExtensions.MaskEmail(upload.Email));

            var branding = GetBrandingForDomain(upload.ClientDomain?.DomainName);

            var template = await LoadTemplateAsync("sales-notification.html", branding);
            var hasNotes  = !string.IsNullOrWhiteSpace(upload.Notes);
            var body = template
                .Replace("{{uploaderEmail}}", upload.Email)
                .Replace("{{fileName}}", upload.OriginalFileName)
                .Replace("{{fileSize}}", FormatFileSize(upload.FileSize))
                .Replace("{{notes}}", hasNotes ? upload.Notes! : "No notes provided")
                .Replace("{{notesClass}}", hasNotes ? "" : "no-notes")
                .Replace("{{uploadDate}}", upload.UploadDate.ToString("MMMM dd, yyyy h:mm tt"))
                .Replace("{{clientDomain}}", upload.ClientDomain?.DomainName ?? "Unknown");

            var notificationTarget = !string.IsNullOrWhiteSpace(upload.ClientDomain?.NotificationEmail)
                ? upload.ClientDomain.NotificationEmail
                : _salesEmail;
            await SendEmailAsync(notificationTarget, $"New Upload – {upload.OriginalFileName} ({branding.CompanyName})", body, branding.CompanyName);

            sw.Stop();
            _logger.LogInformation("Sent sales notification email for upload {UploadID} from {MaskedEmail} in {ElapsedMs}ms",
                upload.UploadID, LoggingExtensions.MaskEmail(upload.Email), sw.ElapsedMilliseconds);

            if (sw.ElapsedMilliseconds > 2000)
            {
                _logger.LogWarning("Slow email delivery: {ElapsedMs}ms for sales notification for upload {UploadID} (target: <2000ms)",
                    sw.ElapsedMilliseconds, upload.UploadID);
            }
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to send sales notification email for upload {UploadID} after {ElapsedMs}ms",
                upload.UploadID, sw.ElapsedMilliseconds);
            throw;
        }
    }

    public async Task SendAdminOTPAsync(string adminEmail, string otpCode)
    {
        var sw = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(adminEmail))
            throw new ArgumentException("Email address is required", nameof(adminEmail));
        if (string.IsNullOrWhiteSpace(otpCode))
            throw new ArgumentException("OTP code is required", nameof(otpCode));

        try
        {
            _logger.LogDebug("Sending admin OTP email to {MaskedEmail}", LoggingExtensions.MaskEmail(adminEmail));

            var template = await LoadTemplateAsync("admin-otp.html", _globalBranding);
            var body = template.Replace("{{otpCode}}", otpCode);

            await SendEmailAsync(adminEmail, $"{_globalBranding.PortalName} - Login Code", body);

            sw.Stop();
            _logger.LogInformation("Sent admin OTP email to {MaskedEmail} in {ElapsedMs}ms",
                LoggingExtensions.MaskEmail(adminEmail), sw.ElapsedMilliseconds);

            if (sw.ElapsedMilliseconds > 2000)
            {
                _logger.LogWarning("Slow email delivery: {ElapsedMs}ms for admin OTP to {MaskedEmail} (target: <2000ms)",
                    sw.ElapsedMilliseconds, LoggingExtensions.MaskEmail(adminEmail));
            }
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Failed to send admin OTP email to {MaskedEmail} after {ElapsedMs}ms",
                LoggingExtensions.MaskEmail(adminEmail), sw.ElapsedMilliseconds);
            throw;
        }
    }

    private async Task<string> LoadTemplateAsync(string templateName, BrandingSettings branding)
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", templateName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Email template not found: {templateName}");
        }
        var template = await File.ReadAllTextAsync(path);
        return template
            .Replace("{{companyName}}", branding.CompanyName)
            .Replace("{{logoUrl}}", branding.LogoUrl)
            .Replace("{{logoAlt}}", branding.LogoAlt)
            .Replace("{{supportEmail}}", branding.SupportEmail)
            .Replace("{{portalName}}", branding.PortalName);
    }

    private BrandingSettings GetBrandingForDomain(string? domainName)
    {
        if (string.IsNullOrWhiteSpace(domainName))
            return _globalBranding;
        try
        {
            var record = _db.ClientDomains.FirstOrDefault(d => d.DomainName == domainName);
            if (record == null)
                return _globalBranding;

            return new BrandingSettings
            {
                CompanyName           = record.BrandingCompanyName  ?? _globalBranding.CompanyName,
                LogoUrl               = record.BrandingLogoUrl       ?? _globalBranding.LogoUrl,
                LogoAlt               = record.BrandingLogoAlt       ?? _globalBranding.LogoAlt,
                SupportEmail          = record.BrandingSupportEmail  ?? _globalBranding.SupportEmail,
                PortalName            = record.BrandingPortalName    ?? _globalBranding.PortalName,
                AdminEmailPlaceholder = _globalBranding.AdminEmailPlaceholder,
            };
        }
        catch
        {
            return _globalBranding;
        }
    }

    private async Task SendEmailAsync(string to, string subject, string htmlBody, string? fromDisplayName = null)
    {
        using var smtp = new SmtpClient(_smtpHost, _smtpPort);
        smtp.Credentials = new NetworkCredential(_smtpUser, _smtpPassword);
        smtp.EnableSsl = true;

        var from = string.IsNullOrWhiteSpace(fromDisplayName)
            ? new MailAddress(_fromAddress)
            : new MailAddress(_fromAddress, fromDisplayName);

        using var message = new MailMessage
        {
            From = from,
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(to);

        await smtp.SendMailAsync(message);
    }

    private string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
