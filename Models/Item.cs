using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoundIT_Core.Models
{
    public class Item
    {
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Описанието е задължително.")]
        [StringLength(500)]
        public string Description { get; set; } = "";

        [Required]
        public ItemCategory Category { get; set; }

        [Required]
        public ItemStatus Status { get; set; }

        [Required(ErrorMessage = "Мястото е задължително.")]
        [StringLength(200)]
        public string Location { get; set; } = "";

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [StringLength(100)]
        public string? ContactInfo { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public string StatusDisplay => Status switch
        {
            ItemStatus.Lost    => "Изгубена",
            ItemStatus.Found   => "Намерена",
            ItemStatus.Claimed => "Върната",
            _ => Status.ToString()
        };

        public string CategoryDisplay => Category switch
        {
            ItemCategory.Electronics => "Електроника",
            ItemCategory.Clothing    => "Облекло",
            ItemCategory.Books       => "Книги",
            ItemCategory.Stationery  => "Канцеларски",
            ItemCategory.Keys        => "Ключове",
            ItemCategory.Bags        => "Чанти",
            ItemCategory.Jewelry     => "Бижута",
            ItemCategory.Sports      => "Спорт",
            ItemCategory.Other       => "Друго",
            _ => Category.ToString()
        };

        public string StatusBadgeClass => Status switch
        {
            ItemStatus.Lost    => "badge-lost",
            ItemStatus.Found   => "badge-found",
            ItemStatus.Claimed => "badge-claimed",
            _ => ""
        };
    }
}
