using System.ComponentModel.DataAnnotations;

namespace FoundIT_Core.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = "";

        [StringLength(50)]
        public string Role { get; set; } = "Student";

        [StringLength(50)]
        public string? Department { get; set; }

        public virtual ICollection<Item> Items { get; set; } = new List<Item>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
