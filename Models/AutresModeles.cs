using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KINReservation.Web.Models
{
    // 4. ImageSalle
    [Table("ImageSalle")]
    public class ImageSalle
    {
        [Key]
        public int ImageSalleID { get; set; }

        [Required]
        public int SalleID { get; set; }

        [Required]
        [StringLength(255)]
        public required string CheminFichier { get; set; }

        public bool EstPrincipale { get; set; } = false;

        [ForeignKey("SalleID")]
        public Salle? Salle { get; set; }
    }

    // 5. Reservation
    [Table("Reservation")]
    public class Reservation
    {
        [Key]
        public int ReservationID { get; set; }

        [Required]
        [ForeignKey("Salle")]
        public int SalleID { get; set; }

        [Required]
        [ForeignKey("Client")]
        public int ClientID { get; set; }

        public DateTime DateReservation { get; set; } = DateTime.Now;

        [Required]
        public DateTime DateEvenementDebut { get; set; }

        [Required]
        public DateTime DateEvenementFin { get; set; }

        [Required]
        [StringLength(50)]
        public string Statut { get; set; } = "En attente"; // Valeur par défaut

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MontantTotalUSD { get; set; }

        // Navigation properties
        public virtual Salle? Salle { get; set; }
        public virtual Utilisateur? Client { get; set; }
        public virtual ICollection<Paiement>? Paiements { get; set; }
        public virtual Facture? Facture { get; set; }
}

// 6. Paiement
 [Table("Paiement")]
    public class Paiement
    {
        [Key]
        public int PaiementID { get; set; }

        [Required]
        [ForeignKey("Reservation")]
        public int ReservationID { get; set; }

        [Required]
        [ForeignKey("Client")]
        public int ClientID { get; set; }

        public DateTime DatePaiement { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MontantPayeUSD { get; set; }

        [Required]
        [StringLength(100)]
        public string MethodePaiement { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ReferenceTransaction { get; set; }

        [Required]
        [StringLength(50)]
        public string StatutPaiement { get; set; } = "En attente";

        // Navigation properties
        public virtual Reservation? Reservation { get; set; }
        public virtual Utilisateur? Client { get; set; }
    }
    // 7. Avis
    [Table("Avis")]
    public class Avis
    {
        [Key]
        public int AvisID { get; set; }

        [Required]
        [ForeignKey("Salle")]
        public int SalleID { get; set; }

        [Required]
        [ForeignKey("Client")]
        public int ClientID { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5.")]
        public int Note { get; set; }

        public string? Commentaire { get; set; }

        public DateTime DateAvis { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Salle? Salle { get; set; }
        public virtual Utilisateur? Client { get; set; }
    }


    // 8. Message
    [Table("Message")]
    public class Message
    {
        [Key]
        public int MessageID { get; set; }

        [Required]
        public int EmetteurID { get; set; }

        [Required]
        public int DestinataireID { get; set; }

        [StringLength(255)]
        public string? Sujet { get; set; }

        [Required]
        public string? Contenu { get; set; }

        public DateTime DateEnvoi { get; set; } = DateTime.Now;

        public bool EstLu { get; set; } = false;

        // Propriétés de navigation
        [ForeignKey("EmetteurID")]
        [InverseProperty("MessagesEnvoyes")]
        public required Utilisateur Emetteur { get; set; }

        [ForeignKey("DestinataireID")]
        [InverseProperty("MessagesRecus")]
        public required Utilisateur Destinataire { get; set; }
    }

    // 9. DocumentLegal
    [Table("DocumentLegal")]
    public class DocumentLegal
    {
        [Key]
        public int DocumentLegalID { get; set; }

        [Required]
        public int EntrepriseID { get; set; }

        [Required]
        [StringLength(50)]
        public required string TypeDocument { get; set; } // RCCM, IDNAT, Autre

        [Required]
        [StringLength(255)]
        public required string CheminFichier { get; set; }

        public DateTime DateDepot { get; set; } = DateTime.Now;

        // Propriétés de navigation
        [ForeignKey("EntrepriseID")]
        public Entreprise? Entreprise { get; set; }
    }

    // 10. Facture
    [Table("Facture")]
    public class Facture
    {
        [Key]
        public int FactureID { get; set; }

        [Required]
        [ForeignKey("Reservation")]
        public int ReservationID { get; set; }

        [Required]
        [ForeignKey("Client")]
        public int ClientID { get; set; }

        [Required]
        [StringLength(100)]
        public string NumeroFacture { get; set; } = string.Empty;

        public DateTime DateEmission { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MontantTotalUSD { get; set; }

        [Required]
        [StringLength(255)]
        public string CheminFichierPDF { get; set; } = string.Empty;

        // Navigation properties
        public virtual Reservation? Reservation { get; set; }
        public virtual Utilisateur? Client { get; set; }
    }
}
