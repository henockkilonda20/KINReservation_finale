using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace KINReservation.Web.ViewModels
{
    public class SalleViewModel
    {
        [Required(ErrorMessage = "Le nom de la salle est requis.")]
        [Display(Name = "Nom de la Salle")]
        public required string NomSalle { get; set; }

        [Display(Name = "Description Détaillée")]
        public required string Description { get; set; }

        [Required(ErrorMessage = "La capacité maximale est requise.")]
        [Range(1, int.MaxValue, ErrorMessage = "La capacité doit être supérieure à zéro.")]
        [Display(Name = "Capacité Maximale (personnes)")]
        public int CapaciteMaximale { get; set; }

        [Display(Name = "Types d'Événements Supportés")]
        public required string TypeEvenement { get; set; }

        [Display(Name = "Équipements (séparés par des virgules)")]
        public string? Equipements { get; set; }

        [Required(ErrorMessage = "Le tarif journalier est requis.")]
        [Display(Name = "Tarif Journalier (USD)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le tarif doit être supérieur à zéro.")]
        public decimal TarifJournalierUSD { get; set; }

        [Display(Name = "Images de la Salle (Multiples)")]
        public required IFormFile[] FichiersImages { get; set; }
    }
}
