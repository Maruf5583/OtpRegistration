using OtpRegistration.Services.Interfaces;
using OtpRegistration.Web.Services.Interfaces;


namespace OtpRegistration.Web.Services;


// ✅ FakeSmsService — Twilio এর পরিবর্তে Console এ OTP দেখাবে
// Production এ গেলে শুধু এই class টা TwilioSmsService দিয়ে replace করুন
public class FakeSmsService : ISmsService
{
    private readonly ILogger<FakeSmsService> _logger;

    public FakeSmsService(ILogger<FakeSmsService> logger)
    {
        _logger = logger;
    }

     public Task SendSmsAsync(string toNumber, string message)
    {
        // Development এ OTP টা Console এ দেখাবে
        _logger.LogWarning("📱 [FAKE SMS] To: {Phone} | Message: {Message}", toNumber, message);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n==============================");
        Console.WriteLine($"📱 FAKE SMS SENT");
        Console.WriteLine($"To     : {toNumber}");
        Console.WriteLine($"Message: {message}");
        Console.WriteLine($"==============================\n");
        Console.ResetColor();
        return Task.CompletedTask;
    }
}