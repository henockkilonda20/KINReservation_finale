using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;

namespace KINReservation.Web.Areas.Administrateur.Controllers
{
    [Area("Administrateur")]
    public class EntreprisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EntreprisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Administrateur/Entreprises/Validation
        public async Task<IActionResult> Validation()
        {
            var entreprisesAValider = await _context.Entreprises
                .Include(e => e.Utilisateur)
                .Include(e => e.DocumentsLegaux)
                .Where(e => !e.EstValidee)
                .ToListAsync();
            
            return View(entreprisesAValider);
        }

        // GET: Administrateur/Entreprises/DetailsValidation/5
        public async Task<IActionResult> DetailsValidation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entreprise = await _context.Entreprises
                .Include(e => e.Utilisateur)
                .Include(e => e.DocumentsLegaux)
                .FirstOrDefaultAsync(m => m.EntrepriseID == id);

            if (entreprise == null)
            {
                return NotFound();
            }

            return View(entreprise);
        }

        // POST: Administrateur/Entreprises/Valider/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Valider(int id)
        {
            var entreprise = await _context.Entreprises.FindAsync(id);
            if (entreprise == null)
            {
                return NotFound();
            }

            entreprise.EstValidee = true;
            entreprise.DateValidation = DateTime.Now;
            _context.Update(entreprise);
            await _context.SaveChangesAsync();

            // TODO: Envoyer un email de confirmation à l'entreprise

            return RedirectToAction(nameof(Validation));
        }

        // POST: Administrateur/Entreprises/Refuser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refuser(int id)
        {
            // Dans un scénario réel, on pourrait ajouter une raison de refus.
            // Pour l'instant, nous allons simplement supprimer l'entreprise et son utilisateur.
            var entreprise = await _context.Entreprises
                .Include(e => e.Utilisateur)
                .FirstOrDefaultAsync(e => e.EntrepriseID == id);

            if (entreprise == null)
            {
                return NotFound();
            }

            var utilisateur = entreprise.Utilisateur;

            // Suppression des documents légaux associés
            var documents = await _context.DocumentsLegaux.Where(d => d.EntrepriseID == id).ToListAsync();
            _context.DocumentsLegaux.RemoveRange(documents);

            _context.Entreprises.Remove(entreprise);
            if (utilisateur != null)
            {
                _context.Utilisateurs.Remove(utilisateur);
            }

            await _context.SaveChangesAsync();

            // TODO: Envoyer un email de refus à l'entreprise

            return RedirectToAction(nameof(Validation));
        }
    }
}
