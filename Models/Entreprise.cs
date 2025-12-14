using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KINReservation.Web.Models
{
    [Table("Entreprise")]
    public class Entreprise
    {
        [Key]
        public int EntrepriseID { get; set; }

        [Required]
        public int UtilisateurID { get; set; }

        [Required(ErrorMessage = "Le nom commercial est requis.")]
        [StringLength(255)]
        public required string NomCommercial { get; set; }

        [StringLength(255)]
        public required string RaisonSociale { get; set; }

        [Required(ErrorMessage = "Le numéro RCCM est requis.")]
        [StringLength(100)]
        public required string RCCM { get; set; }

        [Required(ErrorMessage = "Le numéro IDNAT est requis.")]
        [StringLength(100)]
        public required string IDNAT { get; set; }

        [StringLength(100)]
        public string? SecteurActivite { get; set; }

        [StringLength(255)]
        public required string AdresseSiege { get; set; }

        public bool EstValidee { get; set; } = false;

        public DateTime? DateValidation { get; set; }
        public DateTime DateInscription { get; set; } = DateTime.Now;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public required string Email { get; set; }
        
        [Phone]
        [MaxLength(20)]
        public required string Telephone { get; set; }

        public required string Description { get; set; }

    
        // Propriétés de navigation
        [ForeignKey("UtilisateurID")]
        public required Utilisateur Utilisateur { get; set; }
        public ICollection<Salle> Salles { get; set; } = new List<Salle>();
        public ICollection<DocumentLegal> DocumentsLegaux { get; set; } = new List<DocumentLegal>();
    }
}
