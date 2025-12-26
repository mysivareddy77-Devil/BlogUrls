namespace AadhakiloBackOffice.Models
{
    public class OperatedPinCodes
    {
        public long id { get; set; }
        public required string AllowedPinCodes { get; set; }
        public bool isActive { get; set; }
    }
}
