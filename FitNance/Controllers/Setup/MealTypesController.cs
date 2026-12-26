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
    public class MealTypesController : SetupControllerBase<MealTypeModel>
    {
        public MealTypesController(AppDbContext context) : base(context)
        {
        }

        protected override string IdPrefix => "MT";
        protected override bool IsReferencedByName => true;

        protected override Task<int> CountUsage(MealTypeModel item) =>
            _context.MealPlanDetails.CountAsync(x => x.MealType == item.MealTypeName);

        [HttpGet]
        public async Task<IActionResult> GetMealTypes()
        {
            var items = await _context.MealTypes.AsNoTracking()
                .OrderBy(x => x.SortOrder).ThenBy(x => x.MealTypeId)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Create(MealTypeRequest request)
        {
            return CreateItem(request.MealTypeName, item => Apply(item, request));
        }

        [HttpPut("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Update(string id, MealTypeRequest request)
        {
            return UpdateItem(id, request.MealTypeName, item => Apply(item, request));
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Delete(string id) => DeleteItem(id);

        private static void Apply(MealTypeModel item, MealTypeRequest request)
        {
            item.SortOrder = request.SortOrder!.Value;
            item.Description = request.Description?.Trim();
        }
    }
}
