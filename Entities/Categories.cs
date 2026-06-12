namespace AadhakiloBackOfficeAPI.Entities
{
    public class Categories
    {
        public int id {  get; set; }
        public required string Category {  get; set; }
        public required string ImageURL {  get; set; }
        public int Priority {  get; set; }
        public string? UpdatedBy {  get; set; }
        public bool isAvailable {  get; set; }
    }

    public class CategoryRequest
    {
        public Categories Categories { get; set; }
        public string AgentName { get; set; }
    }
}
