using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KINReservation.Web.Models
{
    [Table("Salle")]
    public class Salle
    {
        [Key]
        public int SalleID { get; set; }

        [Required]
        [ForeignKey("Entreprise")]
        public int EntrepriseID { get; set; }

        [Required(ErrorMessage = "Le nom de la salle est requis.")]
        [StringLength(255)]
        public string NomSalle { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "La capacité maximale est requise.")]
        [Range(1, int.MaxValue, ErrorMessage = "La capacité doit être supérieure à zéro.")]
        public int CapaciteMaximale { get; set; }

        [StringLength(255)]
        public string TypeEvenement { get; set; } = string.Empty;

        public string Equipements { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le tarif journalier est requis.")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TarifJournalierUSD { get; set; }

        public bool EstActive { get; set; } = true;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Entreprise? Entreprise { get; set; }
        public virtual ICollection<ImageSalle>? Images { get; set; }
        public virtual ICollection<Reservation>? Reservations { get; set; }
        public virtual ICollection<Avis>? Avis { get; set; }
        public virtual ICollection<Disponibilite>? Disponibilites { get; set; }
    }
}