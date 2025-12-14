using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;
using KINReservation.Web.Services;

namespace KINReservation.Web.Areas.Entreprise.Controllers
{
    [Area("Entreprise")]
    public class SallesEntrepriseController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly FileService _fileService;

        public SallesEntrepriseController(ApplicationDbContext context, FileService fileService)
        {
            _dbContext = context;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index()
        {
            var entrepriseId = HttpContext.Session.GetInt32("EntrepriseID");
            
            if (entrepriseId == null)
            {
                return RedirectToAction("Login", "Compte");
            }

            var salles = await _dbContext.Salles
                .Where(s => s.EntrepriseID == entrepriseId.Value)
                .Include(s => s.Images)
                .Include(s => s.Reservations)
                .ToListAsync();

            return View(salles);
        }

        public IActionResult Creer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Creer(Salle salle, List<IFormFile> images, string equipements, string creneaux)
        {
            var entrepriseId = HttpContext.Session.GetInt32("EntrepriseID");
            
            if (entrepriseId == null)
            {
                return RedirectToAction("Login", "Compte");
            }

            if (ModelState.IsValid)
            {
                salle.EntrepriseID = entrepriseId.Value;
                salle.Equipements = equipements;
                // The Salle model does not contain 'CreneauxDisponibles'; skip assignment here or add the property to the model.
                salle.DateCreation = DateTime.Now;

                _dbContext.Add(salle);
                await _dbContext.SaveChangesAsync();

                // Upload des images
                if (images != null && images.Any())
                {
                    foreach (var image in images)
                    {
                        var fileName = await _fileService.SaveFileAsync(image, "salles");
                        
                        var imageSalle = new ImageSalle
                        {
                            SalleID = salle.SalleID,
                            CheminFichier = fileName ?? string.Empty,
                            EstPrincipale = images.IndexOf(image) == 0
                        };

                        _dbContext.Set<ImageSalle>().Add(imageSalle);
                    }

                    await _dbContext.SaveChangesAsync();
                }

                TempData["Success"] = "Salle créée avec succès!";
                return RedirectToAction(nameof(Index));
            }

            return View(salle);
        }

        public async Task<IActionResult> Modifier(int id)
        {
            var salle = await _dbContext.Salles
                .Include(s => s.Images)
                .FirstOrDefaultAsync(s => s.SalleID == id);

            if (salle == null)
            {
                return NotFound();
            }

            return View(salle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Modifier(int id, Salle salle, List<IFormFile> nouvellesImages) // CORRIGÉ ICI
        {
            if (id != salle.SalleID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _dbContext.Update(salle);
                    await _dbContext.SaveChangesAsync();

                    // Upload nouvelles images
                    if (nouvellesImages != null && nouvellesImages.Any())
                    {
                        foreach (var image in nouvellesImages)
                        {
                            var fileName = await _fileService.SaveFileAsync(image, "salles");
                            
                            var imageSalle = new ImageSalle
                            {
                                SalleID = salle.SalleID,
                                CheminFichier = fileName ?? string.Empty,
                                EstPrincipale = false
                            };

                            _dbContext.Set<ImageSalle>().Add(imageSalle);
                        }

                        await _dbContext.SaveChangesAsync();
                    }

                    TempData["Success"] = "Salle modifiée avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SalleExists(salle.SalleID))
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

            return View(salle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Supprimer(int id)
        {
            var salle = await _dbContext.Salles.FindAsync(id);
            
            if (salle != null)
            {
                salle.EstActive = false;
                _dbContext.Update(salle);
                await _dbContext.SaveChangesAsync();
                TempData["Success"] = "Salle désactivée avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SalleExists(int id)
        {
            return _dbContext.Salles.Any(e => e.SalleID == id);
        }
    }
}