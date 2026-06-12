namespace AadhakiloBackOfficeAPI.Entities
{
    public class GetOrdersDetails
    {
        public long OrderID { get; set; }
        public string? ReferenceID { get; set; }
        public DateTime OrderPlacedAt { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public decimal ItemAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public string? PaymentTransID { get; set; }
        public string? DeliveryTime { get; set; }
        public string? SelectedAddress { get; set; }
        public string? DeliveryStatus { get; set; }
        public string? Source { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public decimal? roundOff { get; set; }

    }
    public class OrderProducts
    {
        public long ItemID { get; set; }
        public required string SubCategory {  get; set; }
        public string? ImageURL {  get; set; }
        public int Units {  get; set; }
        public required string Quantity {  get; set; }
        public string? HSNCode { get; set; }
        public decimal? GSTPercentage { get; set; }
        public decimal? SGST {  get; set; }
        public decimal? CGST {  get; set; }
        public decimal Price {  get; set; }
        public decimal TotalPrice {  get; set; }
    }
}
