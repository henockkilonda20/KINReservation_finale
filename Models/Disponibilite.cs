using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KINReservation.Web.Models
{
    public class Disponibilite
    {
        [Key]
        public int DisponibiliteID { get; set; }
        
        [Required]
        public int SalleID { get; set; }
        
        [Required]
        public DayOfWeek JourSemaine { get; set; } // Lundi=1, Mardi=2, etc.
        
        [Required]
        public TimeSpan HeureDebut { get; set; }
        
        [Required]
        public TimeSpan HeureFin { get; set; }
        
        [Required]
        public bool EstDisponible { get; set; } = true;
        
        [MaxLength(500)]
        public required string Notes { get; set; } // Ex: "Fermé pour maintenance"
        
        public DateTime DateDebut { get; set; }
        
        public DateTime? DateFin { get; set; } // Null = récurrent
        
        public DateTime DateCreation { get; set; } = DateTime.Now;
        
        // Navigation properties
        [ForeignKey("SalleID")]
        public virtual required Salle Salle { get; set; }
    }
    
    // ENUM pour les jours (optionnel mais utile)
    public enum JourSemaine
    {
        Lundi = 1,
        Mardi = 2,
        Mercredi = 3,
        Jeudi = 4,
        Vendredi = 5,
        Samedi = 6,
        Dimanche = 7
    }
}