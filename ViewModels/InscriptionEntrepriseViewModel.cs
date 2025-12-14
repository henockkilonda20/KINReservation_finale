using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using KINReservation.Web.Attributes;

namespace KINReservation.Web.ViewModels
{
    public class InscriptionEntrepriseViewModel
    {
        // Informations Utilisateur
        [Required(ErrorMessage = "Le nom est requis.")]
        [Display(Name = "Nom")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "2-50 caractères")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est requis.")]
        [Display(Name = "Prénom")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "2-50 caractères")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis.")]
        [EmailAddress(ErrorMessage = "Format email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est requis.")]
        [Display(Name = "Téléphone")]
        [RegularExpression(@"^\+?[0-9\s\-]{10,15}$", ErrorMessage = "Format international requis")]
        public string Telephone { get; set; } = string.Empty;

        // Informations Entreprise
        [Required(ErrorMessage = "Le nom commercial est requis.")]
        [Display(Name = "Nom Commercial")]
        [StringLength(100, ErrorMessage = "Max 100 caractères")]
        public string NomCommercial { get; set; } = string.Empty;

        [Display(Name = "Raison Sociale (Optionnel)")]
        [StringLength(100, ErrorMessage = "Max 100 caractères")]
        public string? RaisonSociale { get; set; }

        [Required(ErrorMessage = "RCCM requis")]
        [Display(Name = "Numéro RCCM")]
        [RegularExpression(@"^[A-Z0-9\-]{10,20}$", ErrorMessage = "Format RCCM invalide")]
        public string RCCM { get; set; } = string.Empty;

        [Required(ErrorMessage = "IDNAT requis")]
        [Display(Name = "Numéro IDNAT")]
        [RegularExpression(@"^[0-9]{10,15}$", ErrorMessage = "10-15 chiffres")]
        public string IDNAT { get; set; } = string.Empty;

        [Required(ErrorMessage = "Secteur d'activité requis")]
        [Display(Name = "Secteur d'Activité")]
        public string SecteurActivite { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adresse requise")]
        [Display(Name = "Adresse du Siège")]
        [StringLength(200, ErrorMessage = "Max 200 caractères")]
        public string AdresseSiege { get; set; } = string.Empty;

        // Gestion des fichiers
        [Required(ErrorMessage = "Document RCCM requis")]
        [Display(Name = "RCCM (PDF)")]
        [DataType(DataType.Upload)]
        [AllowedExtensions(new[] { ".pdf" }, ErrorMessage = "PDF uniquement")]
        [MaxFileSize(5 * 1024 * 1024, ErrorMessage = "Max 5MB")]
        public IFormFile FichierRCCM { get; set; } = null!;

        [Required(ErrorMessage = "Document IDNAT requis")]
        [Display(Name = "IDNAT (PDF)")]
        [DataType(DataType.Upload)]
        [AllowedExtensions(new[] { ".pdf" }, ErrorMessage = "PDF uniquement")]
        [MaxFileSize(5 * 1024 * 1024, ErrorMessage = "Max 5MB")]
        public IFormFile FichierIDNAT { get; set; } = null!;
    }
}
