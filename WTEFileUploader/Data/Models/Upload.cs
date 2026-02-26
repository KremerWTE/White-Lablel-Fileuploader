using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WTEFileUploader.Data.Models;

[Table("Uploads")]
public class Upload
{
    [Key]
    public Guid UploadID { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    public long FileSize { get; set; }

    public string? Notes { get; set; }

    public DateTime UploadDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(1000)]
    public string S3Path { get; set; } = string.Empty;

    [Required]
    [MaxLength(45)]
    public string IPAddress { get; set; } = string.Empty;

    [Required]
    public Guid DomainID { get; set; }

    // Navigation property
    [ForeignKey("DomainID")]
    public virtual ClientDomain? ClientDomain { get; set; }
}
