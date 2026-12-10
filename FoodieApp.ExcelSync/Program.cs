using ClosedXML.Excel;
using FoodieApp.Application.Interfaces;
using FoodieApp.Domain.Entities;
using FoodieApp.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddEnvironmentVariables();

var configuration = builder.Build();

var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(configuration);
services.AddLogging(logging =>
{
    logging.ClearProviders();
    logging.AddConsole();
});
services.AddInfrastructure(configuration);

var serviceProvider = services.BuildServiceProvider();
await serviceProvider.InitializeCosmosDbAsync();

var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("FoodieApp.ExcelSync");
var repository = serviceProvider.GetRequiredService<IRestaurantRepository>();

if (args.Length == 0)
{
    PrintUsage();
    return;
}

var command = args[0].ToLowerInvariant();

switch (command)
{
    case "import":
        await ImportAsync(args, repository, logger);
        break;
    case "export":
        await ExportAsync(args, repository, logger);
        break;
    case "template":
        GenerateTemplate(args, logger);
        break;
    default:
        logger.LogError("Unknown command '{Command}'", command);
        PrintUsage();
        break;
}

static async Task ImportAsync(string[] args, IRestaurantRepository repository, ILogger logger)
{
    var filePath = GetOption(args, "--file");
    if (string.IsNullOrWhiteSpace(filePath))
    {
        logger.LogError("Missing required --file option for import command.");
        PrintUsage();
        return;
    }

    var tenantId = GetOption(args, "--tenant") ?? "default";

    if (!File.Exists(filePath))
    {
        logger.LogError("Import file not found: {FilePath}", filePath);
        return;
    }

    if (!Path.GetExtension(filePath).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
    {
        logger.LogError("Only .xlsx files are supported for import.");
        return;
    }

    var result = new ImportResult();
    var importedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var existingRestaurants = (await repository.GetAllAsync(tenantId, includeDeleted: true))
        .ToDictionary(r => r.Id, StringComparer.OrdinalIgnoreCase);

    using var workbook = new XLWorkbook(filePath);
    var worksheet = workbook.Worksheets.FirstOrDefault();

    if (worksheet == null || worksheet.RangeUsed() == null)
    {
        logger.LogError("The Excel file is empty: {FilePath}", filePath);
        return;
    }

    var dataRows = worksheet.RangeUsed()!.RowsUsed().Skip(1);
    var headerMap = worksheet.Row(1)
        .CellsUsed()
        .Select(cell => new
        {
            Header = cell.GetString().Trim(),
            Column = cell.Address.ColumnNumber
        })
        .Where(x => !string.IsNullOrWhiteSpace(x.Header))
        .GroupBy(x => x.Header, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(g => g.Key, g => g.First().Column, StringComparer.OrdinalIgnoreCase);

    var feedbackFallbackColumn = ResolveColumn(headerMap, new[] { "PhoneNumber", "Phone", "Phone Number" }, -1) > 0 ? 10 : 9;

    foreach (var row in dataRows)
    {
        var name = ReadCell(row, headerMap, new[] { "Name" }, 2);
        if (string.IsNullOrWhiteSpace(name))
        {
            continue;
        }

        var id = ReadCell(row, headerMap, new[] { "Id" }, 1);
        var cuisine = ReadCell(row, headerMap, new[] { "Cuisine" }, 3);

        var streetAddress = ReadCell(row, headerMap, new[] { "StreetAddress", "Street Address" }, 4);
        var city = ReadCell(row, headerMap, new[] { "City" }, 5);
        var state = ReadCell(row, headerMap, new[] { "State" }, 6);
        var zipCode = ReadCell(row, headerMap, new[] { "ZipCode", "Zip", "PostalCode", "Postal Code" }, 7);
        var website = ReadCell(row, headerMap, new[] { "Website", "Url", "URL" }, 8);
        var phoneNumber = ReadCell(row, headerMap, new[] { "PhoneNumber", "Phone", "Phone Number" }, 9);
        var feedbackText = ReadCell(row, headerMap, new[] { "FeedbackText", "Feedback", "Notes" }, feedbackFallbackColumn);

        if (string.IsNullOrWhiteSpace(streetAddress)
            || string.IsNullOrWhiteSpace(cuisine)
            || string.IsNullOrWhiteSpace(city)
            || string.IsNullOrWhiteSpace(state)
            || string.IsNullOrWhiteSpace(zipCode))
        {
            result.InvalidRows++;
            continue;
        }

        if (string.IsNullOrWhiteSpace(id))
        {
            id = BuildDeterministicId(name, streetAddress, zipCode);
        }

        importedIds.Add(id);

        if (existingRestaurants.TryGetValue(id, out var existing))
        {
            existing.Name = name;
            existing.Cuisine = cuisine;
            existing.StreetAddress = streetAddress;
            existing.City = city;
            existing.State = state;
            existing.ZipCode = zipCode;
            existing.Website = string.IsNullOrWhiteSpace(website) ? null : website;
            existing.PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber;
            existing.FeedbackText = feedbackText;
            existing.IsDeleted = false;

            await repository.UpdateAsync(existing);
            result.UpdatedCount++;
        }
        else
        {
            var restaurant = new Restaurant
            {
                Id = id,
                TenantId = tenantId,
                Name = name,
                Cuisine = cuisine,
                StreetAddress = streetAddress,
                City = city,
                State = state,
                ZipCode = zipCode,
                Website = string.IsNullOrWhiteSpace(website) ? null : website,
                PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber,
                FeedbackText = feedbackText,
                IsDeleted = false
            };

            await repository.CreateAsync(restaurant);
            result.InsertedCount++;
        }
    }

    foreach (var restaurant in existingRestaurants.Values.Where(r => !r.IsDeleted && !importedIds.Contains(r.Id)))
    {
        restaurant.IsDeleted = true;
        await repository.UpdateAsync(restaurant);
        result.SoftDeletedCount++;
    }

    result.ProcessedCount = result.InsertedCount + result.UpdatedCount + result.InvalidRows;

    logger.LogInformation(
        "Import complete for tenant {TenantId}. Processed={Processed}, Inserted={Inserted}, Updated={Updated}, SoftDeleted={SoftDeleted}, Invalid={Invalid}",
        tenantId,
        result.ProcessedCount,
        result.InsertedCount,
        result.UpdatedCount,
        result.SoftDeletedCount,
        result.InvalidRows);
}

static async Task ExportAsync(string[] args, IRestaurantRepository repository, ILogger logger)
{
    var filePath = GetOption(args, "--file");
    if (string.IsNullOrWhiteSpace(filePath))
    {
        logger.LogError("Missing required --file option for export command.");
        PrintUsage();
        return;
    }

    var tenantId = GetOption(args, "--tenant") ?? "default";
    var includeDeleted = bool.TryParse(GetOption(args, "--includeDeleted"), out var parsedIncludeDeleted) && parsedIncludeDeleted;

    var restaurants = (await repository.GetAllAsync(tenantId, includeDeleted)).OrderBy(r => r.Name).ToList();

    var outputDirectory = Path.GetDirectoryName(filePath);
    if (!string.IsNullOrWhiteSpace(outputDirectory))
    {
        Directory.CreateDirectory(outputDirectory);
    }

    using var workbook = new XLWorkbook();
    var worksheet = workbook.Worksheets.Add("Restaurants");

    var headers = new[]
    {
        "Id",
        "Name",
        "Cuisine",
        "StreetAddress",
        "City",
        "State",
        "ZipCode",
        "Website",
        "PhoneNumber",
        "FeedbackText",
        "IsDeleted"
    };

    for (var i = 0; i < headers.Length; i++)
    {
        worksheet.Cell(1, i + 1).Value = headers[i];
        worksheet.Cell(1, i + 1).Style.Font.Bold = true;
    }

    for (var rowIndex = 0; rowIndex < restaurants.Count; rowIndex++)
    {
        var row = rowIndex + 2;
        var restaurant = restaurants[rowIndex];

        worksheet.Cell(row, 1).Value = restaurant.Id;
        worksheet.Cell(row, 2).Value = restaurant.Name;
        worksheet.Cell(row, 3).Value = restaurant.Cuisine;
        worksheet.Cell(row, 4).Value = restaurant.StreetAddress;
        worksheet.Cell(row, 5).Value = restaurant.City;
        worksheet.Cell(row, 6).Value = restaurant.State;
        worksheet.Cell(row, 7).Value = restaurant.ZipCode;
        worksheet.Cell(row, 8).Value = restaurant.Website ?? string.Empty;
        worksheet.Cell(row, 9).Value = restaurant.PhoneNumber ?? string.Empty;
        worksheet.Cell(row, 10).Value = restaurant.FeedbackText;
        worksheet.Cell(row, 11).Value = restaurant.IsDeleted;
    }

    worksheet.Columns().AdjustToContents();
    workbook.SaveAs(filePath);

    logger.LogInformation("Exported {Count} restaurants to {FilePath}", restaurants.Count, filePath);
}

static void GenerateTemplate(string[] args, ILogger logger)
{
    var filePath = GetOption(args, "--file")
        ?? Path.Combine(AppContext.BaseDirectory, "RestaurantImportSample.xlsx");

    var outputDirectory = Path.GetDirectoryName(filePath);
    if (!string.IsNullOrWhiteSpace(outputDirectory))
    {
        Directory.CreateDirectory(outputDirectory);
    }

    using var workbook = new XLWorkbook();
    var worksheet = workbook.Worksheets.Add("Restaurants");

    var headers = new[]
    {
        "Id",
        "Name",
        "Cuisine",
        "StreetAddress",
        "City",
        "State",
        "ZipCode",
        "Website",
        "PhoneNumber",
        "FeedbackText"
    };

    for (var i = 0; i < headers.Length; i++)
    {
        worksheet.Cell(1, i + 1).Value = headers[i];
        worksheet.Cell(1, i + 1).Style.Font.Bold = true;
    }

    var sampleRows = new[]
    {
        new[] { "bbq-001", "Smokey's BBQ Pit", "BBQ", "999 Mercer Street", "Seattle", "WA", "98109", "https://smokeysbbq.example.com", "(206) 555-0101", "Best BBQ in the Pacific Northwest." },
        new[] { "pak-001", "Karachi Spice House", "Pakistani", "456 Pike Street", "Seattle", "WA", "98102", "https://karachispice.example.com", "(206) 555-0102", "Authentic Pakistani flavors." },
        new[] { "ind-001", "Taj Mahal Palace", "Indian", "321 University Ave", "Seattle", "WA", "98105", "https://tajmahalpalace.example.com", "(206) 555-0103", "Perfectly spiced butter chicken." }
    };

    for (var rowIndex = 0; rowIndex < sampleRows.Length; rowIndex++)
    {
        for (var colIndex = 0; colIndex < sampleRows[rowIndex].Length; colIndex++)
        {
            worksheet.Cell(rowIndex + 2, colIndex + 1).Value = sampleRows[rowIndex][colIndex];
        }
    }

    worksheet.Columns().AdjustToContents();
    workbook.SaveAs(filePath);

    logger.LogInformation("Created sample template at {FilePath}", filePath);
}

static string? GetOption(string[] args, string optionName)
{
    for (var i = 0; i < args.Length - 1; i++)
    {
        if (string.Equals(args[i], optionName, StringComparison.OrdinalIgnoreCase))
        {
            return args[i + 1];
        }
    }

    return null;
}

static string BuildDeterministicId(string name, string streetAddress, string zipCode)
{
    var normalized = $"{name}-{streetAddress}-{zipCode}"
        .ToLowerInvariant()
        .Where(char.IsLetterOrDigit)
        .ToArray();

    return new string(normalized);
}

static int ResolveColumn(IReadOnlyDictionary<string, int> headerMap, string[] headerNames, int fallbackColumn)
{
    foreach (var headerName in headerNames)
    {
        if (headerMap.TryGetValue(headerName, out var column))
        {
            return column;
        }
    }

    return fallbackColumn;
}

static string ReadCell(IXLRangeRow row, IReadOnlyDictionary<string, int> headerMap, string[] headerNames, int fallbackColumn)
{
    var column = ResolveColumn(headerMap, headerNames, fallbackColumn);
    return row.Cell(column).GetString().Trim();
}

static void PrintUsage()
{
    Console.WriteLine("FoodieApp Excel Sync CLI");
    Console.WriteLine();
    Console.WriteLine("Commands:");
    Console.WriteLine("  template --file <path>");
    Console.WriteLine("  import   --file <path> [--tenant <tenantId>]");
    Console.WriteLine("  export   --file <path> [--tenant <tenantId>] [--includeDeleted true|false]");
}

file sealed class ImportResult
{
    public int ProcessedCount { get; set; }
    public int InsertedCount { get; set; }
    public int UpdatedCount { get; set; }
    public int SoftDeletedCount { get; set; }
    public int InvalidRows { get; set; }
}
