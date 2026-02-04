using Serilog;
using StatsApi;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for structured JSON logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new Serilog.Formatting.Compact.CompactJsonFormatter())
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "StatsApi")
    .Enrich.WithProperty("Version", AppMetadata.Version)
    .Enrich.WithProperty("GitSha", AppMetadata.GitSha)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IStatsService, StatsService>();

var app = builder.Build();

// Enable Swagger in all environments for demo purposes
app.UseSwagger();
app.UseSwaggerUI();

// Health endpoints
app.MapGet("/healthz", () =>
{
    Log.Information("Health check called");
    return Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
})
.WithName("HealthCheck");

app.MapGet("/readyz", (IStatsService statsService) =>
{
    Log.Information("Readiness check called");
    var isReady = statsService.IsReady();
    
    if (isReady)
    {
        return Results.Ok(new { status = "ready", timestamp = DateTime.UtcNow });
    }
    
    return Results.StatusCode(503);
})
.WithName("ReadinessCheck");

// Stats endpoint
app.MapGet("/stats", (IStatsService statsService) =>
{
    Log.Information("Stats endpoint called");
    
    var stats = statsService.GetStatistics();
    
    return Results.Ok(new
    {
        metadata = new
        {
            version = AppMetadata.Version,
            gitSha = AppMetadata.GitSha,
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"
        },
        statistics = stats
    });
})
.WithName("GetStats");

app.Run();
