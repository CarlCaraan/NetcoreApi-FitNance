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
    public class FoodCategoriesController : SetupControllerBase<FoodCategoryModel>
    {
        public FoodCategoriesController(AppDbContext context) : base(context)
        {
        }

        protected override string IdPrefix => "FC";
        protected override bool IsReferencedByName => true;

        protected override Task<int> CountUsage(FoodCategoryModel item) =>
            _context.MasterFoods.CountAsync(x => x.Category == item.CategoryName);

        [HttpGet]
        public async Task<IActionResult> GetFoodCategory()
        {
            var items = await _context.FoodCategories.AsNoTracking()
                .OrderBy(x => x.CategoryId)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Create(FoodCategoryRequest request)
        {
            return CreateItem(request.CategoryName, item => Apply(item, request));
        }

        [HttpPut("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Update(string id, FoodCategoryRequest request)
        {
            return UpdateItem(id, request.CategoryName, item => Apply(item, request));
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Delete(string id) => DeleteItem(id);

        private static void Apply(FoodCategoryModel item, FoodCategoryRequest request)
        {
            item.Description = request.Description?.Trim();
        }
    }
}
