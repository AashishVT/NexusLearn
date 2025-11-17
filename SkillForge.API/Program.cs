using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SkillForge.Infrastructure.Data.Contexts;
using SkillForge.Infrastructure.Repositories;
using SkillForge.Infrastructure.Security;
using SkillForge.Infrastructure.Data;
using SkillForge.Domain.Repositories;
using SkillForge.API.Services;
using Serilog;
using Serilog.Events;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for logging
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/skillforge-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();

builder.Host.UseSerilog();

try
{
    // Services
    builder.Services.AddControllers();
    builder.Services.AddSwaggerGen();

    // Get secrets from environment variables or configuration
    var jwtSecret = builder.Configuration["Jwt:Secret"]
        ?? Environment.GetEnvironmentVariable("SKILLFORGE_JWT_SECRET")
        ?? (builder.Environment.IsDevelopment() ? "dev_secret_change_me_in_prod" : throw new InvalidOperationException("JWT secret not configured"));

    var hmacKey = builder.Configuration["HMAC:Key"]
        ?? Environment.GetEnvironmentVariable("SKILLFORGE_HMAC_KEY")
        ?? (builder.Environment.IsDevelopment() ? jwtSecret : throw new InvalidOperationException("HMAC key not configured"));

    // Configure EF Core DbContext (InMemory for dev)
    builder.Services.AddDbContext<SkillForgeDbContext>(options =>
        options.UseInMemoryDatabase("SkillForgeDev"));

    // Redis Cache (optional)
    var redisConnection = builder.Configuration["Redis:Connection"]
        ?? Environment.GetEnvironmentVariable("SKILLFORGE_REDIS_CONNECTION")
        ?? "localhost:6379";

    try
    {
        var redis = ConnectionMultiplexer.Connect(redisConnection);
        builder.Services.AddSingleton(redis);
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Could not connect to Redis. Proceeding without caching.");
    }

    // DI for repositories and services
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<SkillForge.Application.Services.IPasswordHasher, SkillForge.Infrastructure.Security.BCryptPasswordHasher>();
    builder.Services.AddScoped<ITokenRepository, TokenRepository>();
    builder.Services.AddScoped<SkillForge.Domain.Repositories.ISkillRepository, SkillRepository>();
    builder.Services.AddScoped<SkillForge.Domain.Repositories.ILearningPathRepository, LearningPathRepository>();
    builder.Services.AddScoped<SkillForge.Domain.Repositories.IAssessmentRepository, AssessmentRepository>();
    builder.Services.AddScoped<SkillForge.Domain.Repositories.ICognitiveProfileRepository, CognitiveProfileRepository>();
    builder.Services.AddScoped<SkillForge.Domain.Repositories.IUserSkillRepository, UserSkillRepository>();
    builder.Services.AddScoped<SkillForge.Infrastructure.Security.ITokenHashService>(sp => new SkillForge.Infrastructure.Security.TokenHashService(hmacKey));

    // Seeder
    builder.Services.AddScoped<SkillForgeSeeder>();

    // JWT options
    var jwtOpts = new JwtOptions
    {
        Secret = jwtSecret,
        Issuer = "SkillForge",
        Audience = "SkillForgeClient",
        ExpiresMinutes = 60
    };
    builder.Services.AddSingleton(jwtOpts);
    builder.Services.AddSingleton<JwtService>();

    // MediatR for CQRS
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
        typeof(SkillForge.Application.Commands.CreateUserCommand).Assembly));

    // AutoMapper
    builder.Services.AddAutoMapper(typeof(SkillForge.Application.Mappers.AutoMapperProfile).Assembly);

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        // Run seeder in development
        try
        {
            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<SkillForgeSeeder>();
                await seeder.SeedAsync();
                Log.Information("Database seeding completed");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Database seeding failed. Continuing with empty database.");
        }
    }

    app.MapControllers();
    app.MapGet("/health", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }));

    Log.Information("Starting SkillForge API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
