namespace AadhakiloBackOfficeAPI.Entities
{
    public class GetOrders
    {
        public long OrderID { get; set; }
        public DateTime OrderPlacedAt { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public decimal ItemAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal TotalAmount { get; set; }
        public required string SelectedAddress { get; set; }
        public required string DeliveryStatus { get; set; }
    }
}
