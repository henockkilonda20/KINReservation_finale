using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;

namespace KINReservation.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TableauDeBordController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TableauDeBordController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Statistiques globales
            var totalEntreprises = await _context.Entreprises.CountAsync(e => e.EstValidee);
            var entreprisesEnAttente = await _context.Entreprises.CountAsync(e => !e.EstValidee);
            var totalClients = await _context.Utilisateurs.CountAsync(u => u.Role == "Client");
            var totalReservations = await _context.Reservations
                .Where(r => r.DateReservation.Month == DateTime.Now.Month)
                .CountAsync();
            var revenusTotal = await _context.Reservations
                .Where(r => r.Statut == "Acceptée")
                .SumAsync(r => r.MontantTotalUSD);

            ViewBag.TotalEntreprises = totalEntreprises;
            ViewBag.EntreprisesEnAttente = entreprisesEnAttente;
            ViewBag.TotalClients = totalClients;
            ViewBag.TotalReservations = totalReservations;
            ViewBag.RevenusTotal = revenusTotal;

            return View();
        }
    }
}