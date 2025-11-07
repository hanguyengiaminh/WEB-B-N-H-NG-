using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Ocelot configuration
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Services
builder.Services.AddOpenApi();
builder.Services.AddOcelot(builder.Configuration);

// === SỬA 1: THÊM CẤU HÌNH CORS VÀO ĐÂY ===
builder.Services.AddCors(options =>
{
    // Tạo một chính sách (policy) tên là "AllowAll"
	options.AddPolicy("AllowAll", policy =>
		policy.AllowAnyOrigin()  // Cho phép mọi nguồn (origin)
			  .AllowAnyHeader() // Cho phép mọi header
			  .AllowAnyMethod()); // Cho phép mọi phương thức (GET, POST, OPTIONS...)
});
// ===================================

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

// === SỬA 2: THÊM MIDDLEWARE CORS VÀO ĐÂY (PHẢI TRƯỚC OCELOT) ===
app.UseCors("AllowAll");
// ===============================================

await app.UseOcelot();

app.Run();