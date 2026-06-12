namespace AadhakiloBackOfficeAPI.Entities
{
    public class PartnerDeliverySummary
    {
        public long PartnerId { get; set; }
        public string PartnerName { get; set; }
        public int TotalDeliveries { get; set; }
    }

    public class PartnerDeliverySummaryRequest
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

}
