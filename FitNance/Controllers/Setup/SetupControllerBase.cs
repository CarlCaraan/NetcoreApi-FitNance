using FitNance.Data;
using FitNance.Models.Setup;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitNance.Controllers.Setup
{
    // Shared create, update and delete rules for the Setup_* lookup tables.
    public abstract class SetupControllerBase<TModel> : ControllerBase
        where TModel : SetupModel, new()
    {
        protected readonly AppDbContext _context;

        protected SetupControllerBase(AppDbContext context)
        {
            _context = context;
        }

        // Prefix of the generated ids, e.g. "ACT" for ACT001.
        protected abstract string IdPrefix { get; }

        // True when other tables store the name instead of the id, so a used name cannot change.
        protected abstract bool IsReferencedByName { get; }

        // Number of records in other tables that use this row.
        protected abstract Task<int> CountUsage(TModel item);

        protected async Task<IActionResult> CreateItem(string name, Action<TModel> apply)
        {
            var items = await _context.Set<TModel>().AsNoTracking().ToListAsync();

            if (HasName(items, name))
                return DuplicateName(name);

            var lastNumber = items
                .Where(x => x.Id.StartsWith(IdPrefix, StringComparison.OrdinalIgnoreCase))
                .Select(x => int.TryParse(x.Id[IdPrefix.Length..], out var number) ? number : 0)
                .DefaultIfEmpty(0)
                .Max();

            var item = new TModel();
            apply(item);
            item.Id = $"{IdPrefix}{lastNumber + 1:D3}";
            item.Name = name.Trim();
            item.CreatedBy = User.Identity?.Name;
            item.CreatedDate = DateTime.Now;

            _context.Add(item);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // The unique id was taken by another request made at the same time.
                return Conflict(new { message = "Could not save the record. Please try again." });
            }

            return Ok(item);
        }

        protected async Task<IActionResult> UpdateItem(string id, string name, Action<TModel> apply)
        {
            var item = await _context.Set<TModel>().FindAsync(id);

            if (item == null)
                return NotFound(new { message = "Record not found." });

            var others = await _context.Set<TModel>().AsNoTracking().ToListAsync();

            if (HasName(others.Where(x => x.Id != item.Id), name))
                return DuplicateName(name);

            if (IsReferencedByName && item.Name != name.Trim())
            {
                var usage = await CountUsage(item);

                if (usage > 0)
                    return Conflict(new { message = $"\"{item.Name}\" is used by {usage} record(s) and cannot be renamed." });
            }

            apply(item);
            item.Name = name.Trim();
            item.ModifiedBy = User.Identity?.Name;
            item.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(item);
        }

        protected async Task<IActionResult> DeleteItem(string id)
        {
            var item = await _context.Set<TModel>().FindAsync(id);

            if (item == null)
                return NotFound(new { message = "Record not found." });

            var usage = await CountUsage(item);

            if (usage > 0)
                return Conflict(new { message = $"\"{item.Name}\" is used by {usage} record(s) and cannot be deleted." });

            _context.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static bool HasName(IEnumerable<TModel> items, string name) =>
            items.Any(x => string.Equals(x.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));

        private ConflictObjectResult DuplicateName(string name) =>
            Conflict(new { message = $"\"{name.Trim()}\" already exists." });
    }
}
