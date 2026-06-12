namespace AadhakiloBackOfficeAPI.Entities
{
    public class WhatsappInboxMessage
    {
        public int id { get; set; }
        public string sid { get; set; }
        public string from_number { get; set; }
        public string to_number { get; set; }
        public DateTimeOffset? timestamp { get; set; }
        public string profile_name { get; set; }
        public string message_body { get; set; }
        public string message_type { get; set; }
        public string direction { get; set; }
        public string? delivery_status { get; set; }
        public bool? read_status { get; set; }
        public bool? replied { get; set; }
        public DateTimeOffset? created_at { get; set; }
        public DateTimeOffset? delivered_at { get; set; }
        public DateTimeOffset? read_at { get; set; }
        public DateTimeOffset? replied_at { get; set; }
    }
}
