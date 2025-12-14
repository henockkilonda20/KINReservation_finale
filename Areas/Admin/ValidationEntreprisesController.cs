using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Services;

namespace KINReservation.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ValidationEntreprisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public ValidationEntreprisesController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            var entreprises = await _context.Entreprises
                .Include(e => e.Utilisateur)
                .Include(e => e.DocumentsLegaux)
                .Where(e => !e.EstValidee)
                .OrderByDescending(e => e.DateInscription)
                .ToListAsync();

            return View(entreprises);
        }

        public async Task<IActionResult> Details(int id)
        {
            var entreprise = await _context.Entreprises
                .Include(e => e.Utilisateur)
                .Include(e => e.DocumentsLegaux)
                .FirstOrDefaultAsync(e => e.EntrepriseID == id);

            if (entreprise == null)
            {
                return NotFound();
            }

            return View(entreprise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Valider(int id)
        {
            var entreprise = await _context.Entreprises
                .Include(e => e.Utilisateur)
                .FirstOrDefaultAsync(e => e.EntrepriseID == id);

            if (entreprise != null)
            {
                entreprise.EstValidee = true;
                entreprise.DateValidation = DateTime.Now;
                _context.Update(entreprise);
                await _context.SaveChangesAsync();

                // Envoyer un email de confirmation
                await _emailService.SendEmailAsync(
                    entreprise.Utilisateur.Email,
                    "Compte validé - KIN Reservation",
                    $"Bonjour {entreprise.Utilisateur.Email},\n\nVotre compte a été validé avec succès. Vous pouvez maintenant vous connecter et ajouter vos salles."
                );

                TempData["Success"] = "Entreprise validée avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rejeter(int id, string motif)
        {
            var entreprise = await _context.Entreprises
                .Include(e => e.Utilisateur)
                .FirstOrDefaultAsync(e => e.EntrepriseID == id);

            if (entreprise != null)
            {
                // Envoyer un email de rejet
                await _emailService.SendEmailAsync(
                    entreprise.Utilisateur.Email,
                    "Demande refusée - KIN Reservation",
                    $"Bonjour {entreprise.Utilisateur.Email},\n\nVotre demande d'inscription a été refusée pour la raison suivante:\n{motif}"
                );

                // Supprimer l'entreprise et l'utilisateur
                _context.Entreprises.Remove(entreprise);
                _context.Utilisateurs.Remove(entreprise.Utilisateur);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Entreprise rejetée.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}