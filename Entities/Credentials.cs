namespace AadhakiloBackOfficeAPI.Entities
{
    public class Credentials
    {
        public int id { get; set; }
        public required string Host { get; set; }
        public required string GoogleMapAPIKey { get; set; }
        public required string FireBaseApiKey { get; set; }
        public required string FireBaseAuthDomain { get; set; }
        public required string PhonePeBaseUrl { get; set; }
        public required string PhonePeMerchantId { get; set; }
        public required string PhonePeSaltKey { get; set; }
        public required string PhonePeSaltIndex { get; set; }
        public required string razorPayAPIKey { get; set; }
        public required string razorPayAPISecrete { get; set; }
        public string? BannerImageURL { get; set; }
        public string? VegetablesImageURL { get; set; }
        public bool IsActive { get; set; }
    }
}
