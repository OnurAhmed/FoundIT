using FoundIT_Core.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FoundIT_Core.Controllers
{
    public partial class AccountController
    {
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToAction("Login");

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await _db.Users.Include(u => u.Items).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return NotFound();
            return View(user);
        }
    }
}
