using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;

namespace KINReservation.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UtilisateursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UtilisateursController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string role = "")
        {
            var query = _context.Utilisateurs.AsQueryable();

            if (!string.IsNullOrEmpty(role))
            {
                query = query.Where(u => u.Role == role);
            }

            var utilisateurs = await query
                .ToListAsync();

            ViewBag.RoleFiltre = role;

            return View(utilisateurs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactiver(int id)
        {
            var rows = await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE Utilisateurs SET EstActif = 0 WHERE Id = {id}");

            if (rows > 0)
            {
                TempData["Success"] = "Utilisateur désactivé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activer(int id)
        {
            var rows = await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE Utilisateurs SET EstActif = 1 WHERE Id = {id}");

            if (rows > 0)
            {
                TempData["Success"] = "Utilisateur activé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}