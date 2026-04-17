using FoundIT_Core.Data;
using FoundIT_Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FoundIT_Core.Controllers
{
    public partial class CommentController
    {
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int itemId, string text)
        {
            if (!string.IsNullOrWhiteSpace(text) && text.Length <= 500)
            {
                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var comment = new Comment
                {
                    ItemId    = itemId,
                    UserId    = userId,
                    Text      = text,
                    CreatedAt = DateTime.Now
                };
                _db.Comments.Add(comment);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Details", "Item", new { id = itemId });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int commentId, int itemId)
        {
            var comment = await _db.Comments.FindAsync(commentId);
            if (comment != null)
            {
                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                if (comment.UserId == userId)
                {
                    _db.Comments.Remove(comment);
                    await _db.SaveChangesAsync();
                }
            }
            return RedirectToAction("Details", "Item", new { id = itemId });
        }
    }
}
