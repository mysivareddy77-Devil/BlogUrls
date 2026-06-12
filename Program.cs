using AadhakiloBackOfficeAPI.Data;
using AadhakiloBackOfficeAPI.EndPoint;
using Azure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// Load from Azure Key Vault
/*
string keyVaultUrl = builder.Configuration["VaultKey"];
builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUrl), new DefaultAzureCredential());
*/
builder.Services.AddRepositories(builder.Configuration);

// ✅ Add this line
builder.Services.AddAuthorization();


// var issuer = builder.Configuration["JWTIssuer"];
// var audience = builder.Configuration["JWTAudience"];
// var secretKey = builder.Configuration["JWTSecretKey"];


// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer(options =>
//     {
//         options.TokenValidationParameters = new TokenValidationParameters
//         {
//             ValidateIssuer = true,
//             ValidateAudience = true,
//             ValidateLifetime = true,
//             ValidateIssuerSigningKey = true,
//             ValidIssuer = issuer,
//             ValidAudience = audience,
//             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
//         };
//     });


var app = builder.Build();
//app.UseAuthentication(); // This validates the JWT token
app.UseAuthorization();  // This enforces the [Authorize] attribute

// Map endpoints
app.MapAadhakiloEndPoint(); //Map Aadhakilo EndPoint
app.MapAadhakiloPartnerEndPoint().RequireAuthorization(); //Map Aadhakilo EndPoint
app.MapAadhakiloBulkEndPoint().RequireAuthorization(); //Map Aadhakilo Bulk
app.MapAadhakiloJWTEndPoint(); //Map Aadhakilo EndPoint

app.MapGet("/", () => "Hello World!").RequireAuthorization();

// Simple health check endpoint
app.MapGet("/health", () =>
{
    return Results.Ok("Healthy");
});


app.Run();
