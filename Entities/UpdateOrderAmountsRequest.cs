namespace AadhakiloBackOfficeAPI.Entities
{
    public class UpdateOrderAmountsRequest
    {
        public long OrderID { get; set; }

        public decimal ItemAmount { get; set; }

        public decimal HandlingFee { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal CGST { get; set; }

        public decimal SGST { get; set; }

        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
