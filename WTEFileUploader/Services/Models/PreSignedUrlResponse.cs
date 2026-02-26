namespace WTEFileUploader.Services.Models;

public class PreSignedUrlResponse
{
    public string PresignedUrl { get; set; } = string.Empty;
    public string S3Path { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}
