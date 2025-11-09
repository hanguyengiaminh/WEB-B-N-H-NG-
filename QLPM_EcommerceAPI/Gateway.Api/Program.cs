using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Ocelot configuration
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Services
builder.Services.AddOpenApi();

// === SỬA 1: THÊM CẤU HÌNH CORS VÀO ĐÂY ===
builder.Services.AddCors(options =>
{
    // Tạo một chính sách (policy) tên là "AllowAll"
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()  // Cho phép mọi nguồn (origin)
              .AllowAnyHeader() // Cho phép mọi header
              .AllowAnyMethod()); // Cho phép mọi phương thức (GET, POST, OPTIONS...)
});

// ==========================================================
// THÊM CẤU HÌNH XÁC THỰC (JWT) VÀO GATEWAY
// ==========================================================
var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-super-secret-key-change-in-production-please";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ECommerce.Auth";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "ECommerce.Client";
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

// Thêm Authentication Service
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options => // Thêm cấu hình "Bearer"
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = signingKey
        };
    });

builder.Services.AddAuthorization();
// ==========================================================

// Thêm Ocelot (phải sau AddAuthentication)
builder.Services.AddOcelot(builder.Configuration);


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Dòng này phải ở Gateway
app.UseHttpsRedirection();

// === SỬA 2: THÊM MIDDLEWARE CORS VÀO ĐÂY (PHẢI TRƯỚC OCELOT) ===
app.UseCors("AllowAll");

// ==========================================================
// THÊM MIDDLEWARE XÁC THỰC VÀO APP
// ==========================================================
app.UseAuthentication();
app.UseAuthorization();
// ==========================================================


await app.UseOcelot();

app.Run();