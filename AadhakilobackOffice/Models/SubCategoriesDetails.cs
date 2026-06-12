    namespace AadhakiloBackOffice.Models
    {
        public class SubCategoriesDetails
        {
            public long Id { get; set; }
            public long SubCategoryID { get; set; }
            public bool? Return { get; set; }
            public bool? Exchange { get; set; }
            public bool? Imported { get; set; }
            public bool? Organic { get; set; }
            public string? Brand { get; set; }
            public string? GoodFor { get; set; }
            public int? ShelfDays { get; set; }
            public string? FSSAI { get; set; }
            public string? TradeLicense { get; set; }
            public string? Description { get; set; }
            public string? UpdatedBy { get; set; }

        }

        public class SubCategoriesDetailsRequest
        {
            public SubCategoriesDetails subCategoriesDetails { get; set; }
            public string agentName { get; set; }
        }
    }
