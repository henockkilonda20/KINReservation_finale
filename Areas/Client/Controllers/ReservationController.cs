using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web.Models;
using KINReservation.Web.ViewModels;

namespace KINReservation.Web.Areas.Client.Controllers
{
    [Area("Client")]
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Simuler l'ID du client connecté
        private int GetClientId() => 2; // Remplacer par la logique d'authentification réelle

        // GET: Client/Reservation/Creer
        public async Task<IActionResult> Creer(int salleId, DateTime dateDebut, DateTime dateFin)
        {
            var salle = await _context.Salles.FindAsync(salleId);
            var client = await _context.Utilisateurs.FindAsync(GetClientId());

            if (salle == null || client == null)
            {
                return NotFound();
            }


            // Calcul du montant total (très simplifié)
            var jours = (dateFin - dateDebut).TotalDays;
            var montant = (decimal)jours * salle.TarifJournalierUSD;

            var viewModel = new ReservationViewModel
            {
                SalleID = salleId,
                NomSalle = salle.NomSalle,
                DateEvenementDebut = dateDebut,
                DateEvenementFin = dateFin,
                MontantTotalUSD = montant,
                MethodePaiement = string.Empty,
                NomClient = client?.NomComplet ?? string.Empty,
                EmailClient = client?.Email ?? string.Empty
            };

            return View(viewModel);
        }

        // POST: Client/Reservation/Confirmer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmer(ReservationViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Créer la réservation
                var salle = await _context.Salles.FindAsync(model.SalleID);
                var client = await _context.Utilisateurs.FindAsync(GetClientId());

                if (salle == null || client == null)
                {
                    ModelState.AddModelError("", "Salle ou Client non trouvé.");
                    return View("Creer", model);
                }

                var reservation = new Reservation
                {
                    SalleID = model.SalleID,
                    ClientID = GetClientId(),
                    DateEvenementDebut = model.DateEvenementDebut,
                    DateEvenementFin = model.DateEvenementFin,
                    Statut = "En attente",
                    MontantTotalUSD = model.MontantTotalUSD,
                    Salle = salle,
                    Client = client,
                    Paiements = new List<Paiement>(),
                    Facture = null // Sera créé plus tard
                };
                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                // 2. Créer le paiement (simulé)
                // var client = await _context.Utilisateurs.FindAsync(GetClientId()); // Note: 'client' est déjà défini. On utilise le 'client' de la ligne 56.
                if (client == null)
                {
                    ModelState.AddModelError("", "Client non trouvé pour le paiement.");
                    return View("Creer", model);
                }

                var paiement = new Paiement
                {
                    ReservationID = reservation.ReservationID,
                    ClientID = GetClientId(),
                    MontantPayeUSD = model.MontantTotalUSD,
                    MethodePaiement = model.MethodePaiement,
                    ReferenceTransaction = Guid.NewGuid().ToString(),
                    StatutPaiement = "En attente", // En attente de la confirmation de l'API de paiement
                    Reservation = reservation,
                    Client = client
                };
                _context.Paiements.Add(paiement);
                await _context.SaveChangesAsync();

                // TODO: Simuler l'appel à l'API de paiement (Orange Money, M-Pesa, etc.)
                // Après l'appel, mettre à jour le statut du paiement à "Succès" ou "Échec"

                return RedirectToAction("Confirmation", new { id = reservation.ReservationID });
            }

            return View("Creer", model);
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Salle)
                .FirstOrDefaultAsync(r => r.ReservationID == id);

            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }
    }
}
