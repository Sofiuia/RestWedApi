using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Data;
using RestaurantSystem.Interfaces;
using RestaurantSystem.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Додаємо підтримку контролерів
builder.Services.AddControllers();

// Реєструємо твою базу даних
builder.Services.AddDbContext<AppDbContext>();

// Реєструємо зв'язок Інтерфейс -> Репозиторій (N-Layer)
builder.Services.AddScoped<IDishRepository, DishRepository>();

// Налаштовуємо Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Вмикаємо Swagger у браузері
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();