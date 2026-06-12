namespace AadhakiloBackOfficeAPI.Entities
{
    public class Users
    {
        public long Id { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? OTP { get; set; }
        public string?  AuthToken { get; set; }
        public string? DeviceType { get; set; }
        public DateTime created_on { get; set; }
    }

    public class LoginOTPRequest
    {
        public string PhoneNumber { get; set; }
        public string DeviceType { get; set; }
    }

    public class PartnerLogin
    {
        public long Id { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public string OTP { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Aadhar { get; set; }
        public string? PAN { get; set; }
        public string? License { get; set; }
        public string? VechicleNumber { get; set; }
        public string? RC { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateTime { get; set; }
    }

    public class BoolResult
    {
        public string Result { get; set; }
    }

    public class LoginOTP
    {
        public string PhoneNumber { get; set; }
        public string OTP { get; set; }
        public DateTime DateTime { get; set; }
    }

    public class validateOTPRequest
    {
        public string PhoneNumber { get; set; }
        public string OTP { get; set; }
    }

    public class ValidUserRequest
    {
        public string PhoneNumber { get; set; }
    }
}
