# Simple Cosmos DB Reset Script
# This is the easiest way to reset your Cosmos DB Emulator

Write-Host "🔧 Simple Cosmos DB Reset Tool" -ForegroundColor Cyan
Write-Host ""
Write-Host "This script will guide you through resetting your Cosmos DB database." -ForegroundColor White
Write-Host ""

Write-Host "Option 1: Use Cosmos DB Emulator Data Explorer (Recommended)" -ForegroundColor Green
Write-Host "   1. Open: https://localhost:8081/_explorer/index.html" -ForegroundColor Gray
Write-Host "   2. Find 'FoodieAppDb' database in the left panel" -ForegroundColor Gray
Write-Host "   3. Click the '...' menu next to the database name" -ForegroundColor Gray
Write-Host "   4. Select 'Delete Database'" -ForegroundColor Gray
Write-Host "   5. Confirm by typing the database name" -ForegroundColor Gray
Write-Host ""

Write-Host "Option 2: Run the API to Auto-Recreate" -ForegroundColor Green
Write-Host "   1. After deleting via Data Explorer (Option 1)" -ForegroundColor Gray
Write-Host "   2. Start FoodieApp.Api project (F5 in Visual Studio)" -ForegroundColor Gray
Write-Host "   3. Database will auto-create with only Restaurants container" -ForegroundColor Gray
Write-Host "   4. Sample data will be seeded with new properties" -ForegroundColor Gray
Write-Host ""

Write-Host "Option 3: Stop and Reset Emulator (Nuclear Option)" -ForegroundColor Yellow
Write-Host "   1. Stop Cosmos DB Emulator from system tray" -ForegroundColor Gray
Write-Host "   2. Delete folder: %LOCALAPPDATA%\CosmosDBEmulator" -ForegroundColor Gray
Write-Host "   3. Restart Cosmos DB Emulator" -ForegroundColor Gray
Write-Host "   4. All databases will be reset" -ForegroundColor Gray
Write-Host ""

$choice = Read-Host "Would you like to open Cosmos DB Data Explorer now? (Y/N)"
if ($choice -eq "Y" -or $choice -eq "y") {
	Start-Process "https://localhost:8081/_explorer/index.html"
	Write-Host "✅ Opened Cosmos DB Data Explorer in your browser" -ForegroundColor Green
}

Write-Host ""
Write-Host "📝 Note: After deleting the database, just run the API and everything will be recreated automatically!" -ForegroundColor Cyan
Write-Host ""
