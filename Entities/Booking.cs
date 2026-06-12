namespace AadhakiloBackOfficeAPI.Entities
{
    public class AddBookingRequest
    {
        public Booking Booking { get; set; }
        public List<BookingProduct> BookingProducts { get; set; }
    }

    public class Booking
    {
        public long id { get; set; }
        public string? ReferenceID { get; set; }
        public long UserID { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public decimal ItemAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public int? CouponID { get; set; }
        public string? CouponCode { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public string PaymentTransID { get; set; }
        public string DeliveryTime { get; set; }   // varchar(100) in SP → string in C#
        public string SelectedAddress { get; set; }
        public string DeliveryStatus { get; set; }
        public string? Source { get; set; }
        public DateTime OrderPlacedAt { get; set; }
        public long? AssignedPartnerId { get; set; }
        public DateTime? AssignedTime { get; set; }
        public DateTime? DeliveredTime { get; set; }
        public bool IsVisible { get; set; } = true;
    }

    public class BookingProduct
    {
        public long Id { get; set; }              // Primary Key
        public long BookingID { get; set; }       // Foreign key to Booking
        public string SubCategory { get; set; }
        public string? ImageURL { get; set; }
        public int Units { get; set; }
        public string Quantity { get; set; }
        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class BookingResult
    {
        public long NewBookingID { get; set; }
    }

    public class BookingProductNetPrice
    {
        public long Id { get; set; }              // Primary Key
        public decimal? Price { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? NetPrice { get; set; }
    }

    public class GetBookingProducts
    {
        public long Id { get; set; }              // Primary Key
        public long BookingID { get; set; }       // Foreign key to Booking
        public string SubCategory { get; set; }
        public string? ImageURL { get; set; }
        public int Units { get; set; }
        public string Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? NetPrice { get; set; }
    }

}
