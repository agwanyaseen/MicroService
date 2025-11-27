using System.Text;
using ListingService.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing");
var issuer = builder.Configuration["Jwt:Issuer"] ?? "MicroservicesPOC";
var audience = builder.Configuration["Jwt:Audience"] ?? "MicroservicesPOCClients";

builder.Services.AddDbContext<ListingDbContext>(opt => opt.UseInMemoryDatabase("ListingsDb"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", p => p.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod());
});

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = issuer,
        ValidAudience = audience
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors("AllowReact");
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ListingDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => Results.Ok(new { Service = "ListingService", Status = "Running" }));

app.MapGet("/listings", async (ListingDbContext db) => Results.Ok(await db.Listings.ToListAsync()))
   .RequireAuthorization();

app.Run();
