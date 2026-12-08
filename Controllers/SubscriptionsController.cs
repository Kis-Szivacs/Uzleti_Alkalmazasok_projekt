using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakkMester.Data;
using SakkMester.Models;
using System.Security.Claims;

namespace SakkMester.Controllers
{
    public class SubscriptionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _context.SubscriptionPlans
                .OrderBy(p => p.TierLevel)
                .ToListAsync();

            int currentTier = -1;
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var activeSub = await _context.UserSubscriptions
                    .Include(s => s.SubscriptionPlan)
                    .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive && s.EndDate > DateTime.Now);

                currentTier = activeSub?.SubscriptionPlan?.TierLevel ?? 0;
            }

            ViewBag.CurrentTier = currentTier;
            return View(plans);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(int planId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Challenge();

            var plan = await _context.SubscriptionPlans.FindAsync(planId);
            if (plan == null) return NotFound();

            var existingSubs = await _context.UserSubscriptions
                .Where(s => s.UserId == userId && s.IsActive)
                .ToListAsync();

            foreach (var sub in existingSubs)
            {
                sub.IsActive = false;
            }

            var newSub = new UserSubscription
            {
                UserId = userId,
                SubscriptionPlanId = plan.Id,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                IsActive = true
            };
            _context.UserSubscriptions.Add(newSub);

            if (plan.MonthlyPrice > 0)
            {
                var payment = new Payment
                {
                    UserId = userId,
                    SubscriptionPlanId = plan.Id,
                    Amount = plan.MonthlyPrice,
                    PaymentDate = DateTime.Now
                };
                _context.Payments.Add(payment);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Sikeresen aktiváltad a(z) {plan.Name} csomagot!";

            return RedirectToAction(nameof(MySubscription));
        }

        [Authorize]
        public async Task<IActionResult> MySubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var activeSub = await _context.UserSubscriptions
                .Include(s => s.SubscriptionPlan)
                .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive && s.EndDate > DateTime.Now);

            var payments = await _context.Payments
                .Include(p => p.SubscriptionPlan)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            ViewBag.Payments = payments;
            return View(activeSub);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var activeSubs = await _context.UserSubscriptions
                .Where(s => s.UserId == userId && s.IsActive)
                .ToListAsync();

            foreach (var sub in activeSubs)
            {
                sub.IsActive = false;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Az előfizetésedet sikeresen lemondtad.";

            return RedirectToAction(nameof(MySubscription));
        }
    }
}