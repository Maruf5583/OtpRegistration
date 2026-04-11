using Microsoft.EntityFrameworkCore;
using OtpRegistration.Services.Interfaces;
using OtpRegistration.Web.Data;
using OtpRegistration.Web.Models.Entities;
using OtpRegistration.Web.Services.Interfaces;

namespace OtpRegistration.Web.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db) => _db = db;

    public async Task<(bool Success, string Message, int? UserId)> RegisterAsync(
        string fullName, string email, string phoneNumber, string password)
    {
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return (false, "This email is already registered.", null);

        if (await _db.Users.AnyAsync(u => u.PhoneNumber == phoneNumber))
            return (false, "This phone number is already registered.", null);

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PhoneNumber = phoneNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            IsVerified = false
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return (true, "OTP sent. Please verify your phone.", user.Id);
    }

    public async Task<(bool Success, string Message, int? UserId)> ValidateLoginAsync(
        string phoneNumber, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);

        if (user == null)
            return (false, "Phone number not found.", null);

        if (!user.IsVerified)
            return (false, "Account not verified. Please complete registration first.", null);

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return (false, "Incorrect password.", null);

        return (true, "Credentials valid.", user.Id);
    }

    public async Task<User?> GetByPhoneAsync(string phoneNumber)
        => await _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);

    public async Task MarkVerifiedAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is not null)
        {
            user.IsVerified = true;
            await _db.SaveChangesAsync();
        }
    }
}