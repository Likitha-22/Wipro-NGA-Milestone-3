using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecureAuthAPI.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---------------------
// Database (In-Memory)
// ---------------------
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("SecureDB"));

// ---------------------
// Identity
// ---------------------
builder.Services.AddIdentityCore<AppUser>()
    .AddEntityFrameworkStores<AppDbContext>();

// ---------------------
// JWT Configuration
// ---------------------
var key = Encoding.ASCII.GetBytes("SuperSecretKey123!@#");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true; // Set false if using HTTP for dev
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
})
.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    options.ClientId = "YOUR_ACTUAL_GOOGLE_CLIENT_ID";
    options.ClientSecret = "YOUR_ACTUAL_GOOGLE_CLIENT_SECRET";
});

// ---------------------
// Swagger & Controllers
// ---------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------------------
// Security Headers
// ---------------------
app.UseHsts();
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
    ctx.Response.Headers["Content-Security-Policy"] = "default-src 'self'";
    await next();
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// ---------------------
// Swagger in Development
// ---------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

