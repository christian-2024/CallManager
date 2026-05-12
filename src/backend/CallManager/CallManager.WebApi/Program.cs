using CallManager.CrossCutting.DependencyInjection.AutoMapper.Config;
using CallManager.CrossCutting.DependencyInjection.DbConfig;
using CallManager.CrossCutting.DependencyInjection.Repository;
using CallManager.CrossCutting.DependencyInjection.Service;
using CallManager.CrossCutting.DependencyInjection.Validation;
using CallManager.Shared.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Globalization;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

#region Services

builder.Services.AddMySqlDependency(builder.Configuration);
builder.Services.AddMySqlRepositoryDependency();
builder.Services.AddServiceDependency();
builder.Services.AddMapperConfiguration();
builder.Services.AddValidators();
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

#endregion Services

#region Authorization

builder.Services.AddHttpContextAccessor();

var appSettingsSection = builder.Configuration.GetSection("AppSettings");
var appSettings = appSettingsSection.Get<AppSettings>();
var key = Encoding.ASCII.GetBytes(appSettings.SecretKey);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = appSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = appSettings.Audience,
        ValidateLifetime = true, // Valida a expiração do token
        ClockSkew = TimeSpan.Zero // Remove o tempo de tolerância para expiração
    };
});

#endregion Authorization

#region Configurar TimeZoneInfo

var brazilTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
builder.Services.AddSingleton(brazilTimeZone);

// Configurar cultura
var defaultDateCulture = "pt-BR";
var ci = new CultureInfo(defaultDateCulture)
{
    NumberFormat = { CurrencySymbol = "R$" },
    DateTimeFormat =
    {
        ShortDatePattern = "dd/MM/yyyy",
        LongDatePattern = "dddd, d' de 'MMMM' de 'yyyy",
        ShortTimePattern = "HH:mm",
        LongTimePattern = "HH:mm:ss"
    }
};

CultureInfo.DefaultThreadCurrentCulture = ci;
CultureInfo.DefaultThreadCurrentUICulture = ci;

#endregion Configurar TimeZoneInfo

#region Swagger

builder.Services.AddControllers();

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Api Call Manager", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement{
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

#endregion Swagger

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactAll",
        policy =>
        {
            policy.WithOrigins("http://localhost:8080")
            .AllowAnyMethod()
            .AllowAnyHeader();
        });
});

var app = builder.Build();

#region Migrations Automatic

Log.Information("WebApi - Atualizando a base de dados do sistema");

try
{
    builder.Services.UpdateDatabase(app);
}
catch (Exception ex)
{
    Log.Information($"WebApi - Erro na atualização do banco: {ex.Message}");
}

#endregion Migrations Automatic

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseReDoc(c =>
    {
        c.RoutePrefix = "api-docs";
        c.SpecUrl = "/swagger/v1/swagger.json";
        c.DocumentTitle = "Api Call Manager";
    });
}

#region Global cors policy

app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
//app.UseCors("AllowReactAll");

#endregion Global cors policy

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Api Call Manager");
    c.RoutePrefix = string.Empty;
});

app.MapControllers();

app.Run();