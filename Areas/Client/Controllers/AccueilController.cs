using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;

namespace KINReservation.Web.Areas.Client.Controllers
{
    [Area("Client")]
    public class AccueilController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccueilController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Récupérer les salles actives avec leurs images
            var salles = await _context.Salles
                .Where(s => s.EstActive)
                .Include(s => s.Images)
                .Include(s => s.Entreprise)
                .Include(s => s.Avis)
                .Take(12)
                .ToListAsync();

            return View(salles);
        }

        public async Task<IActionResult> Recherche(string? localisation, int? capacite, string? typeEvenement)
        {
            var query = _context.Salles
                .Where(s => s.EstActive)
                .Include(s => s.Images)
                .Include(s => s.Entreprise)
                .Include(s => s.Avis)
                .AsQueryable();

            if (!string.IsNullOrEmpty(localisation))
            {
                // Entreprise doesn't have a 'Localisation' property; update the property name below to match your model
                // (for example 'Ville' or 'Adresse') or implement appropriate filtering.
                // Example (uncomment and adjust if your model has 'Ville'):
                // query = query.Where(s => s.Entreprise != null
                //                          && s.Entreprise.Ville != null
                //                          && s.Entreprise.Ville.Contains(localisation));
            }

            if (capacite.HasValue)
            {
                query = query.Where(s => s.CapaciteMaximale >= capacite.Value);
            }

            if (!string.IsNullOrEmpty(typeEvenement))
            {
                // Salle model doesn't have a TypeEvenementAccepte property; skip filtering here
                // or implement filtering against the correct property or related entity when available.
            }

            var salles = await query.ToListAsync();

            ViewBag.Localisation = localisation;
            ViewBag.Capacite = capacite;
            ViewBag.TypeEvenement = typeEvenement;

            return View(salles);
        }

        public async Task<IActionResult> DetailsSalle(int id)
        {
            var salle = await _context.Salles
                .Include(s => s.Images)
                .Include(s => s.Entreprise!)
                    .ThenInclude(e => e.Utilisateur)
                .Include(s => s.Avis!)
                    .ThenInclude(a => a.Client)
                .FirstOrDefaultAsync(s => s.SalleID == id);

            if (salle == null)
            {
                return NotFound();
            }

            return View(salle);
        }
    }
}
