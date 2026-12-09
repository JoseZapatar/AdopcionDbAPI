using AdopcionDbAPI.Context;
using AdopcionDbAPI.Middleware;
using AdopcionDbAPI.Services.Email;
using AdopcionDbAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// DATABASE
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

if (args.Contains("--migrate-images-to-webp=true", StringComparer.OrdinalIgnoreCase))
{
    var migrationApp = builder.Build();
    await using var scope = migrationApp.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
    if (!appliedMigrations.Contains(
        "20261209011437_TrackImageWebpConversion",
        StringComparer.Ordinal))
    {
        await context.Database.MigrateAsync("20261209000050_SeedInitialLookupData");
    }
    else
    {
        await context.Database.MigrateAsync();
    }

    var converted = await ImageWebpMigration.RunAsync(context);
    await context.Database.MigrateAsync();
    Console.WriteLine(
        $"WebP migration completed: {converted.PetImagesConverted} pet images and " +
        $"{converted.IdentificationImagesConverted} identification images converted.");
    foreach (var skippedRecord in converted.SkippedRecords)
        Console.Error.WriteLine($"Skipped {skippedRecord}");
    return;
}

// CONTROLLERS
builder.Services.AddControllers();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactCors", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "http://127.0.0.1:5173",
                "http://127.0.0.1:5174"
            )
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// JWT
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new Exception("JWT Key is missing in appsettings.json");
}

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
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// SWAGGER
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("X-API-KEY", new OpenApiSecurityScheme
    {
        Description = "API Key requerida. Header: X-API-KEY",
        Name = "X-API-KEY",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Pegá solo el token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("X-API-KEY", document)] = new List<string>(),
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionMiddleware>();

app.UseRouting();

app.UseCors("ReactCors");

app.UseMiddleware<ApiKeyMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
