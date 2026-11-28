using AstroBase.API.Data;
using AstroBase.API.Interfaces;
using AstroBase.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers with JSON options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
            {
                var host = new Uri(origin).Host;
                return host == "localhost" || host == "127.0.0.1";
            })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .WithExposedHeaders("X-Learner-Id")
            .AllowCredentials();
    });
});

// Register EF Core with PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
    )
);

// Register application services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ILearnerContext, LearnerContext>();
builder.Services.AddScoped<ITrainingService, TrainingService>();
builder.Services.AddScoped<IEvaService, EvaService>();
builder.Services.AddScoped<IEmergencyService, EmergencyService>();
builder.Services.AddScoped<IPlanetaryService, PlanetaryService>();
builder.Services.AddScoped<IMissionPlanningService, MissionPlanningService>();
builder.Services.AddScoped<ISpaceScienceService, SpaceScienceService>();
builder.Services.AddScoped<ICrmService, CrmService>();
builder.Services.AddScoped<IObservatoryService, ObservatoryService>();

var app = builder.Build();

// Enable CORS
app.UseCors("AllowFrontend");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global Exception Handler / Friendly Error responses
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Unhandled exception processing request {Path}", context.Request.Path);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new
        {
            status = "Error",
            message = "An unexpected mission control telemetry error occurred.",
            detail = app.Environment.IsDevelopment() ? ex.Message : null
        });
    }
});

app.UseAuthorization();

app.MapControllers();

// Apply idempotent seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        logger.LogInformation("Verifying and seeding AstroBase training modules into Supabase PostgreSQL...");
        await DbInitializer.SeedAsync(dbContext);
        logger.LogInformation("AstroBase database verified and seeded successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to connect or seed Supabase PostgreSQL database on startup.");
    }
}

app.Run();
