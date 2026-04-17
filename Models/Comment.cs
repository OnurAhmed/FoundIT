using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoundIT_Core.Models
{
    public class Comment
    {
        public int CommentId { get; set; }

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int ItemId { get; set; }
        [ForeignKey("ItemId")]
        public virtual Item? Item { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}
