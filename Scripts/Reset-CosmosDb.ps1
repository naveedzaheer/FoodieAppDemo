# Reset Cosmos DB Emulator Database
# This script deletes and recreates the FoodieApp database in Cosmos DB Emulator
# Run this to clean up old data including the Reviews container

param(
	[string]$EndpointUri = "https://localhost:8081",
	[string]$PrimaryKey = "C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==",
	[string]$DatabaseName = "FoodieAppDb"
)

Write-Host "🔧 Resetting Cosmos DB Emulator Database..." -ForegroundColor Cyan
Write-Host ""

# Check if Az.CosmosDB module is available
if (-not (Get-Module -ListAvailable -Name Az.CosmosDB)) {
	Write-Host "⚠️  Az.CosmosDB module not found. Using REST API instead..." -ForegroundColor Yellow
	Write-Host ""
}

# Function to delete database using REST API
function Remove-CosmosDatabase {
	param(
		[string]$Endpoint,
		[string]$Key,
		[string]$Database
	)

	try {
		$verb = "DELETE"
		$resourceType = "dbs"
		$resourceId = "dbs/$Database"
		$dateHeader = [DateTime]::UtcNow.ToString("r")

		# Create authorization signature
		$keyBytes = [System.Convert]::FromBase64String($Key)
		$text = "$($verb.ToLowerInvariant())`n$($resourceType.ToLowerInvariant())`n$resourceId`n$($dateHeader.ToLowerInvariant())`n`n"
		$body = [System.Text.Encoding]::UTF8.GetBytes($text)
		$hmac = New-Object System.Security.Cryptography.HMACSHA256(,$keyBytes)
		$hash = $hmac.ComputeHash($body)
		$signature = [System.Convert]::ToBase64String($hash)
		$authHeader = [System.Web.HttpUtility]::UrlEncode("type=master&ver=1.0&sig=$signature")

		$uri = "$Endpoint/$resourceId"

		$headers = @{
			"Authorization" = $authHeader
			"x-ms-date" = $dateHeader
			"x-ms-version" = "2018-12-31"
		}

		Write-Host "🗑️  Deleting database '$Database'..." -ForegroundColor Yellow

		# Ignore SSL certificate errors for local emulator
		if ($Endpoint -like "*localhost*") {
			[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
		}

		$response = Invoke-RestMethod -Uri $uri -Method Delete -Headers $headers -ErrorAction Stop
		Write-Host "✅ Database deleted successfully!" -ForegroundColor Green
		return $true
	}
	catch {
		if ($_.Exception.Response.StatusCode -eq 404) {
			Write-Host "ℹ️  Database '$Database' does not exist (already deleted or never created)" -ForegroundColor Gray
			return $true
		}
		else {
			Write-Host "❌ Error deleting database: $($_.Exception.Message)" -ForegroundColor Red
			return $false
		}
	}
}

Write-Host "📋 Configuration:" -ForegroundColor White
Write-Host "   Endpoint: $EndpointUri" -ForegroundColor Gray
Write-Host "   Database: $DatabaseName" -ForegroundColor Gray
Write-Host ""

# Delete the database
$deleted = Remove-CosmosDatabase -Endpoint $EndpointUri -Key $PrimaryKey -Database $DatabaseName

if ($deleted) {
	Write-Host ""
	Write-Host "🎉 Database reset complete!" -ForegroundColor Green
	Write-Host ""
	Write-Host "Next steps:" -ForegroundColor Cyan
	Write-Host "1. Start the FoodieApp.Api project" -ForegroundColor White
	Write-Host "2. The database and containers will be recreated automatically" -ForegroundColor White
	Write-Host "3. Sample data with RecommendedDishes and FeedbackText will be seeded" -ForegroundColor White
	Write-Host "4. The old Reviews container will NOT be recreated" -ForegroundColor White
	Write-Host ""
}
else {
	Write-Host ""
	Write-Host "⚠️  Could not delete database. You may need to manually delete it using:" -ForegroundColor Yellow
	Write-Host "   - Azure Cosmos DB Emulator Data Explorer (https://localhost:8081/_explorer/index.html)" -ForegroundColor White
	Write-Host "   - Or delete the database folder and restart the emulator" -ForegroundColor White
	Write-Host ""
}
