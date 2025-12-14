using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Models;

namespace KINReservation.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Définition des DbSet pour chaque modèle
        public DbSet<Utilisateur> Utilisateurs { get; set; } = null!;
        public DbSet<Entreprise> Entreprises { get; set; } = null!;
        public DbSet<Salle> Salles { get; set; } = null!;
        public DbSet<ImageSalle> ImagesSalle { get; set; } = null!;
        public DbSet<Reservation> Reservations { get; set; } = null!;
        public DbSet<Paiement> Paiements { get; set; } = null!;
        public DbSet<Avis> Avis { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<Disponibilite> Disponibilite { get; set; } = null!;
        public DbSet<DocumentLegal> DocumentsLegaux { get; set; } = null!;
        public DbSet<Facture> Factures { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================================================
            // CONFIGURATION MINIMALE - UNIQUEMENT CE QUI EST NÉCESSAIRE
            // ================================================

            // 1. Contraintes CHECK pour Disponibilite (impossible avec annotations)
            modelBuilder.Entity<Disponibilite>(entity =>
            {
                entity.ToTable(tb => tb.HasCheckConstraint(
                    "CHK_Disponibilite_HeuresValides", 
                    "[HeureFin] > [HeureDebut]"));
                
                entity.ToTable(tb => tb.HasCheckConstraint(
                    "CHK_Disponibilite_DatesValides",
                    "[DateFin] IS NULL OR [DateFin] >= [DateDebut]"));
                
                // Index unique
                entity.HasIndex(d => new { d.SalleID, d.JourSemaine, d.DateDebut })
                    .IsUnique()
                    .HasFilter("[DateFin] IS NULL");
                
                // Conversion d'enum
                entity.Property(d => d.JourSemaine)
                    .HasConversion<int>();
            });

            // 2. Configuration des comportements de suppression (optionnel)
            // Décommentez si vous voulez Restrict au lieu de NoAction
            
            /*
            modelBuilder.Entity<Avis>()
                .HasOne(a => a.Salle)
                .WithMany(s => s.Avis)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Disponibilite>()
                .HasOne(d => d.Salle)
                .WithMany(s => s.Disponibilites)
                .OnDelete(DeleteBehavior.Restrict);
            */

            // 3. Index uniques
            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Entreprise>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Entreprise>()
                .HasIndex(e => e.RCCM)
                .IsUnique();

            // 4. Message - Configuration spécifique pour les deux collections
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Emetteur)
                .WithMany(u => u.MessagesEnvoyes)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Destinataire)
                .WithMany(u => u.MessagesRecus)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}