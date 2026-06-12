namespace AadhakiloBackOfficeAPI.Entities
{
    public class SendCommunicationRequest
    {
        public long OrderID {  get; set; }
        public bool isEmailSent {  get; set; }
        public bool isWhatsAppSent {  get; set; }
        public bool isSMSSent {  get; set; }
    }

    public class SendWhatsappMessageRequest
    {
        public long OrderID { get; set; }
        public string WhatsappTemplate {  get; set; }
    }
}
