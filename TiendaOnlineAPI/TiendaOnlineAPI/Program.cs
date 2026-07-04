using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TiendaOnlineAPI.Repositories;
using TiendaOnlineAPI.Services;
using TiendaOnlineBackend.Config;
using TiendaOnlineBackend.Database;
using TiendaOnlineBackend.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy
                .WithOrigins(
                    "http://localhost:4200",
                    "https://localhost:4200"
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

#region Registro de servicios

// Controllers
builder.Services.AddControllers();

// HttpContext y Cache
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

// Configuración
builder.Services.Configure<EncryptionSettings_>(
    builder.Configuration.GetSection("EncryptionSettings"));

// Registro de Servicios
builder.Services.AddScoped<EncryptionHelper>();
builder.Services.AddScoped<LoginRepository>();
builder.Services.AddScoped<JwtService>();

// Database Connection Manager
builder.Services.AddScoped<DatabaseConnectionManager>();
//builder.Services.AddScoped<DatabaseConnectionManager>(sp =>
//{
//    var configuration = sp.GetRequiredService<IConfiguration>();
//    var encryptionHelper = sp.GetRequiredService<EncryptionHelper>();
//    var environment = sp.GetRequiredService<IHostEnvironment>();

//    return new DatabaseConnectionManager(
//        configuration,
//        encryptionHelper,
//        environment);
//});

#endregion

#region JWT Authentication

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

#endregion

#region Swagger

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Tienda API",
        Version = "v1",
        Description = "Documentación de la API para Tienda Online"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingrese el token JWT. Ejemplo: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

#endregion

// =========================
// Construcción de la aplicación
// =========================

var app = builder.Build();

app.UseCors("AllowAngularApp");

#region Middleware

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();