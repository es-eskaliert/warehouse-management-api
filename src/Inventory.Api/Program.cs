using System.Reflection;
using System.Text.Json.Serialization;
using Inventory.Api.Data;
using Inventory.Api.Middleware;
using Inventory.Api.Repositories;
using Inventory.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Рядок підключення передається змінною середовища ConnectionStrings__Default (docker-compose + .env).
// Якщо його немає (запуск з IDE без Docker), використовується сховище в пам'яті, як у ЛР2.
var connectionString = builder.Configuration.GetConnectionString("Default");
var usePostgres = !string.IsNullOrWhiteSpace(connectionString);

builder.Services.AddSingleton(TimeProvider.System);
if (usePostgres)
{
    builder.Services.AddDbContext<InventoryDbContext>(o => o.UseNpgsql(connectionString));
    builder.Services.AddScoped<IInventoryRepository, EfInventoryRepository>();
    builder.Services.AddScoped<IInventoryService>(sp =>
        new InventoryService(sp.GetRequiredService<IInventoryRepository>(), sp.GetRequiredService<TimeProvider>()));
}
else
{
    builder.Services.AddSingleton<IInventoryRepository, InMemoryInventoryRepository>();
    builder.Services.AddSingleton<IInventoryService>(sp =>
        new InventoryService(sp.GetRequiredService<IInventoryRepository>(), sp.GetRequiredService<TimeProvider>()));
}

builder.Services.AddExceptionHandler<InventoryExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Warehouse Management API",
        Version = "v1",
        Description = "Система керування складом: товари, залишки, надходження/списання, переміщення, поповнення, історія."
    });
    var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xml))
        c.IncludeXmlComments(xml);
});

var app = builder.Build();

if (usePostgres)
    await DatabaseInitializer.EnsureCreatedAsync(app.Services, app.Logger);

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

// Перевірка стану: чи живий API і чи доступна база даних.
app.MapGet("/health", async (IServiceProvider sp) =>
{
    if (!usePostgres)
        return Results.Ok(new { status = "Healthy", storage = "InMemory" });
    using var scope = sp.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    return await db.Database.CanConnectAsync()
        ? Results.Ok(new { status = "Healthy", storage = "PostgreSQL" })
        : Results.Problem("База даних недоступна", statusCode: 503);
}).ExcludeFromDescription();

app.Run();

/// <summary>Потрібен для інтеграційних тестів (WebApplicationFactory).</summary>
public partial class Program { }
