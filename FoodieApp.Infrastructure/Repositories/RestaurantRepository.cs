using FoodieApp.Application.Interfaces;
using FoodieApp.Domain.Entities;
using FoodieApp.Infrastructure.Configuration;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FoodieApp.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Restaurant entity using Cosmos DB.
/// </summary>
public class RestaurantRepository : IRestaurantRepository
{
    private readonly Container _container;
    private readonly ILogger<RestaurantRepository> _logger;

    public RestaurantRepository(
        CosmosClient cosmosClient,
        IOptions<CosmosDbSettings> settings,
        ILogger<RestaurantRepository> logger)
    {
        var cosmosSettings = settings.Value;
        _container = cosmosClient.GetContainer(cosmosSettings.DatabaseName, cosmosSettings.RestaurantsContainer);
        _logger = logger;
    }

    public async Task<IEnumerable<Restaurant>> GetAllAsync(string tenantId = "default", bool includeDeleted = false)
    {
        try
        {
            var queryText = includeDeleted
                ? "SELECT * FROM c WHERE c.tenantId = @tenantId"
                : "SELECT * FROM c WHERE c.tenantId = @tenantId AND (NOT IS_DEFINED(c.isDeleted) OR c.isDeleted = false)";

            var query = new QueryDefinition(queryText)
                .WithParameter("@tenantId", tenantId);

            var iterator = _container.GetItemQueryIterator<Restaurant>(query);
            var results = new List<Restaurant>();

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                results.AddRange(response);
            }

            _logger.LogInformation("Retrieved {Count} restaurants for tenant {TenantId}", results.Count, tenantId);
            return results;
        }
        catch (CosmosException ex)
        {
            _logger.LogError(ex, "Error retrieving restaurants for tenant {TenantId}", tenantId);
            throw;
        }
    }

    public async Task<Restaurant?> GetByIdAsync(string id, string tenantId = "default")
    {
        try
        {
            var response = await _container.ReadItemAsync<Restaurant>(id, new PartitionKey(tenantId));
            if (response.Resource.IsDeleted)
            {
                _logger.LogInformation("Restaurant {Id} is soft-deleted for tenant {TenantId}", id, tenantId);
                return null;
            }

            _logger.LogInformation("Retrieved restaurant {Id} for tenant {TenantId}", id, tenantId);
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogWarning("Restaurant {Id} not found for tenant {TenantId}", id, tenantId);
            return null;
        }
        catch (CosmosException ex)
        {
            _logger.LogError(ex, "Error retrieving restaurant {Id} for tenant {TenantId}", id, tenantId);
            throw;
        }
    }

    public async Task<Restaurant> CreateAsync(Restaurant restaurant)
    {
        try
        {
            restaurant.CreatedUtc = DateTime.UtcNow;
            restaurant.UpdatedUtc = DateTime.UtcNow;
            restaurant.IsDeleted = false;

            var response = await _container.CreateItemAsync(restaurant, new PartitionKey(restaurant.TenantId));
            _logger.LogInformation("Created restaurant {Id} for tenant {TenantId}. RU consumed: {RU}",
                restaurant.Id, restaurant.TenantId, response.RequestCharge);

            return response.Resource;
        }
        catch (CosmosException ex)
        {
            _logger.LogError(ex, "Error creating restaurant {Id} for tenant {TenantId}", restaurant.Id, restaurant.TenantId);
            throw;
        }
    }

    public async Task<Restaurant> UpdateAsync(Restaurant restaurant)
    {
        try
        {
            restaurant.UpdatedUtc = DateTime.UtcNow;

            var response = await _container.ReplaceItemAsync(
                restaurant,
                restaurant.Id,
                new PartitionKey(restaurant.TenantId));

            _logger.LogInformation("Updated restaurant {Id} for tenant {TenantId}. RU consumed: {RU}",
                restaurant.Id, restaurant.TenantId, response.RequestCharge);

            return response.Resource;
        }
        catch (CosmosException ex)
        {
            _logger.LogError(ex, "Error updating restaurant {Id} for tenant {TenantId}", restaurant.Id, restaurant.TenantId);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string id, string tenantId = "default")
    {
        try
        {
            var response = await _container.ReadItemAsync<Restaurant>(id, new PartitionKey(tenantId));
            var restaurant = response.Resource;

            restaurant.IsDeleted = true;
            restaurant.UpdatedUtc = DateTime.UtcNow;

            await _container.ReplaceItemAsync(restaurant, restaurant.Id, new PartitionKey(restaurant.TenantId));

            _logger.LogInformation("Soft-deleted restaurant {Id} for tenant {TenantId}", id, tenantId);
            return true;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogWarning("Restaurant {Id} not found for deletion for tenant {TenantId}", id, tenantId);
            return false;
        }
        catch (CosmosException ex)
        {
            _logger.LogError(ex, "Error deleting restaurant {Id} for tenant {TenantId}", id, tenantId);
            throw;
        }
    }
}
