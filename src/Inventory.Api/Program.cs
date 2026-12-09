using System.Reflection;
using System.Text.Json.Serialization;
using Inventory.Api.Middleware;
using Inventory.Api.Repositories;
using Inventory.Api.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IInventoryRepository, InMemoryInventoryRepository>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IInventoryService>(sp =>
    new InventoryService(sp.GetRequiredService<IInventoryRepository>(), sp.GetRequiredService<TimeProvider>()));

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

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

/// <summary>Потрібен для інтеграційних тестів (WebApplicationFactory).</summary>
public partial class Program { }
