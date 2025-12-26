namespace AadhakiloBackOffice.Models
{
    public class Note
    {
        public long id { get; set; }
        public long OrderID { get; set; }
        public string? AgentName { get; set; }
        public required string Notes { get; set; }
        public DateTime DateTime { get; set; }
    }
}
