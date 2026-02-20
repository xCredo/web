using ValeraApi.Services;
using ValeraApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.AllowAnyOrigin()    // Разрешаем запросы откуда угодно
              .AllowAnyMethod()    // Разрешаем любые методы (GET, POST, PUT...)
              .AllowAnyHeader();   // Разрешаем любые заголовки
    });
});

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IValeraService, ValeraService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=valera.db"));


var app = builder.Build();

// 🔥 СОЗДАНИЕ БД И ТАБЛИЦ
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//app.UseHttpsRedirection();

// Controllers
app.UseCors("AllowReact");
app.MapControllers();

app.Run();