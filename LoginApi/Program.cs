using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// ✅ Tambahkan ini: service untuk controller
builder.Services.AddControllers();

// CORS untuk React
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowReact"); // HARUS sebelum MapControllers & middleware lain
app.MapControllers();       // Sekarang aman, karena AddControllers() sudah dipanggil
app.Run();