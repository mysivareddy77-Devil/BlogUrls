using AadhakilobackOffice.data;
using AadhakilobackOffice.Services;
using AadhakiloBackOffice.Services;
using Azure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ====================
// 1. Load from Azure Key Vault
// ====================
// string keyVaultUrl = builder.Configuration["VaultKey"];
// if (!string.IsNullOrEmpty(keyVaultUrl))
// {
//     builder.Configuration.AddAzureKeyVault(
//         new Uri(keyVaultUrl),
//         new DefaultAzureCredential()
//     );
// }

// ====================
// 2. Get connection string
// ====================
var connectionString = builder.Configuration.GetConnectionString("AadhakiloStoreContextLive")
                      ?? builder.Configuration["AadhakiloStoreContextLive"];

if (string.IsNullOrEmpty(connectionString))
    throw new InvalidOperationException("Database connection string not found.");

// ====================
// 3. Configure DB Context
// ====================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ====================
// 4. Configure Identity + Roles
// ====================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // change to true if you want email confirmation
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddDefaultUI();

builder.Services.AddRazorPages();

// to register your API service
builder.Services.AddScoped<APIService>();
builder.Services.AddScoped<RazorViewToStringRenderer>();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
var app = builder.Build();

// ====================
// 5. Seed Roles & Admin User
// ====================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "Agent" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Create default admin if not exists
    string adminEmail = "praveen@aadhakilo.in";
    string adminPassword = "p@ssw0rd_2025"; // Change after first login

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(adminUser, adminPassword);
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// ====================
// 6. Middleware
// ====================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
