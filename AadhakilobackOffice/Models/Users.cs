namespace AadhakiloBackOffice.Models
{
    public class Users
    {
        public long Id { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? OTP { get; set; }
        public string? AuthToken { get; set; }
        public string? DeviceType { get; set; }
        public DateTime created_on { get; set; }
    }
}
