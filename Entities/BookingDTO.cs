using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AadhakiloBackOfficeAPI.Entities
{
    public class BookingDTO
    {
        // Booking fields
        public long Id { get; set; }
        public decimal ItemAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? SelectedAddress { get; set; }
        public string? DeliveryTime { get; set; }
        public string? DeliveryStatus { get; set; }
        public DateTime OrderPlacedAt { get; set; }

        // User fields
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }

        // Address fields
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }

    public class BookingProductsDTO
    {
        // Booking Product fields
        public long BookingId { get; set; }
        public string? SubCategory { get; set; }
        public int Units { get; set; }
        public string? Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
    }

}