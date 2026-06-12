using Microsoft.AspNetCore.Mvc;

namespace AadhakiloBackOfficeAPI.Entities
{
    public class UpdateBookingProductRequest
    {
        public int id { get; set; }

        public string SubCategory { get; set; }

        public int Units { get; set; }

        public string Quantity { get; set; }

        public decimal SGST { get; set; }

        public decimal CGST { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Price { get; set; }
    }
}
