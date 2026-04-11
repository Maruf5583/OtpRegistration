using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OtpRegistration.Services.Interfaces;
using OtpRegistration.Web.Data;
using OtpRegistration.Web.Models.Entities;
using OtpRegistration.Web.Services.Interfaces;

namespace OtpRegistration.Web.Services;

public class OtpService : IOtpService
{
    private readonly AppDbContext _db;
    private readonly OtpSettings _settings;
    private readonly ISmsService _smsService;
    private readonly ILogger<OtpService> _logger;

    public OtpService(
        AppDbContext db,
        IOptions<OtpSettings> settings,
        ISmsService smsService,
        ILogger<OtpService> logger)
    {
        _db = db;
        _settings = settings.Value;
        _smsService = smsService;
        _logger = logger;
    }

    public async Task<string> GenerateAndSaveOtpAsync(
        string phoneNumber, OtpPurpose purpose, int? userId = null)
    {
        // পুরনো OTP গুলো নিষ্ক্রিয় করুন
        var existingOtps = await _db.OtpRecords
            .Where(o => o.PhoneNumber == phoneNumber && o.Purpose == purpose && !o.IsUsed)
            .ToListAsync();

        foreach (var otp in existingOtps)
            otp.IsUsed = true;

        // 🔥 সিম্পল র‍্যান্ডম OTP জেনারেট
        Random rand = new Random();
        string otpCode = rand.Next(100000, 999999).ToString(); // 6 ডিজিটের OTP

        _logger.LogInformation($"📱 OTP for {phoneNumber}: {otpCode}");

        // OTP সংরক্ষণ (সিম্পল স্ট্রিং হিসেবেও রাখতে পারেন)
        var otpRecord = new OtpRecord
        {
            PhoneNumber = phoneNumber,
            OtpHash = otpCode, // 🔥 সরাসরি OTP স্টোর করুন (হ্যাশ ছাড়া)
            Purpose = purpose,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            IsUsed = false
        };

        _db.OtpRecords.Add(otpRecord);
        await _db.SaveChangesAsync();

        // SMS পাঠান
        string message = $"Your OTP is: {otpCode}. Valid for {_settings.ExpiryMinutes} minutes.";
        await _smsService.SendSmsAsync(phoneNumber, message);

        return otpCode;
    }

    public async Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode, OtpPurpose purpose)
    {
        // 🔥 সরাসরি OTP ম্যাচ করুন
        var record = await _db.OtpRecords
            .FirstOrDefaultAsync(o => o.PhoneNumber == phoneNumber
                && o.OtpHash == otpCode  // সরাসরি তুলনা
                && o.Purpose == purpose
                && !o.IsUsed
                && o.ExpiresAt > DateTime.UtcNow);

        if (record != null)
        {
            record.IsUsed = true;
            await _db.SaveChangesAsync();
            return true;
        }

        return false;
    }
}