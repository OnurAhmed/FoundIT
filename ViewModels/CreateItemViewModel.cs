using System.ComponentModel.DataAnnotations;
using FoundIT_Core.Models;
using Microsoft.AspNetCore.Http;

namespace FoundIT_Core.ViewModels
{
    public class CreateItemViewModel
    {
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
        public DateTime Date { get; set; } = DateTime.Today;

        [StringLength(100)]
        public string? ContactInfo { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
