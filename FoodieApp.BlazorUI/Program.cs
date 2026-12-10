using FoodieApp.BlazorUI;
using FoodieApp.BlazorUI.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient for API communication
var apiBaseUrl = builder.Configuration["ApiBaseUrl"];
var hostBaseAddress = new Uri(builder.HostEnvironment.BaseAddress);

var baseAddress = hostBaseAddress;
if (!string.IsNullOrWhiteSpace(apiBaseUrl)
    && Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var configuredApiBaseUri))
{
    var isDeployedHost = !hostBaseAddress.IsLoopback;
    var pointsToLocalhostApi = configuredApiBaseUri.IsLoopback;

    baseAddress = isDeployedHost && pointsToLocalhostApi
        ? hostBaseAddress
        : configuredApiBaseUri;
}

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = baseAddress
});

// Register application services
builder.Services.AddScoped<IRestaurantService, RestaurantService>();

await builder.Build().RunAsync();
