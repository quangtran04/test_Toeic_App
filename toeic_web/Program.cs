using Microsoft.EntityFrameworkCore;
using toeic_web.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Lấy connection string từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//Thêm DbContext
builder.Services.AddDbContext<SupabaseDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();