using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;
using KINReservation.Web.ViewModels;
using System.Text;
using BCrypt.Net;
using System.IO;

namespace KINReservation.Web.Areas.Entreprise.Controllers
{
    [Area("Entreprise")]
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public InscriptionController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new InscriptionEntrepriseViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(InscriptionEntrepriseViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Création utilisateur
                var utilisateur = new Utilisateur
                {
                    Nom = model.Nom,
                    Prenom = model.Prenom,
                    Email = model.Email,
                    MotDePasseHache = BCrypt.Net.BCrypt.HashPassword(GenerateTemporaryPassword()),
                    Telephone = model.Telephone,
                    Role = "Entreprise",
                    DateCreation = DateTime.UtcNow,
                    EstVerifie = false
                };

                _context.Utilisateurs.Add(utilisateur);
                await _context.SaveChangesAsync();

                // 2. Création entreprise
                var entreprise = new Models.Entreprise
                {
                    UtilisateurID = utilisateur.UtilisateurID,
                    NomCommercial = model.NomCommercial,
                    RaisonSociale = model.RaisonSociale!,
                    RCCM = model.RCCM,
                    IDNAT = model.IDNAT,
                    SecteurActivite = model.SecteurActivite,
                    AdresseSiege = model.AdresseSiege,
                    Email = model.Email,
                    Telephone = model.Telephone,
                    Description = string.Empty,
                    EstValidee = false,
                    DateInscription = DateTime.UtcNow,
                    Utilisateur = utilisateur,
                    Salles = new List<Models.Salle>(),
                    DocumentsLegaux = new List<DocumentLegal>()
                };

                _context.Entreprises.Add(entreprise);
                await _context.SaveChangesAsync();

                // 3. Gestion des documents
                var docsPath = Path.Combine(_env.WebRootPath, "uploads/documents");
                Directory.CreateDirectory(docsPath);

                await SaveDocument(model.FichierRCCM, entreprise.EntrepriseID, "RCCM", docsPath);
                await SaveDocument(model.FichierIDNAT, entreprise.EntrepriseID, "IDNAT", docsPath);

                await transaction.CommitAsync();

                return RedirectToAction("Confirmation");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", $"Erreur lors de l'inscription : {ex.Message}");
                return View(model);
            }
        }

        private async Task SaveDocument(IFormFile file, int entrepriseId, string type, string path)
        {
            var fileName = $"{entrepriseId}_{type}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(path, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

                _context.DocumentsLegaux.Add(new DocumentLegal
                {
                    EntrepriseID = entrepriseId,
                    TypeDocument = type,
                    CheminFichier = $"/uploads/documents/{fileName}",
                    DateDepot = DateTime.UtcNow,
                    Entreprise = _context.Entreprises.Find(entrepriseId) // Assurez-vous que l'entreprise est chargée
                });
            await _context.SaveChangesAsync();
        }

        private static string GenerateTemporaryPassword()
        {
            const string chars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789!@$?_-";
            var sb = new StringBuilder();
            var rnd = new Random();

            for (int i = 0; i < 12; i++)
            {
                sb.Append(chars[rnd.Next(chars.Length)]);
            }

            return sb.ToString();
        }

        [HttpGet]
        public IActionResult Confirmation()
        {
            return View();
        }
    }
}
