namespace AadhakiloBackOfficeAPI.Entities
{
    public class GetOrdersDetailsResponse
    {
        public GetOrdersDetails OrdersDetails { get; set; }
        public CommunicationLog communicationLog { get; set; }
        public List<OrderProducts> OrderProducts { get; set; }
        public bool isEmailVerify { get; set; }
        public long InvoiceID { get; set; }

    }
}
