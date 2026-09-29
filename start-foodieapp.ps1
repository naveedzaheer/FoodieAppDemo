# Quick Start Script for FoodieApp

Write-Host "🍔 Starting FoodieApp..." -ForegroundColor Green
Write-Host ""

# Check if Cosmos DB Emulator is running
Write-Host "Checking Cosmos DB Emulator..." -ForegroundColor Yellow
$cosmosProcess = Get-Process -Name "Microsoft.Azure.Cosmos.Emulator" -ErrorAction SilentlyContinue
if ($null -eq $cosmosProcess) {
	Write-Host "⚠️  Cosmos DB Emulator is not running!" -ForegroundColor Red
	Write-Host "Please start the Cosmos DB Emulator first." -ForegroundColor Red
	Write-Host ""
	Read-Host "Press Enter to exit"
	exit
}
Write-Host "✅ Cosmos DB Emulator is running" -ForegroundColor Green
Write-Host ""

# Start API in background
Write-Host "🚀 Starting FoodieApp API..." -ForegroundColor Cyan
$apiPath = Join-Path $PSScriptRoot "FoodieApp.Api"
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$apiPath'; dotnet run" -WindowStyle Normal
Start-Sleep -Seconds 3

# Start Blazor UI
Write-Host "🎨 Starting Blazor UI..." -ForegroundColor Cyan
$blazorPath = Join-Path $PSScriptRoot "FoodieApp.BlazorUI"
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$blazorPath'; dotnet run" -WindowStyle Normal

Write-Host ""
Write-Host "✅ FoodieApp is starting!" -ForegroundColor Green
Write-Host ""
Write-Host "API: https://localhost:7038" -ForegroundColor Yellow
Write-Host "UI: The browser will open automatically" -ForegroundColor Yellow
Write-Host ""
Write-Host "Press Ctrl+C in each window to stop the services" -ForegroundColor Gray
Write-Host ""
