namespace AadhakiloBackOfficeAPI.Entities
{
    public class Note
    {
        public long Id { get; set; }
        public long OrderID { get; set; }
        public string? AgentName { get; set; }
        public required string Notes { get; set; }
        public DateTime DateTime { get; set; }
    }
}
