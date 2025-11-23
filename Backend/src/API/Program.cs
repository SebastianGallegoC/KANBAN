/**
 * Program.cs
 * Punto de entrada de la aplicación y configuración de servicios
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using System.Text;
using FluentValidation;
using KanbanSystem.API.Middlewares;
using KanbanSystem.Application.Interfaces;
using KanbanSystem.Application.Services;
using KanbanSystem.Application.Validators;
using KanbanSystem.Core.Interfaces;
using KanbanSystem.Infrastructure.Data;
using KanbanSystem.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ===== CONFIGURACIÓN DE SERILOG =====
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// ===== CONFIGURACIÓN DE BASE DE DATOS =====
// Detectar automáticamente si usar SQLite (local) o SQL Server (configurado)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";
var useSqlite = connectionString.Contains("fake_server_name") || string.IsNullOrWhiteSpace(connectionString);

if (useSqlite)
{
    Log.Warning("⚠️ Usando SQLite en memoria (base de datos temporal). Configura SQL Server en appsettings.json para persistencia.");
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite("DataSource=:memory:"));
}
else
{
    Log.Information("✅ Usando SQL Server configurado.");
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
}

// ===== CONFIGURACIÓN DE CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL del frontend Angular
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// ===== CONFIGURACIÓN DE JWT =====
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "SuperSecretKeyForJWT_ChangeInProduction_32CharactersMinimum!";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// ===== INYECCIÓN DE DEPENDENCIAS =====
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IReportService, ReportService>();

// ===== CONFIGURACIÓN DE FLUENT VALIDATION =====
// Nota: FluentValidation se usa manualmente en los servicios
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestDtoValidator>();

// ===== CONFIGURACIÓN DE CONTROLLERS =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ===== CONFIGURACIÓN DE SWAGGER =====
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Kanban System API",
        Version = "v1",
        Description = "API completa para sistema Kanban con autenticación JWT, CRUD y exportación de reportes",
        Contact = new OpenApiContact
        {
            Name = "Sistema Kanban",
            Email = "admin@kanban.com"
        }
    });

    // Configuración de autenticación JWT en Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Autenticación JWT. Ingrese 'Bearer' [espacio] y luego su token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ===== INICIALIZAR BASE DE DATOS =====
// Variables para mantener la conexión de SQLite en memoria abierta durante toda la aplicación
IServiceScope? sqliteScope = null;
ApplicationDbContext? sqliteContext = null;

if (useSqlite)
{
    try
    {
        sqliteScope = app.Services.CreateScope();
        sqliteContext = sqliteScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        sqliteContext.Database.OpenConnection(); // Mantener la conexión abierta para SQLite en memoria
        sqliteContext.Database.EnsureCreated(); // Crear esquema con seed data
        Log.Information("✅ Base de datos SQLite inicializada correctamente");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "❌ Error inicializando base de datos SQLite");
        throw;
    }
}

// ===== MIDDLEWARES =====
app.UseMiddleware<ErrorHandlingMiddleware>();

// Swagger habilitado para desarrollo
app.UseSwagger();
app.UseSwaggerUI();

// app.UseHttpsRedirection(); // Comentado temporalmente para desarrollo local
app.UseCors("AllowAngularApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// ===== INICIAR APLICACIÓN =====
Log.Information("Iniciando Kanban System API...");
Log.Information("Ejecutando app.Run() en http://localhost:5000");
app.Run();
Log.Information("✅ Aplicación finalizada correctamente");
