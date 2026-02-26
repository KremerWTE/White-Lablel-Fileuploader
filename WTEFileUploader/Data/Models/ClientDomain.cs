using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WTEFileUploader.Data.Models;

[Table("ClientDomains")]
public class ClientDomain
{
    [Key]
    public Guid DomainID { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string DomainName { get; set; } = string.Empty;

    public DateTime FirstSeenDate { get; set; } = DateTime.UtcNow;

    public int TotalUploads { get; set; } = 0;

    // Per-domain branding overrides (null = use global default)
    [MaxLength(255)]
    public string? BrandingCompanyName { get; set; }

    [MaxLength(1000)]
    public string? BrandingLogoUrl { get; set; }

    [MaxLength(255)]
    public string? BrandingLogoAlt { get; set; }

    [MaxLength(255)]
    public string? BrandingSupportEmail { get; set; }

    [MaxLength(255)]
    public string? BrandingPortalName { get; set; }

    // Operational settings (null = use global default)
    public bool IsActive { get; set; } = true;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [MaxLength(500)]
    public string? NotificationEmail { get; set; }

    // Comma-separated extensions e.g. ".pdf,.docx" — null = use global Upload:AllowedExtensions
    [MaxLength(2000)]
    public string? AllowedExtensions { get; set; }

    // Max upload size in MB — null = use global Upload:MaxFileSizeBytes
    public int? MaxFileSizeMb { get; set; }

    // Max uploads per hour per IP — null = use global RateLimit:MaxUploadsPerHour
    public int? MaxUploadsPerHour { get; set; }

    // Navigation property
    public virtual ICollection<Upload> Uploads { get; set; } = new List<Upload>();
}
