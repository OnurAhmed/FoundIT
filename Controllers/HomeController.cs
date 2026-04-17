using FoundIT_Core.Data;
using FoundIT_Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoundIT_Core.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var recentItems = await _db.Items
                .Include(i => i.User)
                .OrderByDescending(i => i.CreatedAt)
                .Take(6)
                .ToListAsync();

            ViewBag.TotalLost    = await _db.Items.CountAsync(i => i.Status == ItemStatus.Lost);
            ViewBag.TotalFound   = await _db.Items.CountAsync(i => i.Status == ItemStatus.Found);
            ViewBag.TotalClaimed = await _db.Items.CountAsync(i => i.Status == ItemStatus.Claimed);
            ViewBag.TotalUsers   = await _db.Users.CountAsync();

            return View(recentItems);
        }
    }
}
