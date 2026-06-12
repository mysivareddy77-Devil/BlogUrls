using AadhakiloBackOfficeAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AadhakiloBackOfficeAPI.Data
{
    public static class DataExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            /*
            // Get the connection string from appsettings.json
            var connString = configuration["AadhakiloStoreContextLive"];
            */

            var connString = configuration.GetConnectionString("DefaultConnection");

            // Register DbContext and the repository
            services.AddDbContext<AadhakiloStoreContext>(options =>
                options.UseSqlServer(connString)) // Ensure SQL Server is being used
                .AddScoped<IAadhakiloRepository, EFAadhakiloRepository>(); // Correct repository

            return services;
        }
    }
}
