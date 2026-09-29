using FoodieApp.BlazorUI.Models;

namespace FoodieApp.BlazorUI.Services;

public interface IRestaurantService
{
    Task<List<RestaurantDto>> GetAllAsync(string tenantId = "default");
    Task<RestaurantDto?> GetByIdAsync(string id, string tenantId = "default");
    Task<RestaurantDto> CreateAsync(CreateRestaurantDto dto, string tenantId = "default");
    Task UpdateAsync(string id, UpdateRestaurantDto dto, string tenantId = "default");
    Task DeleteAsync(string id, string tenantId = "default");
}
