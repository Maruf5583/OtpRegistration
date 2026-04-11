using OtpRegistration.Web.Models.Entities;

namespace OtpRegistration.Services.Interfaces
{
    public interface IUserService
    {
        Task<(bool Success, string Message, int? UserId)> RegisterAsync(
            string fullName, string email, string phoneNumber, string password);

        Task<(bool Success, string Message, int? UserId)> ValidateLoginAsync(
            string phoneNumber, string password);

        Task<User?> GetByPhoneAsync(string phoneNumber);
        Task MarkVerifiedAsync(int userId);
    }
}
