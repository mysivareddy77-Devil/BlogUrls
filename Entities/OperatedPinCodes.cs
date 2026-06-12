namespace AadhakiloBackOfficeAPI.Entities
{
    public class OperatedPinCodes
    {
        public long id {  get; set; }
        public required string AllowedPinCodes {  get; set; }
        public string? UpdatedBy {  get; set; }
        public bool isActive {  get; set; }
    }
}
