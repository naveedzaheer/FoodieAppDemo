using FoodieApp.BlazorUI.Models;
using System.Net.Http.Json;

namespace FoodieApp.BlazorUI.Services;

public class RestaurantService : IRestaurantService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RestaurantService> _logger;

    public RestaurantService(HttpClient httpClient, ILogger<RestaurantService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<RestaurantDto>> GetAllAsync(string tenantId = "default")
    {
        _logger.LogInformation("Fetching all restaurants for tenant {TenantId}", tenantId);
        try
        {
            var restaurants = await _httpClient.GetFromJsonAsync<List<RestaurantDto>>($"api/restaurants?tenantId={tenantId}");
            return restaurants ?? new List<RestaurantDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching restaurants for tenant {TenantId}", tenantId);
            return new List<RestaurantDto>();
        }
    }

    public async Task<RestaurantDto?> GetByIdAsync(string id, string tenantId = "default")
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<RestaurantDto>($"api/restaurants/{id}?tenantId={tenantId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching restaurant {Id}", id);
            return null;
        }
    }

    public async Task<RestaurantDto> CreateAsync(CreateRestaurantDto dto, string tenantId = "default")
    {
        var response = await _httpClient.PostAsJsonAsync($"api/restaurants?tenantId={tenantId}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RestaurantDto>() 
            ?? throw new InvalidOperationException("Failed to create restaurant");
    }

    public async Task UpdateAsync(string id, UpdateRestaurantDto dto, string tenantId = "default")
    {
        var response = await _httpClient.PutAsJsonAsync($"api/restaurants/{id}?tenantId={tenantId}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string id, string tenantId = "default")
    {
        var response = await _httpClient.DeleteAsync($"api/restaurants/{id}?tenantId={tenantId}");
        response.EnsureSuccessStatusCode();
    }
}
