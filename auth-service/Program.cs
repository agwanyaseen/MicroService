using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing");
var issuer = builder.Configuration["Jwt:Issuer"] ?? "MicroservicesPOC";
var audience = builder.Configuration["Jwt:Audience"] ?? "MicroservicesPOCClients";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("AllowReact");

app.MapGet("/", () => Results.Ok(new { Service = "AuthService", Status = "Running" }));


app.MapPost("/login", (LoginRequest req) =>
{
    // Hardcoded user for demo purposes
    const string demoUser = "testuser";
    const string demoPass = "P@ssw0rd";
    if (req.Username != demoUser || req.Password != demoPass)
    {
        return Results.Unauthorized();
    }

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, "1"), new Claim(ClaimTypes.Name, demoUser) };

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(double.Parse(builder.Configuration["Jwt:ExpiresMinutes"] ?? "60")),
        signingCredentials: creds
    );

    var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);

    return Results.Ok(new { access_token = tokenStr });
});

app.Run();

record LoginRequest(string Username, string Password);