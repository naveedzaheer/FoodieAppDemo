using FoodieApp.Application.DTOs;
using FoodieApp.Application.Interfaces;
using FoodieApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FoodieApp.Api.Controllers;

/// <summary>
/// API controller for managing restaurants.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantRepository _repository;
    private readonly ILogger<RestaurantsController> _logger;

    public RestaurantsController(
        IRestaurantRepository repository,
        ILogger<RestaurantsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Gets all restaurants.
    /// </summary>
    /// <param name="tenantId">Optional tenant ID (defaults to "default")</param>
    /// <returns>List of restaurants</returns>
    /// <response code="200">Returns the list of restaurants</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAll([FromQuery] string tenantId = "default")
    {
        _logger.LogInformation("Retrieving all restaurants for tenant {TenantId}", tenantId);

        var restaurants = await _repository.GetAllAsync(tenantId);
        var dtos = restaurants.Select(MapToDto);

        return Ok(dtos);
    }

    /// <summary>
    /// Gets a specific restaurant by ID.
    /// </summary>
    /// <param name="id">Restaurant ID</param>
    /// <param name="tenantId">Optional tenant ID (defaults to "default")</param>
    /// <returns>Restaurant details</returns>
    /// <response code="200">Returns the restaurant</response>
    /// <response code="404">Restaurant not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetById(string id, [FromQuery] string tenantId = "default")
    {
        _logger.LogInformation("Retrieving restaurant {Id} for tenant {TenantId}", id, tenantId);

        var restaurant = await _repository.GetByIdAsync(id, tenantId);

        if (restaurant == null)
        {
            _logger.LogWarning("Restaurant {Id} not found for tenant {TenantId}", id, tenantId);
            return NotFound(new { message = $"Restaurant with ID {id} not found" });
        }

        return Ok(MapToDto(restaurant));
    }

    /// <summary>
    /// Creates a new restaurant.
    /// </summary>
    /// <param name="dto">Restaurant creation details</param>
    /// <param name="tenantId">Optional tenant ID (defaults to "default")</param>
    /// <returns>Created restaurant</returns>
    /// <response code="201">Restaurant created successfully</response>
    /// <response code="400">Invalid request data</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RestaurantDto>> Create(
        [FromBody] CreateRestaurantDto dto,
        [FromQuery] string tenantId = "default")
    {
        _logger.LogInformation("Creating new restaurant {Name} for tenant {TenantId}", dto.Name, tenantId);

        var restaurant = new Restaurant
        {
            TenantId = tenantId,
            Name = dto.Name,
            Cuisine = dto.Cuisine,
            StreetAddress = dto.StreetAddress,
            City = dto.City,
            State = dto.State,
            ZipCode = dto.ZipCode,
            Website = dto.Website,
            FeedbackText = dto.FeedbackText
        };

        var created = await _repository.CreateAsync(restaurant);
        var resultDto = MapToDto(created);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id, tenantId = created.TenantId },
            resultDto);
    }

    /// <summary>
    /// Updates an existing restaurant.
    /// </summary>
    /// <param name="id">Restaurant ID</param>
    /// <param name="dto">Updated restaurant details</param>
    /// <param name="tenantId">Optional tenant ID (defaults to "default")</param>
    /// <returns>Updated restaurant</returns>
    /// <response code="200">Restaurant updated successfully</response>
    /// <response code="404">Restaurant not found</response>
    /// <response code="400">Invalid request data</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RestaurantDto>> Update(
        string id,
        [FromBody] UpdateRestaurantDto dto,
        [FromQuery] string tenantId = "default")
    {
        _logger.LogInformation("Updating restaurant {Id} for tenant {TenantId}", id, tenantId);

        var existing = await _repository.GetByIdAsync(id, tenantId);

        if (existing == null)
        {
            _logger.LogWarning("Restaurant {Id} not found for update for tenant {TenantId}", id, tenantId);
            return NotFound(new { message = $"Restaurant with ID {id} not found" });
        }

        existing.Name = dto.Name;
        existing.Cuisine = dto.Cuisine;
        existing.StreetAddress = dto.StreetAddress;
        existing.City = dto.City;
        existing.State = dto.State;
        existing.ZipCode = dto.ZipCode;
        existing.Website = dto.Website;
        existing.FeedbackText = dto.FeedbackText;

        var updated = await _repository.UpdateAsync(existing);

        return Ok(MapToDto(updated));
    }

    /// <summary>
    /// Deletes a restaurant.
    /// </summary>
    /// <param name="id">Restaurant ID</param>
    /// <param name="tenantId">Optional tenant ID (defaults to "default")</param>
    /// <returns>No content</returns>
    /// <response code="204">Restaurant deleted successfully</response>
    /// <response code="404">Restaurant not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, [FromQuery] string tenantId = "default")
    {
        _logger.LogInformation("Deleting restaurant {Id} for tenant {TenantId}", id, tenantId);

        var deleted = await _repository.DeleteAsync(id, tenantId);

        if (!deleted)
        {
            _logger.LogWarning("Restaurant {Id} not found for deletion for tenant {TenantId}", id, tenantId);
            return NotFound(new { message = $"Restaurant with ID {id} not found" });
        }

        return NoContent();
    }

    private static RestaurantDto MapToDto(Restaurant restaurant) => new()
    {
        Id = restaurant.Id,
        Name = restaurant.Name,
        Cuisine = restaurant.Cuisine,
        StreetAddress = restaurant.StreetAddress,
        City = restaurant.City,
        State = restaurant.State,
        ZipCode = restaurant.ZipCode,
        Website = restaurant.Website,
        FeedbackText = restaurant.FeedbackText,
        CreatedUtc = restaurant.CreatedUtc,
        UpdatedUtc = restaurant.UpdatedUtc
    };
}
