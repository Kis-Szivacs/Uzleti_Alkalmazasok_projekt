using System.ComponentModel.DataAnnotations;

namespace SakkMester.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Kategória neve")]
        public string Name { get; set; } = string.Empty;

        public List<ChessLesson>? Lessons { get; set; }
    }
}