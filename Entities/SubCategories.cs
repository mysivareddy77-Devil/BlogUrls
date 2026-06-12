namespace AadhakiloBackOfficeAPI.Entities
{
    public class SubCategories
    {
        public long id { get; set; }
        public int CategoryID { get; set; }
        public required string SubCategory { get; set; }
        public required string ImageURL { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public required string Units { get; set; }
        public int Priority { get; set; }
        public int Stock { get; set; }
        public int MaxItem { get; set; }
        public string HSNCode { get; set; }
        public decimal GSTPercentage { get; set; }
        public string? UpdatedBy { get; set; }
        public bool isAvailable { get; set; }
    }

    public class SubCategoriesRequest
    {
        public SubCategories subCategories { get; set; }
        public string agentName { get; set; }
    }

    public class DistinctSubCategories
    {
        public required string SubCategory { get; set; }
        public required string ImageURL { get; set; }
    }
}
