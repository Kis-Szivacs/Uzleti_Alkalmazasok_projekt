using System.ComponentModel.DataAnnotations;

namespace SakkMester.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int SubscriptionPlanId { get; set; }
        public SubscriptionPlan? SubscriptionPlan { get; set; }

        [Display(Name = "Összeg (Ft)")]
        public decimal Amount { get; set; }

        [Display(Name = "Fizetés dátuma")]
        public DateTime PaymentDate { get; set; }
    }
}