namespace AadhakiloBackOfficeAPI.Entities
{
    public class UpdateDeliveryStatusReq
    {
        public long OrderID {  get; set; }
        public required string DeliveryStatus {  get; set; }
    } 
    
    public class UpdateDeliveryStatusPartnerReq
    {
        public long OrderID {  get; set; }
        public long PartnerID { get; set; }
        public required string DeliveryStatus {  get; set; }
    }

    public class ImageUploadRequest
    {
        public long OrderID { get; set; }
        public required string FileName { get; set; }
        public required string Base64Image { get; set; }
    }
}
