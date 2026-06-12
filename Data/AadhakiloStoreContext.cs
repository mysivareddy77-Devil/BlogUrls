using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using AadhakiloBackOfficeAPI.Entities;

namespace AadhakiloBackOfficeAPI.Data
{
    public class AadhakiloStoreContext : DbContext
    {

        /// <summary>
        /// Represents the `GetOrders` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `GetOrders` table.
        /// </summary>
        public DbSet<GetOrders> getOrders => Set<GetOrders>();
        public DbSet<Expenses> procurement => Set<Expenses>();
        public DbSet<DistinctSubCategories> distinctSubCategories  => Set<DistinctSubCategories>();

        /// <summary>
        /// Represents the `GetOrdersDetails` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `GetOrdersDetails` table.
        /// </summary> 
        public DbSet<GetOrdersDetails> ordersDetails => Set<GetOrdersDetails>();

        /// <summary>
        /// Represents the `CommunicationLog` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `CommunicationLog` table.
        /// </summary>
        public DbSet<CommunicationLog> communicationLog => Set<CommunicationLog>();
        
        /// <summary>
        /// Represents the `GetOrdersDetails` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `GetOrdersDetails` table.
        /// </summary>
        public DbSet<OrderProducts> orderProducts => Set<OrderProducts>();

        /// <summary>
        /// Represents the `Categories` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `Categories` table.
        /// </summary>
        public DbSet<Categories> categories => Set<Categories>();

        /// <summary>
        /// Represents the `SubCategories` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `SubCategories` table.
        /// </summary>
        public DbSet<SubCategories> subCategories => Set<SubCategories>();
            
            /// <summary>
            /// Represents the BlogUrls table in the database.
            /// Entity Framework will use this property to perform CRUD operations on the BlogUrls table.
            /// </summary>
            public DbSet<BlogUrls> blogUrls => Set<BlogUrls>();

        /// <summary>
        /// Represents the `SubCategoriesDetails` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `SubCategories` table.
        /// </summary>
        public DbSet<SubCategoriesDetails> subCategoriesDetails => Set<SubCategoriesDetails>();  
        
        /// <summary>
        /// Represents the `DailyDemand` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `DailyDemand` table.
        /// </summary>
        public DbSet<DailyDemand> dailyDemand => Set<DailyDemand>();

        /// <summary>
        /// Represents the `Users` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `Users` table.
        /// </summary>
        public DbSet<Users> users => Set<Users>();

        /// <summary>
        /// Represents the `OperatedPinCodes` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `OperatedPinCodes` table.
        /// </summary>
        public DbSet<OperatedPinCodes> operatedPinCodes => Set<OperatedPinCodes>();  
        
        /// <summary>
        /// Represents the `OperatedPinCodes` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `OperatedPinCodes` table.
        /// </summary>


        public DbSet<AadhakiloSettings> aadhakiloSettings => Set<AadhakiloSettings>();
        public DbSet<Invoices> invoices => Set<Invoices>();

        /// <summary>
        /// Represents the `BookingDTO` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `BookingDTO` table.
        /// </summary>
        public DbSet<BookingDTO> bookingDTO => Set<BookingDTO>();

        /// <summary>
        /// Represents the `Coupons` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `Coupons` table.
        /// </summary>
        public DbSet<Coupons> coupons => Set<Coupons>();

        /// <summary>
        /// Represents the `Credentials` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `Credentials` table.
        /// </summary>
        public DbSet<Credentials> credentials => Set<Credentials>();

        /// <summary>
        /// Represents the `VerifiedEmail` table in the database.
        /// Entity Framework will use this property to perform CRUD operations on the `VerifiedEmail` table.
        /// </summary>
        public DbSet<VerifiedEmail> verifiedEmail => Set<VerifiedEmail>();
        public DbSet<Note> notes => Set<Note>();
        public DbSet<PartnerLogin> partnerLogin => Set<PartnerLogin>();

        public DbSet<BoolResult> BoolResults { get; set; }
        public DbSet<WhatsappInboxMessage> whatsappInboxMessage { get; set; }

        // Register SP result model
        public DbSet<BookingResult> BookingResults { get; set; }
        public DbSet<GetBookingProducts> getBookingProducts { get; set; }
        public DbSet<BookingProduct> bookingProducts { get; set; }
        public DbSet<PartnerDeliverySummary> partnerDeliverySummaries { get; set; }
        public DbSet<Booking> booking { get; set; }

        /// <summary>
        /// Constructor to initialize the context with specified options.
        /// Options typically include the database provider and connection string.
        /// </summary>
        /// <param name="options">Configuration options for the DbContext.</param>
        public AadhakiloStoreContext(DbContextOptions<AadhakiloStoreContext> options) : base(options)
        {

        }

        /// <summary>
        /// Configures the model when the database schema is being created or updated.
        /// This method is called by Entity Framework during the setup process.
        /// </summary>
        /// <param name="modelBuilder">The ModelBuilder used to configure the database schema.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GetOrders>().HasNoKey(); //  Keyless entity because it's a stored procedure result
            modelBuilder.Entity<GetOrdersDetails>().HasNoKey(); //  Keyless entity because it's a stored procedure result
            modelBuilder.Entity<OrderProducts>().HasNoKey(); //  Keyless entity because it's a stored procedure result
            modelBuilder.Entity<DailyDemand>().HasNoKey(); // Keyless entity because it's a stored procedure result
            modelBuilder.Entity<DistinctSubCategories>().HasNoKey();
            modelBuilder.Entity<BookingDTO>().HasNoKey();
            modelBuilder.Entity<BoolResult>().HasNoKey();
            modelBuilder.Entity<BookingResult>().HasNoKey();
            modelBuilder.Entity<PartnerDeliverySummary>().HasNoKey();

            // Applies configurations from all classes in the current assembly that implement IEntityTypeConfiguration<T>.
            // This helps in modularizing and organizing the entity configurations.
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
