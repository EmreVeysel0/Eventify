using Eventify.Data;
using Eventify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eventify.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Event model)
        {
           // if (!ModelState.IsValid)
             //   return View(model);

            model.AvailableTickets = model.TotalTickets;
            _db.Events.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Събитието е създадено успешно!";
            return RedirectToAction("Ticket");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Event model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var ev = await _db.Events.FindAsync(model.Id);
            if (ev == null) return NotFound();

            ev.Name = model.Name;
            ev.Description = model.Description;
            ev.Date = model.Date;
            ev.Price = model.Price;
            ev.TotalTickets = model.TotalTickets;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Събитието е обновено.";
            return RedirectToAction("Tickets");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev != null)
            {
                _db.Events.Remove(ev);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Tickets");
        }

        public async Task<IActionResult> Tickets()
        {
            var tickets = await _db.Tickets
                .Include(t => t.Event)
                .Include(t => t.User)
                .OrderByDescending(t => t.PurchasedOn)
                .ToListAsync();

            return View(tickets);
        }
    }
}
