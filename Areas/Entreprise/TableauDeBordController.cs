using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;

namespace KINReservation.Web.Areas.Entreprise.Controllers
{
    [Area("Entreprise")]
    public class TableauDeBordEntrepriseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TableauDeBordEntrepriseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Récupérer l'ID de l'entreprise depuis la session
            var entrepriseId = HttpContext.Session.GetInt32("EntrepriseID");
            
            if (entrepriseId == null)
            {
                return RedirectToAction("Login", "Compte");
            }

            var entreprise = await _context.Entreprises
                .Include(e => e.Salles)
                    .ThenInclude(s => s.Reservations)
                .Include(e => e.Salles)
                    .ThenInclude(s => s.Images)
                .FirstOrDefaultAsync(e => e.EntrepriseID == entrepriseId.Value);

            if (entreprise == null)
            {
                return NotFound();
            }

            // Statistiques
            var totalSalles = entreprise.Salles == null ? 0 : entreprise.Salles.Count(s => s.EstActive);
            var sallesDisponibles = entreprise.Salles == null ? 0 : entreprise.Salles.Count(s => s.EstActive && !(s.Reservations != null && s.Reservations.Any(r => r.DateReservation.Date == DateTime.Today && r.Statut == "Acceptée")));
            var reservationsMois = entreprise.Salles == null ? 0 : entreprise.Salles
                .Where(s => s.Reservations != null)
                .SelectMany(s => s.Reservations!)
                .Count(r => r.DateReservation.Month == DateTime.Now.Month);
            var revenusMois = entreprise.Salles == null ? 0 : entreprise.Salles
                .Where(s => s.Reservations != null)
                .SelectMany(s => s.Reservations!)
                .Where(r => r.DateReservation.Month == DateTime.Now.Month && r.Statut == "Acceptée")
                .Sum(r => r.MontantTotalUSD);
            var reservationsEnAttente = entreprise.Salles == null ? 0 : entreprise.Salles
                .Where(s => s.Reservations != null)
                .SelectMany(s => s.Reservations!)
                .Count(r => r.Statut == "En attente");

            ViewBag.TotalSalles = totalSalles;
            ViewBag.SallesDisponibles = sallesDisponibles;
            ViewBag.ReservationsMois = reservationsMois;
            ViewBag.RevenusMois = revenusMois;
            ViewBag.ReservationsEnAttente = reservationsEnAttente;

            return View(entreprise);
        }
    }
}