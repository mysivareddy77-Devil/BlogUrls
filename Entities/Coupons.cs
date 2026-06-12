namespace AadhakiloBackOfficeAPI.Entities
{
    public class Coupons
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string? CouponType { get; set; }
        public decimal? DiscountAmount { get; set; }
        public int? DiscountPercentage { get; set; }
        public bool IsPercentage { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public decimal? ItemMinAmount { get; set; }
        public decimal? ItemMaxAmount { get; set; }
        public decimal? TotalMinAmount { get; set; }
        public decimal? TotalMaxAmount { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsActive { get; set; }
    }
}
