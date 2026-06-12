using AadhakiloBackOfficeAPI.Entities;
using AadhakiloBackOfficeAPI.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AadhakiloBackOfficeAPI.EndPoint
{
    public static class AadhakiloJWTEndPoint
    {
        public static RouteGroupBuilder MapAadhakiloJWTEndPoint(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/AadhakiloBackOffice").WithParameterValidation();

            group.MapPost("/Login", (HttpRequest request, IConfiguration config) =>
            {
                var JWTUserName = config["JWTUserName"];
                var JWTPassword = config["JWTPassword"];
                var JWTSecretKey = config["JWTSecretKey"];
                var JWTIssuer = config["JWTIssuer"];
                var JWTAudience = config["JWTAudience"];

                var authHeader = request.Headers["Authorization"].ToString();

                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                {
                    return Results.Unauthorized();
                }

                // Decode Base64 username:password
                var encodedCredentials = authHeader.Substring("Bearer ".Length).Trim();
                var decodedBytes = Convert.FromBase64String(encodedCredentials);
                var decodedString = Encoding.UTF8.GetString(decodedBytes);
                var credentials = decodedString.Split(':');

                if (credentials.Length != 2)
                {
                    return Results.BadRequest("Invalid credentials format");
                }

                var username = credentials[0];
                var password = credentials[1];

                // Replace with your real validation logic
                if (username == JWTUserName && password == JWTPassword)
                {
                    var claims = new[]
                    {
                         new Claim(JwtRegisteredClaimNames.Sub, username),
                         new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    };

                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JWTSecretKey));
                    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    var expires = DateTime.UtcNow.AddHours(12);

                    var token = new JwtSecurityToken(
                        issuer: JWTIssuer,
                        audience: JWTAudience,
                        claims: claims,
                        expires: expires,
                        signingCredentials: creds
                    );

                    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                    return Results.Ok(new { token = tokenString });
                }

                return Results.Unauthorized();
            });

            return group;
        }
    }
}
