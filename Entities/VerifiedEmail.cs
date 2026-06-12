namespace AadhakiloBackOfficeAPI.Entities
{
    public class VerifiedEmail
    {
        public long id { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? OTP { get; set; }
        public bool isVerify { get; set; }
        public DateTime date_time { get; set; }
    }
}
