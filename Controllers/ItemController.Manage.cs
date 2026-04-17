using FoundIT_Core.Data;
using FoundIT_Core.Models;
using FoundIT_Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoundIT_Core.Services;
using System.Security.Claims;
using System;
using System.IO;

namespace FoundIT_Core.Controllers
{
    public partial class ItemController
    {
        [Authorize]
        public IActionResult Create() => View(new CreateItemViewModel());

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateItemViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            string? imageUrl = model.ImageUrl;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var saved = await _fileService.SaveFileAsync(model.ImageFile);
                if (!string.IsNullOrEmpty(saved)) imageUrl = saved;
            }

            var item = new Item
            {
                Title       = model.Title,
                Description = model.Description,
                Category    = model.Category,
                Status      = model.Status,
                Location    = model.Location,
                Date        = model.Date,
                ContactInfo = model.ContactInfo,
                ImageUrl    = imageUrl,
                CreatedAt   = DateTime.Now,
                UserId      = userId
            };

            _db.Items.Add(item);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Обявата е публикувана успешно!";
            return RedirectToAction("MyItems");
        }

        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return BadRequest();
            var item = await _db.Items.FindAsync(id);
            if (item == null) return NotFound();

            // allow admin to edit any item
            var isAdmin = User.IsInRole("Admin");
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (!isAdmin && item.UserId != userId) return Forbid();

            var model = new CreateItemViewModel
            {
                Title       = item.Title,
                Description = item.Description,
                Category    = item.Category,
                Status      = item.Status,
                Location    = item.Location,
                Date        = item.Date,
                ContactInfo = item.ContactInfo,
                ImageUrl    = item.ImageUrl
            };
            ViewBag.ItemId = id;
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateItemViewModel model)
        {
            if (!ModelState.IsValid) { ViewBag.ItemId = id; return View(model); }

            var item = await _db.Items.FindAsync(id);
            if (item == null) return NotFound();

            var isAdmin = User.IsInRole("Admin");
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (!isAdmin && item.UserId != userId) return Forbid();

            string? imageUrl = model.ImageUrl;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var saved = await _fileService.SaveFileAsync(model.ImageFile);
                if (!string.IsNullOrEmpty(saved)) imageUrl = saved;
            }

            item.Title       = model.Title;
            item.Description = model.Description;
            item.Category    = model.Category;
            item.Status      = model.Status;
            item.Location    = model.Location;
            item.Date        = model.Date;
            item.ContactInfo = model.ContactInfo;
            item.ImageUrl    = imageUrl;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Обявата е обновена успешно!";
            return RedirectToAction("MyItems");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Items.FindAsync(id);
            if (item == null) return NotFound();

            var isAdmin = User.IsInRole("Admin");
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (!isAdmin && item.UserId != userId) return Forbid();

            _db.Items.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Обявата е изтрита.";
            return RedirectToAction("MyItems");
        }

        [Authorize]
        public async Task<IActionResult> MyItems()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var items = await _db.Items
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
            return View(items);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkClaimed(int id)
        {
            var item = await _db.Items.FindAsync(id);
            if (item == null) return NotFound();

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (item.UserId != userId) return Forbid();

            item.Status = ItemStatus.Claimed;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Вещта е маркирана като върната.";
            return RedirectToAction("MyItems");
        }
    }
}
