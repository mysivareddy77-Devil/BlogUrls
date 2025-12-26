namespace AadhakiloBackOffice.Models
{
    public class Categories
    {
        public int id { get; set; }
        public required string Category { get; set; }
        public required string ImageURL { get; set; }
        public int Priority { get; set; }
        public bool isAvailable { get; set; }
    }
}
