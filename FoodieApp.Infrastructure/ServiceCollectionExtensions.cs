using FoodieApp.Application.Interfaces;
using FoodieApp.Infrastructure.Configuration;
using FoodieApp.Infrastructure.Data;
using FoodieApp.Infrastructure.Repositories;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FoodieApp.Infrastructure;

/// <summary>
/// Extension methods for configuring Infrastructure services in the DI container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Infrastructure services including Cosmos DB client and repositories.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Bind Cosmos DB settings
        services.Configure<CosmosDbSettings>(configuration.GetSection("CosmosDb"));

        // Register CosmosClient as singleton
        services.AddSingleton<CosmosClient>(serviceProvider =>
        {
            var settings = configuration.GetSection("CosmosDb").Get<CosmosDbSettings>();

            if (settings == null)
                throw new InvalidOperationException("CosmosDb configuration section is missing");

            var clientOptions = new CosmosClientOptions
            {
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                },
                ConnectionMode = ConnectionMode.Direct,
                RequestTimeout = TimeSpan.FromSeconds(30)
            };

            return new CosmosClient(settings.EndpointUri, settings.PrimaryKey, clientOptions);
        });

        // Register repositories as scoped
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();

        // Register data seeder
        services.AddScoped<DataSeeder>();

        return services;
    }

    /// <summary>
    /// Initializes the Cosmos DB database and containers if they don't exist.
    /// </summary>
    public static async Task InitializeCosmosDbAsync(this IServiceProvider serviceProvider)
    {
        var cosmosClient = serviceProvider.GetRequiredService<CosmosClient>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var settings = configuration.GetSection("CosmosDb").Get<CosmosDbSettings>();

        if (settings == null)
            throw new InvalidOperationException("CosmosDb configuration section is missing");

        // Create database if it doesn't exist
        var databaseResponse = await cosmosClient.CreateDatabaseIfNotExistsAsync(
            settings.DatabaseName,
            throughput: 400); // Minimum for local emulator

        var database = databaseResponse.Database;

        // Create Restaurants container with /tenantId partition key
        await database.CreateContainerIfNotExistsAsync(
            settings.RestaurantsContainer,
            partitionKeyPath: "/tenantId",
            throughput: 400);
    }
}
