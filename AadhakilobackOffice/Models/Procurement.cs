using System.ComponentModel.DataAnnotations;

namespace AadhakilobackOffice.Models
{
    public class Procurement
    {
        public long id { get; set; }

        [Required(ErrorMessage = "Item Name is required")]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; }


        [Required(ErrorMessage = "Unit is required")]
        public string Unit { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal? Quantity { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal? Amount { get; set; }

        [Display(Name = "Vendor Name")]
        public string? VendorName { get; set; }  
        [Display(Name = "Payment Type")]
        public string? PaymentType { get; set; }

        [Required(ErrorMessage = "Procured By is required")]
        [Display(Name = "Procured By")]
        public string ProcuredBy { get; set; }

        [Display(Name = "Update By")]
        public string? UpdatedBy { get; set; }  
        
        [Display(Name = "Product Type")]
        [Required(ErrorMessage = "Product Type is required")]
        public string? ProductType { get; set; }

        [Display(Name = "Procurement Date Time")]
        public DateTime? ProcurementDateTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Remarks { get; set; }
    }
}
