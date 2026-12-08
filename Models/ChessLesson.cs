using System.ComponentModel.DataAnnotations;

namespace SakkMester.Models
{
    public class ChessLesson
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Lecke címe")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Tartalom / Leírás")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Kategória")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Display(Name = "Szükséges csomagszint (0-3)")]
        public int RequiredTierLevel { get; set; } 
    }
}