using Microsoft.AspNetCore.Hosting.Server.Features;
using Serilog;
using SmartExpenseTracker.API.Extensions;
using SmartExpenseTracker.API.Middleware;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("🚀 [STARTUP] Starting Smart Expense Tracker API...");

try
{
    var builder = WebApplication.CreateBuilder(args);
    
    // Explicitly configure URLs from configuration
    var urls = builder.Configuration["ASPNETCORE_URLS"] ?? "http://localhost:5192";
    builder.WebHost.UseUrls(urls);
    Log.Information("✅ [STARTUP] WebApplicationBuilder created - URLs configured: {Urls}", urls);

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .WriteTo.Console()
            .WriteTo.File(
                path: "logs/expense-tracker-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7)
            .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Information);
    });

    Log.Information("✅ [STARTUP] Serilog configured");

    builder.Services.AddControllers();
    Log.Information("✅ [STARTUP] Controllers added");

    builder.Services.AddEndpointsApiExplorer();
    Log.Information("✅ [STARTUP] API Explorer added");

    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new()
        {
            Title = "Smart Expense Tracker API",
            Version = "v1",
            Description = "Track expenses and subscriptions"
        });
    });
    Log.Information("✅ [STARTUP] Swagger configured");

    // Get logger for service configuration
    var loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog());
    var configLogger = loggerFactory.CreateLogger<IServiceCollection>();

    Log.Information("📍 [STARTUP] About to register Application services...");
    builder.Services.AddApplicationServices(configLogger);
    Log.Information("✅ [STARTUP] Application services registered");

    Log.Information("📍 [STARTUP] About to register Infrastructure services...");
    builder.Services.AddInfrastructureServices(builder.Configuration, configLogger);
    Log.Information("✅ [STARTUP] Infrastructure services registered");

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            var allowedOrigins = builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>() ?? Array.Empty<string>();

            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
    });
    Log.Information("✅ [STARTUP] CORS configured");

    builder.Services.AddHealthChecks();
    Log.Information("✅ [STARTUP] Health checks configured");

    Log.Information("📍 [STARTUP] About to build application...");
    var app = builder.Build();
    Log.Information("✅ [STARTUP] Application built");
    
    // Log server URLs after app build
    Log.Information("🌐 [STARTUP] Server will listen on: http://localhost:5192 and https://localhost:7273");

    app.UseMiddleware<ExceptionHandlingMiddleware>();
    Log.Information("✅ [STARTUP] Exception handling middleware registered");

    if (app.Environment.IsDevelopment())
    {
        Log.Information("🔧 [STARTUP] Development environment detected");
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Smart Expense Tracker v1");
            c.RoutePrefix = string.Empty;
        });
        Log.Information("✅ [STARTUP] Swagger UI enabled");
    }

    app.UseSerilogRequestLogging();
    Log.Information("✅ [STARTUP] Serilog request logging enabled");

    app.UseCors("AllowFrontend");
    Log.Information("✅ [STARTUP] CORS middleware enabled");

    app.UseHttpsRedirection();
    Log.Information("✅ [STARTUP] HTTPS redirection enabled");

    app.UseAuthorization();
    Log.Information("✅ [STARTUP] Authorization middleware enabled");

    app.MapControllers();
    Log.Information("✅ [STARTUP] Controllers mapped");

    app.MapHealthChecks("/health");
    Log.Information("✅ [STARTUP] Health check endpoint mapped");

    Log.Information("📍 [STARTUP] About to call app.Run()...");
    app.Run();
    Log.Information("✅ [STARTUP] Application terminated normally");
}
catch (Exception ex)
{
    Log.Fatal(ex, "❌ [STARTUP] API failed to start. Error: {Message}", ex.Message);
    Environment.Exit(1);
}
finally
{
    Log.CloseAndFlush();
}
