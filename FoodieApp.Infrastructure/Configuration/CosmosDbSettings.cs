namespace FoodieApp.Infrastructure.Configuration;

/// <summary>
/// Configuration settings for Azure Cosmos DB.
/// </summary>
public class CosmosDbSettings
{
    /// <summary>
    /// Cosmos DB endpoint URI.
    /// </summary>
    public string EndpointUri { get; set; } = string.Empty;

    /// <summary>
    /// Cosmos DB primary key for authentication.
    /// </summary>
    public string PrimaryKey { get; set; } = string.Empty;

    /// <summary>
    /// Database name.
    /// </summary>
    public string DatabaseName { get; set; } = string.Empty;

    /// <summary>
    /// Container name for restaurants.
    /// </summary>
    public string RestaurantsContainer { get; set; } = string.Empty;

    /// <summary>
    /// Container name for reviews.
    /// </summary>
    public string ReviewsContainer { get; set; } = string.Empty;
}
