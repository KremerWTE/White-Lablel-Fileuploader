using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Services;

public interface IEmailService
{
    Task SendUploadConfirmationAsync(string toEmail, string fileName);
    Task SendSalesNotificationAsync(Upload upload);
    Task SendAdminOTPAsync(string adminEmail, string otpCode);
}
