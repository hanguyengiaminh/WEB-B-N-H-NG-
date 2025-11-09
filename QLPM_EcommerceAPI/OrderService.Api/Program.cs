using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;

// ĐÃ XÓA 4 DÒNG USING AUTHENTICATION TẠI ĐÂY
// (JwtBearer, IdentityModel, Tokens, Text)

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// CORS dev
builder.Services.AddCors(options =>
{
    // Tên policy là "AllowAll"
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// DbContext
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<OrderDbContext>(options => options.UseSqlServer(conn,
    // SỬA LỖI XUNG ĐỘT: Thêm dòng này để tạo bảng lịch sử riêng
    sql => sql.MigrationsHistoryTable("__EFMigrationsHistory_Order")
));

// ==========================================================
// ĐÃ XÓA TOÀN BỘ KHỐI CẤU HÌNH JWT VÀ AUTHENTICATION TẠI ĐÂY
// ==========================================================

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// [SỬA LỖI] BÌNH LUẬN DÒNG NÀY ĐỂ SỬA LỖI 401
// app.UseHttpsRedirection(); 

// [SỬA LỖI CHÍNH TẢ] Sửa "AlloweAll" thành "AllowAll"
app.UseCors("AllowAll");

// ==========================================================
// ĐÃ XÓA 2 DÒNG MIDDLEWARE AUTH TẠI ĐÂY
// ==========================================================
// app.UseAuthentication();
// app.UseAuthorization();

app.MapControllers();

// Ensure DB created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();