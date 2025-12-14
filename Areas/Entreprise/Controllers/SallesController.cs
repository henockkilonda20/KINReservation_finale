using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;
using KINReservation.Web.ViewModels;

namespace KINReservation.Web.Areas.Entreprise.Controllers
{
    [Area("Entreprise")]
    public class SallesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SallesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Simuler l'ID de l'entreprise connectée
        private int GetEntrepriseId() => 1; // Remplacer par la logique d'authentification réelle

        // GET: Entreprise/Salles
        public async Task<IActionResult> Index()
        {
            var entrepriseId = GetEntrepriseId();
            var salles = await _context.Salles
                .Include(s => s.Images)
                .Where(s => s.EntrepriseID == entrepriseId)
                .ToListAsync();
            return View(salles);
        }

        // GET: Entreprise/Salles/Creer
        public IActionResult Creer()
        {
            return View();
        }

        // POST: Entreprise/Salles/Creer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Creer(SalleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var entreprise = await _context.Entreprises.FindAsync(GetEntrepriseId());
                if (entreprise == null)
                {
                    ModelState.AddModelError("", "Entreprise non trouvée.");
                    return View(model);
                }

                var salle = new Salle
                {
                    EntrepriseID = GetEntrepriseId(),
                    NomSalle = model.NomSalle,
                    Description = model.Description,
                    CapaciteMaximale = model.CapaciteMaximale,
                    TypeEvenement = model.TypeEvenement,
                    Equipements = model.Equipements!,
                    TarifJournalierUSD = model.TarifJournalierUSD,
                    EstActive = true,
                    Entreprise = entreprise,
                    Images = new List<ImageSalle>(),
                    Reservations = new List<Reservation>()
                };

                _context.Add(salle);
                await _context.SaveChangesAsync();

                // Gestion de l'upload des images (simulée)
                if (model.FichiersImages != null && model.FichiersImages.Any())
                {
                    foreach (var fichier in model.FichiersImages)
                    {
                        // Logique d'upload de fichier réelle requise ici
                        var cheminFichier = $"/uploads/salles/{salle.SalleID}/{fichier.FileName}";
                        var imageSalle = new ImageSalle
                        {
                            SalleID = salle.SalleID,
                            CheminFichier = cheminFichier,
                            EstPrincipale = (model.FichiersImages.ToList().IndexOf(fichier) == 0), // La première est principale
                            Salle = salle
                        };
                        _context.ImagesSalle.Add(imageSalle);
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Entreprise/Salles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salle = await _context.Salles
                .Include(s => s.Images)
                .FirstOrDefaultAsync(m => m.SalleID == id && m.EntrepriseID == GetEntrepriseId());
            
            if (salle == null)
            {
                return NotFound();
            }

            return View(salle);
        }

        // Les actions Modifier et Supprimer seraient implémentées de manière similaire
    }
}
