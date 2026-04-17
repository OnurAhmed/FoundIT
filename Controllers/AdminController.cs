using FoundIT_Core.Data;
using FoundIT_Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoundIT_Core.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> Users()
        {
            var users = await _db.Users.OrderBy(u => u.FullName).ToListAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Promote(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.Role = "Admin";
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Demote(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.Role = "Student";
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> Items()
        {
            var items = await _db.Items.Include(i => i.User).OrderByDescending(i => i.CreatedAt).ToListAsync();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _db.Items.FindAsync(id);
            if (item != null)
            {
                _db.Items.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Items");
        }

        public async Task<IActionResult> Comments()
        {
            var comments = await _db.Comments.Include(c => c.User).Include(c => c.Item).OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View(comments);
        }

        // Edit item (GET)
        public async Task<IActionResult> EditItem(int id)
        {
            var item = await _db.Items.FindAsync(id);
            if (item == null) return NotFound();

            var model = new FoundIT_Core.ViewModels.CreateItemViewModel
            {
                Title = item.Title,
                Description = item.Description,
                Category = item.Category,
                Status = item.Status,
                Location = item.Location,
                Date = item.Date,
                ContactInfo = item.ContactInfo,
                ImageUrl = item.ImageUrl
            };
            ViewBag.ItemId = id;
            return View(model);
        }

        // Edit item (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(int id, FoundIT_Core.ViewModels.CreateItemViewModel model)
        {
            if (!ModelState.IsValid) { ViewBag.ItemId = id; return View(model); }

            var item = await _db.Items.FindAsync(id);
            if (item == null) return NotFound();

            item.Title = model.Title;
            item.Description = model.Description;
            item.Category = model.Category;
            item.Status = model.Status;
            item.Location = model.Location;
            item.Date = model.Date;
            item.ContactInfo = model.ContactInfo;
            // keep existing ImageUrl unless admin uploads via a future feature

            await _db.SaveChangesAsync();
            TempData["Success"] = "Обявата е обновена успешно!";
            return RedirectToAction("Items");
        }

        // Edit comment (GET)
        public async Task<IActionResult> EditComment(int id)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        // Edit comment (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditComment(int id, string text)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment == null) return NotFound();
            if (string.IsNullOrWhiteSpace(text) || text.Length > 500)
            {
                ModelState.AddModelError("text", "Invalid comment text.");
                return View(comment);
            }
            comment.Text = text;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Коментарът е обновен.";
            return RedirectToAction("Comments");
        }

        // Delete user (admin action)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            // prevent admin deleting themselves
            var currentId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (currentId != null && int.TryParse(currentId, out var cur) && cur == id)
            {
                TempData["Error"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction("Users");
            }

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Потребителят е изтрит.";
            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment != null)
            {
                _db.Comments.Remove(comment);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Comments");
        }
    }
}
