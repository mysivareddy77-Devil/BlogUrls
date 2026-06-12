namespace AadhakiloBackOffice.Models
{
    public class BlogUrlDto
    {
        public long Id { get; set; }
        public int SubCategoryID { get; set; }
        public string BlogName { get; set; } = string.Empty;
        public string BlogUrl { get; set; } = string.Empty;
        public string AgentName { get; set; } = string.Empty;
    }
}