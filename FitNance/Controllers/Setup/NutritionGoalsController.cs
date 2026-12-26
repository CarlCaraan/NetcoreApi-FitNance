using FitNance.Authorization;
using FitNance.Data;
using FitNance.Models.Setup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitNance.Controllers.Setup
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NutritionGoalsController : SetupControllerBase<NutritionGoalsModel>
    {
        public NutritionGoalsController(AppDbContext context) : base(context)
        {
        }

        protected override string IdPrefix => "GOAL";
        protected override bool IsReferencedByName => false;

        protected override Task<int> CountUsage(NutritionGoalsModel item) =>
            _context.UserProfiles.CountAsync(x => x.FitnessGoalId == item.GoalId);

        [HttpGet]
        public async Task<IActionResult> GetNutritionGoals()
        {
            var items = await _context.NutritionGoals.AsNoTracking()
                .OrderBy(x => x.GoalId)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost]
        [Authorize(Policy = AdminUsers.Policy)]
        public async Task<IActionResult> Create(NutritionGoalRequest request)
        {
            if (request.FatPercentage + (request.CarbPercentage ?? 0) > 100)
                return BadRequest(new { message = "Fat and carb percentages cannot add up to more than 100." });

            return await CreateItem(request.GoalName, item => Apply(item, request));
        }

        [HttpPut("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public async Task<IActionResult> Update(string id, NutritionGoalRequest request)
        {
            if (request.FatPercentage + (request.CarbPercentage ?? 0) > 100)
                return BadRequest(new { message = "Fat and carb percentages cannot add up to more than 100." });

            return await UpdateItem(id, request.GoalName, item => Apply(item, request));
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Delete(string id) => DeleteItem(id);

        private static void Apply(NutritionGoalsModel item, NutritionGoalRequest request)
        {
            item.CalorieAdjustment = request.CalorieAdjustment;
            item.ProteinPerKg = request.ProteinPerKg;
            item.FatPercentage = request.FatPercentage;
            item.CarbPercentage = request.CarbPercentage;
            item.Description = request.Description?.Trim();
        }
    }
}
