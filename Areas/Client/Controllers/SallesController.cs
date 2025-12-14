using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

namespace KINReservation.Web.Areas.Client.Controllers
{
    [Area("Client")]
    public class SallesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SallesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Client/Salles/Recherche
        public async Task<IActionResult> Recherche(string? typeEvenement, int? capaciteMin)
        {
            var salles = _context.Salles
                .Include(s => s.Entreprise)
                .Include(s => s.Images)
                .Include(s => s.Avis)
                .Where(s => s.EstActive && s.Entreprise!.EstValidee);

            if (!string.IsNullOrWhiteSpace(typeEvenement))
            {
                salles = salles.Where(s => s.TypeEvenement.Contains(typeEvenement));
            }

            if (capaciteMin.HasValue)
            {
                salles = salles.Where(s => s.CapaciteMaximale >= capaciteMin.Value);
            }

            var listeSalles = await salles.ToListAsync();
            return View(listeSalles);
        }

        // GET: Client/Salles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var salle = await _context.Salles
                .Include(s => s.Entreprise)
                .Include(s => s.Images)
                .Include(s => s.Avis!) // <-- Ajout de l'opérateur null-forcing
                .ThenInclude(a => a.Client) // <-- Suppression du cast problématique
                .FirstOrDefaultAsync(m => m.SalleID == id && m.EstActive && m.Entreprise!.EstValidee) ;

            if (salle is null)
            {
                return NotFound();
            }

            // Gestion sécurisée des avis
            var avis = salle.Avis?.AsEnumerable() ?? Enumerable.Empty<Avis>();
            ViewBag.NoteMoyenne = avis.Any() 
                ? avis.Average(a => a.Note) 
                : 0;

            return View(salle);
        }
    }
}
