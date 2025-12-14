using System.ComponentModel.DataAnnotations;

namespace KINReservation.Web.ViewModels
{
    public class ReservationViewModel
    {
        public int SalleID { get; set; }
        public required string NomSalle { get; set; }

        [Required]
        [Display(Name = "Date de Début")]
        public DateTime DateEvenementDebut { get; set; }

        [Required]
        [Display(Name = "Date de Fin")]
        public DateTime DateEvenementFin { get; set; }

        [Required]
        [Display(Name = "Montant Total (USD)")]
        public decimal MontantTotalUSD { get; set; }

        [Required(ErrorMessage = "Le mode de paiement est requis.")]
        [Display(Name = "Mode de Paiement")]
        public required string MethodePaiement { get; set; } = string.Empty; // Mobile Money, Carte Bancaire, etc.

        [Display(Name = "Nom Complet du Client")]
        public required string NomClient { get; set; } = string.Empty; // Pour le formulaire détaillé

        [Display(Name = "Email du Client")]
        public required string EmailClient { get; set; } = string.Empty; // Pour le formulaire détaillé
    }
}
