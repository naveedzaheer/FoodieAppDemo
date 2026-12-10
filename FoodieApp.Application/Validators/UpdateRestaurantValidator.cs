using FluentValidation;
using FoodieApp.Application.DTOs;

namespace FoodieApp.Application.Validators;

/// <summary>
/// Validator for UpdateRestaurantDto.
/// </summary>
public class UpdateRestaurantValidator : AbstractValidator<UpdateRestaurantDto>
{
    public UpdateRestaurantValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Restaurant name is required")
            .MaximumLength(200).WithMessage("Restaurant name cannot exceed 200 characters");

        RuleFor(x => x.Cuisine)
            .NotEmpty().WithMessage("Cuisine type is required")
            .MaximumLength(100).WithMessage("Cuisine type cannot exceed 100 characters");

        RuleFor(x => x.StreetAddress)
            .NotEmpty().WithMessage("Street address is required")
            .MaximumLength(300).WithMessage("Street address cannot exceed 300 characters");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("State is required")
            .MaximumLength(100).WithMessage("State cannot exceed 100 characters");

        RuleFor(x => x.ZipCode)
            .NotEmpty().WithMessage("Zip code is required")
            .MaximumLength(20).WithMessage("Zip code cannot exceed 20 characters");

        RuleFor(x => x.Website)
            .Must(BeAValidUrl).When(x => !string.IsNullOrEmpty(x.Website))
            .WithMessage("Website must be a valid URL");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(30).WithMessage("Phone number cannot exceed 30 characters")
            .Matches(@"^[0-9\-\+\(\)\s\.]*$").When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
            .WithMessage("Phone number contains invalid characters");
    }

    private bool BeAValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}
