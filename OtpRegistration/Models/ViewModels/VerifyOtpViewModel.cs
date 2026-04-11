using System.ComponentModel.DataAnnotations;

namespace OtpRegistration.Models.ViewModels
{
    public class VerifyOtpViewModel
    {
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "OTP code is required")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits")]
        [Display(Name = "OTP Code")]
        public string OtpCode { get; set; } = string.Empty;

        public string Purpose { get; set; } = string.Empty;
    }
}
