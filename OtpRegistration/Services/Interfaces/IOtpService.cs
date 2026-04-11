using OtpRegistration.Web.Models.Entities;

namespace OtpRegistration.Web.Services.Interfaces;

public interface IOtpService
{
    Task<string> GenerateAndSaveOtpAsync(string phoneNumber, OtpPurpose purpose, int? userId = null);
    Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode, OtpPurpose purpose);
}



