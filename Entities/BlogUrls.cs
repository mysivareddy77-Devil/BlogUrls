    namespace AadhakiloBackOfficeAPI.Entities
    {
        // Represents BlogUrls table in SQL database
        public class BlogUrls
        {
            // Primary key column (auto increment)
            public long Id { get; set; }

            // Foreign key reference to SubCategory table
            public int SubCategoryID { get; set; }

            // Name of the blog (used in UI display + search)
            public required string BlogName { get; set; }

            // Actual blog URL (clickable link)
            public required string BlogUrl { get; set; }
        }
    }
