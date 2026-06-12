namespace AadhakiloBackOfficeAPI.Entities
{
    public class Expenses
    {
        public long id { get; set; }
        public required string ItemName { get; set; }
        public string? Unit { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Amount { get; set; }
        public string? VendorName { get; set; }
        public string PaymentType { get; set; }
        public required string ProcuredBy { get; set; }
        public required string UpdatedBy { get; set; }
        public string? ProductType { get; set; }
        public DateTime? ProcurementDateTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Remarks { get; set; }
    }

}
