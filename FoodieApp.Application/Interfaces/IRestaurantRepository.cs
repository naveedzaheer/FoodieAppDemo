using FoodieApp.Domain.Entities;

namespace FoodieApp.Application.Interfaces;

/// <summary>
/// Repository interface for Restaurant entity operations.
/// </summary>
public interface IRestaurantRepository
{
    /// <summary>
    /// Retrieves all restaurants.
    /// </summary>
    Task<IEnumerable<Restaurant>> GetAllAsync(string tenantId = "default", bool includeDeleted = false);

    /// <summary>
    /// Retrieves a restaurant by its ID.
    /// </summary>
    Task<Restaurant?> GetByIdAsync(string id, string tenantId = "default");

    /// <summary>
    /// Creates a new restaurant.
    /// </summary>
    Task<Restaurant> CreateAsync(Restaurant restaurant);

    /// <summary>
    /// Updates an existing restaurant.
    /// </summary>
    Task<Restaurant> UpdateAsync(Restaurant restaurant);

    /// <summary>
    /// Deletes a restaurant by its ID.
    /// </summary>
    Task<bool> DeleteAsync(string id, string tenantId = "default");
}
