namespace OtpRegistration.Web.Services
{
    public class OtpSettings
    {
        public int Length { get; set; } = 6;
        public int ExpiryMinutes { get; set; } = 5;
    }
}