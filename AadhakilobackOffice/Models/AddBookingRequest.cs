using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace AadhakilobackOffice.Models
{
    public class AddBookingRequest
    {
        public Booking Booking { get; set; }
        public List<BookingProduct> BookingProducts { get; set; }
    }

    public class Booking
    {
        [Range(1, long.MaxValue, ErrorMessage = "User is required")]
        public long UserID { get; set; }

        [Required, EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required, Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Item amount should be more than 0")]
        public decimal ItemAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        [ValidateNever]
        public int? CouponID { get; set; }
        [ValidateNever]
        public string CouponCode { get; set; }
        public decimal Discount { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount should be more than 0")]
        public decimal TotalAmount { get; set; }
        [ValidateNever]
        public string PaymentTransID { get; set; }

        [Required(ErrorMessage = "Delivery Time is required")]
        public string DeliveryTime { get; set; }   // varchar(100) in SP → string in C#

        [Required(ErrorMessage = "Address is required")]
        public string SelectedAddress { get; set; }

        [Required(ErrorMessage = "DeliveryStatus is required")]
        public string DeliveryStatus { get; set; }
        [Required(ErrorMessage = "Source is required")]
        public string Source { get; set; }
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
        [Required(ErrorMessage = "At least one valid product must be added")]
        public string SubCategory { get; set; }
        [ValidateNever]
        public string? ImageURL { get; set; }
        public int Units { get; set; }
        public string Quantity { get; set; }
        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class GetBookingProducts
    {
        public long Id { get; set; }              // Primary Key
        public long BookingID { get; set; }       // Foreign key to Booking
        public string SubCategory { get; set; }
        public string ImageURL { get; set; }
        public int Units { get; set; }
        public string Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? NetPrice { get; set; }
    }

}
