using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace SecureApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // JWT configuration. The signing key is a DEVELOPMENT placeholder and is
        // overridable via the `Jwt__Key` environment variable. Do not use it for anything real.
        var jwt = builder.Configuration.GetSection("Jwt");
        var signingKey = Encoding.UTF8.GetBytes(
            jwt["Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured."));

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwt["Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(signingKey),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        builder.Services.AddAuthorization(options =>
            options.AddPolicy("Admin", policy => policy.RequireRole("admin")));

        builder.Services.AddSingleton<IDataStore, InMemoryDataStore>();

        var app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapApiEndpoints();

        app.Run();
    }
}
