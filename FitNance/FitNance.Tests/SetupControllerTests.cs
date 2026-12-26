using System.Security.Claims;
using System.Text.Json;
using FitNance.Authorization;
using FitNance.Controllers.Profile;
using FitNance.Controllers.Setup;
using FitNance.Controllers.Theme;
using FitNance.Data;
using FitNance.Models.Food;
using FitNance.Models.MealPlan;
using FitNance.Models.Profile;
using FitNance.Models.ProfileSetup;
using FitNance.Models.Setup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace FitNance.Tests;

public class SetupControllerTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    // The in-memory provider cannot generate decimal keys like SQL Server's identity columns.
    private class TestDbContext(DbContextOptions<AppDbContext> options) : AppDbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MealPlanDetail>().Property(x => x.RowStamp).ValueGeneratedNever();
        }
    }

    private static AppDbContext NewContext() => new TestDbContext(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static T As<T>(T controller, string username = "boss") where T : ControllerBase
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, username)], "test"))
            }
        };
        return controller;
    }

    [Fact]
    public async Task Create_GeneratesNextId_AndAuditFields()
    {
        await using var context = NewContext();
        context.MealTypes.Add(new MealTypeModel { MealTypeId = "MT005", MealTypeName = "Dinner", SortOrder = 5 });
        await context.SaveChangesAsync(Token);

        var result = await As(new MealTypesController(context)).Create(new MealTypeRequest(" Supper ", 6, " Late "));

        var item = Assert.IsType<MealTypeModel>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal("MT006", item.MealTypeId);
        Assert.Equal("Supper", item.MealTypeName);
        Assert.Equal("Late", item.Description);
        Assert.Equal("boss", item.CreatedBy);
        Assert.NotNull(item.CreatedDate);
        Assert.Equal("{\"mealTypeId\":\"MT006\",\"mealTypeName\":\"Supper\",\"sortOrder\":6,\"description\":\"Late\"}",
            JsonSerializer.Serialize(item, JsonSerializerOptions.Web));
    }

    [Fact]
    public async Task Create_RejectsDuplicateName()
    {
        await using var context = NewContext();
        context.ServingUnits.Add(new ServingUnitModel { ServingUnitId = "SU001", ServingUnitName = "Gram" });
        await context.SaveChangesAsync(Token);

        Assert.IsType<ConflictObjectResult>(
            await As(new ServingUnitsController(context)).Create(new ServingUnitRequest("gram ", null)));
    }

    [Fact]
    public async Task Update_ChangesValues_AndKeepsCreatedAudit()
    {
        await using var context = NewContext();
        context.ActivityLevels.Add(new ActivityLevelModel
        {
            ActivityLevelId = "ACT001", ActivityLevelName = "Sedentary", ActivityFactor = 1.2, CreatedBy = "SYSTEM"
        });
        await context.SaveChangesAsync(Token);

        Assert.IsType<OkObjectResult>(await As(new ActivityLevelController(context))
            .Update("ACT001", new ActivityLevelRequest("Sedentary", 1.25, "Desk job")));

        var item = await context.ActivityLevels.SingleAsync(Token);
        Assert.Equal(1.25, item.ActivityFactor);
        Assert.Equal("SYSTEM", item.CreatedBy);
        Assert.Equal("boss", item.ModifiedBy);
    }

    [Fact]
    public async Task NamesUsedByFoods_CannotBeRenamedOrDeleted_ButDescriptionCanChange()
    {
        await using var context = NewContext();
        context.FoodCategories.Add(new FoodCategoryModel { CategoryId = "FC001", CategoryName = "Meat" });
        context.MasterFoods.Add(new MasterFoodModel { FoodId = "FD000001", FoodName = "Beef", Category = "Meat" });
        await context.SaveChangesAsync(Token);
        var controller = As(new FoodCategoriesController(context));

        Assert.IsType<ConflictObjectResult>(await controller.Update("FC001", new FoodCategoryRequest("Meats", null)));
        Assert.IsType<ConflictObjectResult>(await controller.Delete("FC001"));
        Assert.IsType<OkObjectResult>(await controller.Update("FC001", new FoodCategoryRequest("Meat", "All meat")));
        Assert.Equal("All meat", (await context.FoodCategories.SingleAsync(Token)).Description);
    }

    [Fact]
    public async Task Delete_BlocksUsedRows_AndRemovesUnusedRows()
    {
        await using var context = NewContext();
        context.NutritionGoals.AddRange(
            new NutritionGoalsModel { GoalId = "GOAL001", GoalName = "Lose Weight" },
            new NutritionGoalsModel { GoalId = "GOAL002", GoalName = "Maintain Weight" });
        context.MealTypes.Add(new MealTypeModel { MealTypeId = "MT001", MealTypeName = "Lunch", SortOrder = 1 });
        context.UserProfiles.Add(new UserProfileModel { UserProfileId = "juan", FitnessGoalId = "GOAL001" });
        context.MealPlanDetails.Add(new MealPlanDetail { RowStamp = 1, MealPlanDetailId = "1", MealPlanId = "1", FoodId = "1", MealType = "Lunch" });
        await context.SaveChangesAsync(Token);
        var goals = As(new NutritionGoalsController(context));

        Assert.IsType<ConflictObjectResult>(await goals.Delete("GOAL001"));
        Assert.IsType<NoContentResult>(await goals.Delete("GOAL002"));
        Assert.IsType<NotFoundObjectResult>(await goals.Delete("GOAL002"));
        Assert.IsType<ConflictObjectResult>(await As(new MealTypesController(context)).Delete("MT001"));
    }

    [Fact]
    public async Task NutritionGoal_RejectsPercentagesOver100()
    {
        await using var context = NewContext();

        Assert.IsType<BadRequestObjectResult>(await As(new NutritionGoalsController(context))
            .Create(new NutritionGoalRequest("Cut", -400, 2, 60, 50, null)));
    }

    [Theory]
    [InlineData(typeof(ActivityLevelController))]
    [InlineData(typeof(NutritionGoalsController))]
    [InlineData(typeof(ServingUnitsController))]
    [InlineData(typeof(FoodCategoriesController))]
    [InlineData(typeof(MealTypesController))]
    public void WriteActions_RequireAdminPolicy(Type controller)
    {
        foreach (var action in new[] { "Create", "Update", "Delete" })
        {
            var authorize = controller.GetMethod(action)!
                .GetCustomAttributes(typeof(AuthorizeAttribute), false).Cast<AuthorizeAttribute>();
            Assert.Contains(authorize, x => x.Policy == AdminUsers.Policy);
        }
    }

    [Fact]
    public void AdminUsers_AreOnlyThoseListedInConfiguration()
    {
        var empty = new ConfigurationBuilder().Build();
        var configured = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Admin:Usernames:0"] = "Boss" }).Build();

        Assert.False(AdminUsers.IsAdmin(empty, "boss"));
        Assert.True(AdminUsers.IsAdmin(configured, "boss"));
        Assert.False(AdminUsers.IsAdmin(configured, "juan"));
        Assert.False(AdminUsers.IsAdmin(configured, null));
    }

    [Fact]
    public async Task ProfileAndTheme_AreOnlyAvailableToTheirOwner()
    {
        await using var context = NewContext();
        context.UserProfiles.Add(new UserProfileModel { UserProfileId = "juan", MonthlyIncome = 100 });
        await context.SaveChangesAsync(Token);
        var profile = As(new ProfileController(context), "maria");
        var theme = As(new UserThemeController(context), "maria");

        Assert.IsType<ForbidResult>(await profile.GetProfile("juan"));
        Assert.IsType<ForbidResult>(await profile.UpdateProfile("juan", new UpdateProfileRequest()));
        Assert.IsType<ForbidResult>(await theme.GetUserTheme("juan"));
        Assert.IsType<ForbidResult>(await theme.UpdateUserTheme("juan", new UserThemeModel()));
    }

    [Fact]
    public async Task UpdateProfile_SavesRecomputedBmrAndTdee_AndKeepsThemWhenOmitted()
    {
        await using var context = NewContext();
        context.UserProfiles.Add(new UserProfileModel { UserProfileId = "juan", BMR = 1500, TDEE = 1800 });
        await context.SaveChangesAsync(Token);
        var controller = As(new ProfileController(context), "juan");

        await controller.UpdateProfile("juan", new UpdateProfileRequest { BMR = 1600, TDEE = 1920 });
        await controller.UpdateProfile("juan", new UpdateProfileRequest());

        var profile = await context.UserProfiles.SingleAsync(Token);
        Assert.Equal(1600, profile.BMR);
        Assert.Equal(1920, profile.TDEE);
    }
}
