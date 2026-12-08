using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SakkMester.Data;
using SakkMester.Models;
using System.Security.Claims;

namespace SakkMester.Controllers
{
    public class LessonsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LessonsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<int> GetUserTierAsync()
        {
            if (User.IsInRole("Admin")) return 3;

            if (User.Identity == null || !User.Identity.IsAuthenticated) return 0;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var activeSub = await _context.UserSubscriptions
                .Include(s => s.SubscriptionPlan)
                .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive && s.EndDate > DateTime.Now);

            return activeSub?.SubscriptionPlan?.TierLevel ?? 0;
        }

        public async Task<IActionResult> Index()
        {
            var lessons = await _context.ChessLessons
                .Include(l => l.Category)
                .OrderBy(l => l.RequiredTierLevel)
                .ToListAsync();

            ViewBag.UserTier = await GetUserTierAsync();
            return View(lessons);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var lesson = await _context.ChessLessons
                .Include(l => l.Category)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lesson == null) return NotFound();

            int userTier = await GetUserTierAsync();
            if (userTier < lesson.RequiredTierLevel)
            {
                TempData["ErrorMessage"] = "Ehhez a leckéhez magasabb előfizetési csomag szükséges!";
                return RedirectToAction("Index", "Subscriptions");
            }

            return View(lesson);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Title,Content,CategoryId,RequiredTierLevel")] ChessLesson lesson)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lesson);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", lesson.CategoryId);
            return View(lesson);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var lesson = await _context.ChessLessons.FindAsync(id);
            if (lesson != null)
            {
                _context.ChessLessons.Remove(lesson);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}