using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;

namespace KINReservation.Web.Areas.Administrateur.Controllers
{
    [Area("Administrateur")]
    public class UtilisateursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UtilisateursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Administrateur/Utilisateurs
        public async Task<IActionResult> Index()
        {
            // Exclure l'administrateur principal pour éviter une suppression accidentelle
            return View(await _context.Utilisateurs.Where(u => u.Role != "Administrateur").ToListAsync());
        }

        // GET: Administrateur/Utilisateurs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(m => m.UtilisateurID == id);
            if (utilisateur == null)
            {
                return NotFound();
            }

            return View(utilisateur);
        }

        // GET: Administrateur/Utilisateurs/Creer
        public IActionResult Creer()
        {
            return View();
        }

        // POST: Administrateur/Utilisateurs/Creer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Creer([Bind("Nom,Prenom,Email,Telephone,Role")] Utilisateur utilisateur)
        {
            if (ModelState.IsValid)
            {
                // NOTE: Dans une application réelle, le mot de passe doit être haché.
                // Pour la simulation, nous allons utiliser un mot de passe par défaut.
                utilisateur.MotDePasseHache = "MotDePasseParDefaut"; 
                utilisateur.DateCreation = DateTime.Now;
                _context.Add(utilisateur);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(utilisateur);
        }

        // GET: Administrateur/Utilisateurs/Modifier/5
        public async Task<IActionResult> Modifier(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
            {
                return NotFound();
            }
            return View(utilisateur);
        }

        // POST: Administrateur/Utilisateurs/Modifier/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Modifier(int id, [Bind("UtilisateurID,Nom,Prenom,Email,Telephone,Role,MotDePasseHache,DateCreation")] Utilisateur utilisateur)
        {
            if (id != utilisateur.UtilisateurID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(utilisateur);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UtilisateurExists(utilisateur.UtilisateurID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(utilisateur);
        }

        // GET: Administrateur/Utilisateurs/Supprimer/5
        public async Task<IActionResult> Supprimer(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(m => m.UtilisateurID == id);
            if (utilisateur == null)
            {
                return NotFound();
            }

            return View(utilisateur);
        }

        // POST: Administrateur/Utilisateurs/Supprimer/5
        [HttpPost, ActionName("Supprimer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmationSuppression(int id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur != null)
            {
                _context.Utilisateurs.Remove(utilisateur);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UtilisateurExists(int id)
        {
            return _context.Utilisateurs.Any(e => e.UtilisateurID == id);
        }
    }
}
