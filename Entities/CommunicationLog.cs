using System.ComponentModel.DataAnnotations.Schema;

namespace AadhakiloBackOfficeAPI.Entities
{
    public class CommunicationLog
    {
        public long id {  get; set; }
        public long OrderID {  get; set; }

        public string? EmailContent {  get; set; }
        public bool isEmailSent { get; set; }

        public string? WhatsAppContent { get; set; }
        public bool isWhatsAppSent { get; set; }

        public string? SMSContent { get; set; }
        public bool isSMSSent { get; set; }
    }
}
