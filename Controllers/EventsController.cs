using Eventify.Data;
using Eventify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eventify.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public EventsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _db.Events.ToListAsync();
            return View(events);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Buy(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            if (ev.AvailableTickets <= 0)
            {
                TempData["Error"] = "Няма налични билети за това събитие.";
                return RedirectToAction("Details", new { id });
            }

            var userId = _userManager.GetUserId(User)!;

            var ticket = new Ticket
            {
                EventId = ev.Id,
                UserId = userId,
                PurchasedOn = DateTime.UtcNow
            };

            ev.AvailableTickets--;
            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Билетът е закупен успешно!";
            return RedirectToAction("Details", new { id });
        }
    }
}
