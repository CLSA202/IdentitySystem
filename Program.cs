using System.Text;
using IdentitySystem.Data;
using IdentitySystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Read port from ASPNETCORE_URLS env var (not hardcoded)
// ASP.NET Core handles ASPNETCORE_URLS automatically via the host builder.

builder.Services.AddControllers();

// Database - SQLite for portability
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=identity.db"));

// JWT config
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super-secret-key-for-identity-system-2024-enterprise";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "IdentitySystem";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "IdentitySystemClients";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsync("{\"error\":\"Unauthorized. A valid Bearer token is required.\"}");
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuditService>();

var app = builder.Build();

// Auto-migrate and seed on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
