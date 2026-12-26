using System.ComponentModel.DataAnnotations;

namespace FitNance.Models.Setup;

public record ActivityLevelRequest(
    [Required, StringLength(100)] string ActivityLevelName,
    [Required, Range(1.0, 5.0)] double? ActivityFactor,
    [StringLength(250)] string? Description);

public record NutritionGoalRequest(
    [Required, StringLength(100)] string GoalName,
    [Required, Range(-5000.0, 5000.0)] decimal? CalorieAdjustment,
    [Required, Range(0.0, 10.0)] decimal? ProteinPerKg,
    [Required, Range(0.0, 100.0)] decimal? FatPercentage,
    [Range(0.0, 100.0)] decimal? CarbPercentage,
    [StringLength(500)] string? Description);

// 30 and 50 characters are the limits of Master_Food.ServingUnit and MealPlan_D.MealType,
// where these names are stored.
public record ServingUnitRequest(
    [Required, StringLength(30)] string ServingUnitName,
    [StringLength(150)] string? Description);

public record FoodCategoryRequest(
    [Required, StringLength(100)] string CategoryName,
    [StringLength(250)] string? Description);

public record MealTypeRequest(
    [Required, StringLength(50)] string MealTypeName,
    [Required, Range(1, 999)] int? SortOrder,
    [StringLength(250)] string? Description);
