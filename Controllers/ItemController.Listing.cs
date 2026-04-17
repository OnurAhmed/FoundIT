using FoundIT_Core.Data;
using FoundIT_Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoundIT_Core.Controllers
{
    public partial class ItemController
    {
        public async Task<IActionResult> Index(string? status, string? category, string? search, string? sort)
        {
            var items = _db.Items.Include(i => i.User).AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ItemStatus>(status, out var itemStatus))
                items = items.Where(i => i.Status == itemStatus);

            if (!string.IsNullOrEmpty(category) && Enum.TryParse<ItemCategory>(category, out var itemCat))
                items = items.Where(i => i.Category == itemCat);

            if (!string.IsNullOrEmpty(search))
                items = items.Where(i => i.Title.Contains(search) || i.Description.Contains(search) || i.Location.Contains(search));

            items = sort switch
            {
                "oldest" => items.OrderBy(i => i.CreatedAt),
                "title"  => items.OrderBy(i => i.Title),
                _        => items.OrderByDescending(i => i.CreatedAt)
            };

            ViewBag.CurrentStatus   = status;
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSearch   = search;
            ViewBag.CurrentSort     = sort;

            return View(await items.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return BadRequest();

            var item = await _db.Items
                .Include(i => i.User)
                .Include(i => i.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(i => i.ItemId == id);

            if (item == null) return NotFound();
            return View(item);
        }
    }
}
