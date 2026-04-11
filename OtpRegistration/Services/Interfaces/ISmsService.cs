namespace OtpRegistration.Services.Interfaces
{
    public interface ISmsService
    {
        Task SendSmsAsync(string toNumber, string message);
    }
}
