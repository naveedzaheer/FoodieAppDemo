@echo off
echo.
echo ===================================
echo  FoodieApp Cosmos DB Reset Utility
echo ===================================
echo.
echo This will reset your Cosmos DB database to remove Reviews
echo and add RecommendedDishes + FeedbackText to Restaurants.
echo.
pause
echo.
echo Running reset utility...
echo.
dotnet run --project FoodieApp.DbReset
echo.
echo.
echo ===================================
echo  Reset Complete!
echo ===================================
echo.
echo Next step: Press F5 in Visual Studio to start FoodieApp.Api
echo.
pause
