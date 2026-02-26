using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WTEFileUploader.Data.Models;

[Table("AdminLoginTokens")]
public class AdminLoginToken
{
    [Key]
    public Guid TokenID { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string AdminEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(14)]
    public string Token { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
