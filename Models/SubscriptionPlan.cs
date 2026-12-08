using System.ComponentModel.DataAnnotations;

namespace SakkMester.Models
{
    public class SubscriptionPlan
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Csomag neve")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Rövid leírás")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Havidíj (Ft)")]
        public decimal MonthlyPrice { get; set; }

        [Display(Name = "Szint (0-3)")]
        public int TierLevel { get; set; } 

        [Display(Name = "Funkciók (pontosvesszővel elválasztva)")]
        public string Features { get; set; } = string.Empty;
    }
}