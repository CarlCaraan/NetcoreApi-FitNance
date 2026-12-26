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
    public class ActivityLevelController : SetupControllerBase<ActivityLevelModel>
    {
        public ActivityLevelController(AppDbContext context) : base(context)
        {
        }

        protected override string IdPrefix => "ACT";
        protected override bool IsReferencedByName => false;

        protected override Task<int> CountUsage(ActivityLevelModel item) =>
            _context.UserProfiles.CountAsync(x => x.ActivityLevelId == item.ActivityLevelId);

        [HttpGet]
        public async Task<IActionResult> GetActivityLevels()
        {
            var items = await _context.ActivityLevels.AsNoTracking()
                .OrderBy(x => x.ActivityLevelId)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Create(ActivityLevelRequest request)
        {
            return CreateItem(request.ActivityLevelName, item => Apply(item, request));
        }

        [HttpPut("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Update(string id, ActivityLevelRequest request)
        {
            return UpdateItem(id, request.ActivityLevelName, item => Apply(item, request));
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = AdminUsers.Policy)]
        public Task<IActionResult> Delete(string id) => DeleteItem(id);

        private static void Apply(ActivityLevelModel item, ActivityLevelRequest request)
        {
            item.ActivityFactor = request.ActivityFactor!.Value;
            item.Description = request.Description?.Trim();
        }
    }
}
