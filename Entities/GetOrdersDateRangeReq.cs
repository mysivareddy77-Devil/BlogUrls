namespace AadhakiloBackOfficeAPI.Entities
{
    public class GetOrdersDateRangeReq
    {
        public DateTime FromDate {  get; set; }
        public DateTime ToDate {  get; set; }
        public string? DeliveryStatus {  get; set; }
    }
}
