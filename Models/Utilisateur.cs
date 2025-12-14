using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KINReservation.Web.Models
{
    [Table("Utilisateur")]
    public class Utilisateur
    {
        [Key]
        public int UtilisateurID { get; set; }

        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(100)]
        public required string Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est requis.")]
        [StringLength(100)]
        public required string Prenom { get; set; }

        [Required(ErrorMessage = "L'email est requis.")]
        [EmailAddress]
        [StringLength(255)]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Le mot de passe est requis.")]
        [StringLength(255)]
        public required string MotDePasseHache { get; set; }

        [StringLength(50)]
        public required string Telephone { get; set; }

        [Required(ErrorMessage = "Le rôle est requis.")]
        [StringLength(50)]
        public required string Role { get; set; } // Administrateur, Entreprise, Client

        public bool EstVerifie { get; set; } = false;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        [NotMapped]
        public string NomComplet => $"{Prenom} {Nom}";

        // Propriétés de navigation
        public Entreprise? Entreprise { get; set; }
        public ICollection<Reservation> ReservationsClient { get; set; } = new List<Reservation>();
        public ICollection<Avis>? Avis { get; set; }
        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
        public ICollection<Message> MessagesEnvoyes { get; set; } = new List<Message>();
        public ICollection<Message> MessagesRecus { get; set; } = new List<Message>();
    }
}
