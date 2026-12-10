using FluentValidation;
using FluentValidation.AspNetCore;
using FoodieApp.Api.Middleware;
using FoodieApp.Application.Validators;
using FoodieApp.Infrastructure;
using Microsoft.AspNetCore.StaticFiles;
using System.Diagnostics;

Trace.Listeners.Add(new ConsoleTraceListener());
Trace.AutoFlush = true;

AppDomain.CurrentDomain.UnhandledException += (_, e) =>
{
    Console.Error.WriteLine("[Fatal] Unhandled exception detected.");
    if (e.ExceptionObject is Exception ex)
    {
        Console.Error.WriteLine(ex.ToString());
    }
};

TaskScheduler.UnobservedTaskException += (_, e) =>
{
    Console.Error.WriteLine("[Fatal] Unobserved task exception detected.");
    Console.Error.WriteLine(e.Exception.ToString());
};

try
{
var builder = WebApplication.CreateBuilder(args);
Trace.WriteLine("[Startup] WebApplicationBuilder created.");

// Add services to the container
builder.Services.AddControllers();
Trace.WriteLine("[Startup] Controllers added.");

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
Trace.WriteLine("[Startup] FluentValidation auto-validation added.");
builder.Services.AddValidatorsFromAssemblyContaining<CreateRestaurantValidator>();
Trace.WriteLine("[Startup] Validators registered from application assembly.");

// Add Infrastructure services (Cosmos DB, Repositories)
builder.Services.AddInfrastructure(builder.Configuration);
Trace.WriteLine("[Startup] Infrastructure services registered.");

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
Trace.WriteLine("[Startup] Endpoints API explorer added.");
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "FoodieApp API",
        Version = "v1",
        Description = "API for managing restaurants and reviews using Azure Cosmos DB"
    });
    Trace.WriteLine("[Startup] Swagger document configured.");

    // Include XML comments for better API documentation
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    Trace.WriteLine($"[Startup] Swagger XML file name resolved: {xmlFile}");
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    Trace.WriteLine($"[Startup] Swagger XML file path resolved: {xmlPath}");
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
        Trace.WriteLine("[Startup] Swagger XML comments included.");
    }
    else
    {
        Trace.WriteLine("[Startup] Swagger XML comments file not found.");
    }
});
Trace.WriteLine("[Startup] Swagger generation configured.");

// Add CORS
builder.Services.AddCors(options =>
{
    Trace.WriteLine("[Startup] Configuring default CORS policy.");
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
        Trace.WriteLine("[Startup] Default CORS policy set to allow any origin/method/header.");
    });
});
Trace.WriteLine("[Startup] CORS services configured.");

// Configure logging
builder.Logging.ClearProviders();
Trace.WriteLine("[Startup] Logging providers cleared.");
builder.Logging.AddConsole();
Trace.WriteLine("[Startup] Console logging provider added.");
builder.Logging.AddDebug();
Trace.WriteLine("[Startup] Debug logging provider added.");

var app = builder.Build();
Trace.WriteLine("[Startup] WebApplication built.");

// Initialize Cosmos DB (create database and containers if they don't exist)
using (var scope = app.Services.CreateScope())
{
    Trace.WriteLine("[Startup] Service scope created for initialization.");
    var serviceProvider = scope.ServiceProvider;
    Trace.WriteLine("[Startup] Scoped service provider resolved.");
    await serviceProvider.InitializeCosmosDbAsync();
    Trace.WriteLine("[Startup] Cosmos DB initialization completed.");

    // Seed sample data in Development environment only
    if (app.Environment.IsDevelopment())
    {
        Trace.WriteLine("[Startup] Development environment detected. Starting data seed.");
        var dataSeeder = serviceProvider.GetRequiredService<FoodieApp.Infrastructure.Data.DataSeeder>();
        Trace.WriteLine("[Startup] DataSeeder resolved from DI.");
        await dataSeeder.SeedAsync();
        Trace.WriteLine("[Startup] Data seeding completed.");
    }
    else
    {
        Trace.WriteLine("[Startup] Non-development environment detected. Data seeding skipped.");
    }
}
Trace.WriteLine("[Startup] Initialization scope disposed.");

// Configure the HTTP request pipeline
app.UseExceptionHandling(); // Global exception handling middleware
Trace.WriteLine("[Pipeline] Exception handling middleware configured.");

app.UseSwagger();
Trace.WriteLine("[Pipeline] Swagger middleware configured.");
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "FoodieApp API v1");
    Trace.WriteLine("[Pipeline] Swagger endpoint configured.");
    options.RoutePrefix = "swagger"; // Serve Swagger UI at /swagger
    Trace.WriteLine("[Pipeline] Swagger UI route prefix configured to /swagger.");
});
Trace.WriteLine("[Pipeline] Swagger UI middleware configured.");

app.UseForwardedHeaders();
Trace.WriteLine("[Pipeline] Forwarded headers middleware configured.");
app.UseHttpsRedirection();
Trace.WriteLine("[Pipeline] HTTPS redirection middleware configured.");
var contentTypeProvider = new FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".dat"] = "application/octet-stream";
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypeProvider
});
Trace.WriteLine("[Pipeline] Static files middleware configured with .dat mapping.");

app.UseCors();
Trace.WriteLine("[Pipeline] CORS middleware configured.");

app.UseAuthorization();
Trace.WriteLine("[Pipeline] Authorization middleware configured.");

app.MapControllers();
Trace.WriteLine("[Pipeline] Controller endpoints mapped.");
app.MapFallbackToFile("index.html");
Trace.WriteLine("[Pipeline] Fallback endpoint mapped to index.html.");

app.Run();
Trace.WriteLine("[Startup] Application run completed.");
}
catch (Exception ex)
{
    Console.Error.WriteLine("[Fatal] Application startup failed.");
    Console.Error.WriteLine(ex.ToString());
    throw;
}

// Make Program class accessible for integration testing
public partial class Program { }

