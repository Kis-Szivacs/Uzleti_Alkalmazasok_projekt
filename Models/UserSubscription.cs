using System.ComponentModel.DataAnnotations;

namespace SakkMester.Models
{
    public class UserSubscription
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int SubscriptionPlanId { get; set; }
        public SubscriptionPlan? SubscriptionPlan { get; set; }

        [Display(Name = "Kezdete")]
        public DateTime StartDate { get; set; }

        [Display(Name = "Lejárata")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Aktív")]
        public bool IsActive { get; set; }
    }
}