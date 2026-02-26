namespace WTEFileUploader.Services.Models;

public class S3UploadResponse
{
    public string S3Path { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public bool Success { get; set; }
}
