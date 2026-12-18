using EFCoreDemo.Api.Extensions;
using EFCoreDemo.Persistence;
using EFCoreDemo.Services.Interfaces;
using EFCoreDemo.Services.Services;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Data services and unit of work
builder.Services.AddTransient(typeof(IDataService<>), typeof(DataService<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();

builder.Services
    .AddFastEndpoints()
    .SwaggerDocument(o =>
    {
        o.ShortSchemaNames = true;
        o.DocumentSettings = s =>
        {
            s.Title = "EFCoreDemo API";
            s.Version = "v1";
        };
    });

var app = builder.Build();

app.ConfigureExceptionHandler();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = "api";
});

app.UseSwaggerGen();
app.MapHealthChecks("/health");

app.Run();
