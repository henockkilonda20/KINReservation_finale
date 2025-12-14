using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;

namespace KINReservation.Web.Areas.Entreprise.Controllers
{
    [Area("Entreprise")]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var entrepriseId = HttpContext.Session.GetInt32("EntrepriseID");
            
            if (entrepriseId == null)
            {
                return RedirectToAction("Login", "Compte");
            }

            int entrepriseIdValue = entrepriseId.Value;
            
            var reservations = await _context.Reservations
                .Include(r => r.Salle)
                .ThenInclude(s => s!.Entreprise)
                .Include(r => r.Client)
                .Where(r => r.Salle != null && r.Salle.EntrepriseID == entrepriseIdValue)
                .OrderByDescending(r => r.DateReservation)
                .ToListAsync();

            return View(reservations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accepter(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            
            if (reservation != null)
            {
                reservation.Statut = "Acceptée";
                _context.Update(reservation);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Réservation acceptée avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refuser(int id, string motif)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            
            if (reservation != null)
            {
                reservation.Statut = "Refusée";
                _context.Update(reservation);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Réservation refusée.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}