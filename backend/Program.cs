using DotNetEnv;
using Backend.Data;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;

// Betöltjük a .env fájlt
DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);

var connectionString = $"Host={Env.GetString("PGHOST")};" +
                       $"Port={Env.GetString("PGPORT")};" +
                       $"Database={Env.GetString("PGDATABASE")};" +
                       $"Username={Env.GetString("PGUSER")};" +
                       $"Password={Env.GetString("PGPASSWORD")};" +
                       $"SSL Mode=Require;Trust Server Certificate=true";

if (!builder.Environment.IsEnvironment("Test"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger + Controller támogatás
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Put **_only_** your JWT Bearer token on textbox below!",

        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    c.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});

builder.Services.AddControllers();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpClient<ITranslationService, TranslationService>();
builder.Services.AddScoped<ITranslationEvaluationService, TranslationEvaluationService>();
builder.Services.AddScoped<ITranslationManagementService, TranslationManagementService>();
builder.Services.AddScoped<ITranslationAnalysisService, TranslationAnalysisService>();
builder.Services.AddScoped<ITranslatorService, TranslatorService>();
builder.Services.AddScoped<IUserStatisticsService, UserStatisticsService>();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
            ?? throw new InvalidOperationException("Missing JWT_SECRET environment variable");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });


builder.Services.AddAuthorization();

var app = builder.Build();

app.UseRouting();
app.UseCors("AllowAll");

app.UseAuthentication(); // ez fontos, legyen az UseAuthorization előtt
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();

// Ez kell, hogy működjön a [ApiController]-es routing
app.MapControllers();

app.Run();

public partial class Program { }