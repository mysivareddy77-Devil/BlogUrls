namespace AadhakiloBackOffice.Models
{
    public class CommunicationLog
    {
        public long id { get; set; }
        public long OrderID { get; set; }
        public bool isEmailSent { get; set; }
        public bool isWhatsAppSent { get; set; }
        public bool isSMSSent { get; set; }
    }
}
