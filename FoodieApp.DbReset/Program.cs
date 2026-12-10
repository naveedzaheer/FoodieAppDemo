using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;

namespace FoodieApp.DbReset;

/// <summary>
/// Utility program to reset the Cosmos DB database.
/// Usage: dotnet run --project FoodieApp.DbReset
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var endpointUri = configuration["CosmosDb:EndpointUri"];
        var primaryKey = configuration["CosmosDb:PrimaryKey"];
        var databaseName = configuration["CosmosDb:DatabaseName"];

        if (string.IsNullOrWhiteSpace(endpointUri)
            || string.IsNullOrWhiteSpace(primaryKey)
            || string.IsNullOrWhiteSpace(databaseName))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Missing CosmosDb configuration. Ensure EndpointUri, PrimaryKey, and DatabaseName are set in appsettings.json or environment variables.");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("🔧 FoodieApp Cosmos DB Reset Utility");
        Console.ResetColor();
        Console.WriteLine();

        try
        {
            // Create Cosmos client
            var cosmosClient = new CosmosClient(endpointUri, primaryKey, new CosmosClientOptions
            {
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                },
                HttpClientFactory = () =>
                {
                    // Ignore SSL certificate validation for local emulator
                    HttpMessageHandler httpMessageHandler = new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                    };
                    return new HttpClient(httpMessageHandler);
                }
            });

            Console.WriteLine($"📋 Connecting to: {endpointUri}");
            Console.WriteLine($"📋 Database: {databaseName}");
            Console.WriteLine();

            // Try to get the database
            var database = cosmosClient.GetDatabase(databaseName);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("⚠️  This will DELETE the entire database and all its data. Continue? (y/N): ");
            Console.ResetColor();

            var response = Console.ReadLine()?.Trim().ToLower();

            if (response != "y" && response != "yes")
            {
                Console.WriteLine();
                Console.WriteLine("❌ Operation cancelled.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("🗑️  Deleting database...");

            // Delete the database
            await database.DeleteAsync();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✅ Database deleted successfully!");
            Console.ResetColor();
            Console.WriteLine();

            Console.WriteLine("Next steps:");
            Console.WriteLine("1. Start FoodieApp.Api (F5 in Visual Studio)");
            Console.WriteLine("2. Database will be recreated with:");
            Console.WriteLine("   ✓ Restaurants container only (no Reviews)");
            Console.WriteLine("   ✓ Sample restaurants with FeedbackText");
            Console.WriteLine();
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"ℹ️  Database '{databaseName}' does not exist (already deleted or never created)");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("✅ No action needed. Just start FoodieApp.Api to create fresh database.");
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Error: {ex.Message}");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Alternative: Use Cosmos DB Emulator Data Explorer:");
            Console.WriteLine($"{endpointUri.TrimEnd('/')}/_explorer/index.html");
            Console.WriteLine();
        }
    }
}
