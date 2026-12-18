using System.Text;
using EFCoreDemo.Api.Extensions;
using EFCoreDemo.Persistence;
using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using EFCoreDemo.Services.Options;
using EFCoreDemo.Services.Services;
using FastEndpoints;
using FastEndpoints.Security;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Data services, unit of work, and auth services
builder.Services.AddTransient(typeof(IDataService<>), typeof(DataService<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// Register DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// JWT options (SigningKey stored in dotnet user-secrets for Development)
var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
var jwtOptions = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey) || Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32)
    throw new InvalidOperationException("Jwt:SigningKey must be configured (for example via dotnet user-secrets in Development) and at least 32 bytes long.");
if (string.IsNullOrWhiteSpace(jwtOptions.Issuer) || string.IsNullOrWhiteSpace(jwtOptions.Audience))
    throw new InvalidOperationException("Jwt:Issuer and Jwt:Audience must be configured.");

builder.Services.Configure<JwtOptions>(jwtSection);

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();

builder.Services.AddAuthenticationJwtBearer(
    s => s.SigningKey = jwtOptions.SigningKey,
    b =>
    {
        b.TokenValidationParameters.ValidateIssuer = true;
        b.TokenValidationParameters.ValidIssuer = jwtOptions.Issuer;
        b.TokenValidationParameters.ValidateAudience = true;
        b.TokenValidationParameters.ValidAudience = jwtOptions.Audience;
        b.TokenValidationParameters.ValidateLifetime = true;
        b.TokenValidationParameters.ClockSkew = TimeSpan.FromMinutes(1);
    });

builder.Services.AddAuthorization();

builder.Services
    .AddFastEndpoints()
    .SwaggerDocument(o =>
    {
        o.EnableJWTBearerAuth = true;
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

app.UseAuthentication();
app.UseAuthorization();

app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = "api";
});

app.UseSwaggerGen();
app.MapHealthChecks("/health");

app.Run();
