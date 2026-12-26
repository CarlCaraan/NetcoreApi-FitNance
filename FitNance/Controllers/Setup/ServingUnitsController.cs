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
    public class ServingUnitsController : SetupControllerBase<ServingUnitModel>
    {
        public ServingUnitsController(AppDbContext context) : base(context)
        {
        }

        protected override string IdPrefix => "SU";
        protected override bool IsReferencedByName => true;

        protected override Task<int> CountUsage(ServingUnitModel item) =>
            _context.MasterFoods.CountAsync(x => x.ServingUnit == item.ServingUnitName);

        [HttpGet]
        public async Task<IActionResult> GetServingUnit()
        {
            var items = await _context.ServingUnits.AsNoTracking()
                .OrderBy(x => x.ServingUnitId)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Create(ServingUnitRequest request)
        {
            return CreateItem(request.ServingUnitName, item => Apply(item, request));
        }

        [HttpPut("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Update(string id, ServingUnitRequest request)
        {
            return UpdateItem(id, request.ServingUnitName, item => Apply(item, request));
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Delete(string id) => DeleteItem(id);

        private static void Apply(ServingUnitModel item, ServingUnitRequest request)
        {
            item.Description = request.Description?.Trim();
        }
    }
}
