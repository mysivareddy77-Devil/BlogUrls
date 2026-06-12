namespace AadhakiloBackOfficeAPI.DTO
{
    // Used for Add / Update Blog API requests
    public class BlogUrlDto
    {
        public long Id { get; set; }  
        public int SubCategoryID { get; set; } // category reference
        public string BlogName { get; set; } = string.Empty; // blog title
        public string BlogUrl { get; set; } = string.Empty; // actual URL

        public string AgentName { get; set; } = string.Empty; // who is doing change
    }
}