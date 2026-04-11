using System.ComponentModel.DataAnnotations;

namespace OtpRegistration.Web.Models.Entities;

public enum OtpPurpose
{
    Registration,
    Login
}

public class OtpRecord
{
    public int Id { get; set; }

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string OtpHash { get; set; } = string.Empty;

    public OtpPurpose Purpose { get; set; }

    public bool IsUsed { get; set; } = false;

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? UserId { get; set; }
    public User? User { get; set; }
}