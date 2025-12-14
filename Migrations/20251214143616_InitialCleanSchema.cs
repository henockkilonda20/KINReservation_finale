using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KINReservation.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCleanSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Utilisateur",
                columns: table => new
                {
                    UtilisateurID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MotDePasseHache = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EstVerifie = table.Column<bool>(type: "bit", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateur", x => x.UtilisateurID);
                });

            migrationBuilder.CreateTable(
                name: "Entreprise",
                columns: table => new
                {
                    EntrepriseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilisateurID = table.Column<int>(type: "int", nullable: false),
                    NomCommercial = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RaisonSociale = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RCCM = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IDNAT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SecteurActivite = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AdresseSiege = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EstValidee = table.Column<bool>(type: "bit", nullable: false),
                    DateValidation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateInscription = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entreprise", x => x.EntrepriseID);
                    table.ForeignKey(
                        name: "FK_Entreprise_Utilisateur_UtilisateurID",
                        column: x => x.UtilisateurID,
                        principalTable: "Utilisateur",
                        principalColumn: "UtilisateurID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Message",
                columns: table => new
                {
                    MessageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmetteurID = table.Column<int>(type: "int", nullable: false),
                    DestinataireID = table.Column<int>(type: "int", nullable: false),
                    Sujet = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Contenu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateEnvoi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstLu = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Message", x => x.MessageID);
                    table.ForeignKey(
                        name: "FK_Message_Utilisateur_DestinataireID",
                        column: x => x.DestinataireID,
                        principalTable: "Utilisateur",
                        principalColumn: "UtilisateurID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Message_Utilisateur_EmetteurID",
                        column: x => x.EmetteurID,
                        principalTable: "Utilisateur",
                        principalColumn: "UtilisateurID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentLegal",
                columns: table => new
                {
                    DocumentLegalID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntrepriseID = table.Column<int>(type: "int", nullable: false),
                    TypeDocument = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CheminFichier = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DateDepot = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentLegal", x => x.DocumentLegalID);
                    table.ForeignKey(
                        name: "FK_DocumentLegal_Entreprise_EntrepriseID",
                        column: x => x.EntrepriseID,
                        principalTable: "Entreprise",
                        principalColumn: "EntrepriseID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Salle",
                columns: table => new
                {
                    SalleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntrepriseID = table.Column<int>(type: "int", nullable: false),
                    NomSalle = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CapaciteMaximale = table.Column<int>(type: "int", nullable: false),
                    TypeEvenement = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Equipements = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TarifJournalierUSD = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    EstActive = table.Column<bool>(type: "bit", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salle", x => x.SalleID);
                    table.ForeignKey(
                        name: "FK_Salle_Entreprise_EntrepriseID",
                        column: x => x.EntrepriseID,
                        principalTable: "Entreprise",
                        principalColumn: "EntrepriseID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Avis",
                columns: table => new
                {
                    AvisID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalleID = table.Column<int>(type: "int", nullable: false),
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<int>(type: "int", nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateAvis = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avis", x => x.AvisID);
                    table.ForeignKey(
                        name: "FK_Avis_Salle_SalleID",
                        column: x => x.SalleID,
                        principalTable: "Salle",
                        principalColumn: "SalleID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Avis_Utilisateur_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Utilisateur",
                        principalColumn: "UtilisateurID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Disponibilite",
                columns: table => new
                {
                    DisponibiliteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalleID = table.Column<int>(type: "int", nullable: false),
                    JourSemaine = table.Column<int>(type: "int", nullable: false),
                    HeureDebut = table.Column<TimeSpan>(type: "time", nullable: false),
                    HeureFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    EstDisponible = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DateDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disponibilite", x => x.DisponibiliteID);
                    table.CheckConstraint("CHK_Disponibilite_DatesValides", "[DateFin] IS NULL OR [DateFin] >= [DateDebut]");
                    table.CheckConstraint("CHK_Disponibilite_HeuresValides", "[HeureFin] > [HeureDebut]");
                    table.ForeignKey(
                        name: "FK_Disponibilite_Salle_SalleID",
                        column: x => x.SalleID,
                        principalTable: "Salle",
                        principalColumn: "SalleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ImageSalle",
                columns: table => new
                {
                    ImageSalleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalleID = table.Column<int>(type: "int", nullable: false),
                    CheminFichier = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EstPrincipale = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageSalle", x => x.ImageSalleID);
                    table.ForeignKey(
                        name: "FK_ImageSalle_Salle_SalleID",
                        column: x => x.SalleID,
                        principalTable: "Salle",
                        principalColumn: "SalleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reservation",
                columns: table => new
                {
                    ReservationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalleID = table.Column<int>(type: "int", nullable: false),
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    DateReservation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEvenementDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEvenementFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MontantTotalUSD = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservation", x => x.ReservationID);
                    table.ForeignKey(
                        name: "FK_Reservation_Salle_SalleID",
                        column: x => x.SalleID,
                        principalTable: "Salle",
                        principalColumn: "SalleID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reservation_Utilisateur_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Utilisateur",
                        principalColumn: "UtilisateurID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Facture",
                columns: table => new
                {
                    FactureID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationID = table.Column<int>(type: "int", nullable: false),
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    NumeroFacture = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateEmission = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontantTotalUSD = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CheminFichierPDF = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facture", x => x.FactureID);
                    table.ForeignKey(
                        name: "FK_Facture_Reservation_ReservationID",
                        column: x => x.ReservationID,
                        principalTable: "Reservation",
                        principalColumn: "ReservationID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Facture_Utilisateur_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Utilisateur",
                        principalColumn: "UtilisateurID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Paiement",
                columns: table => new
                {
                    PaiementID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationID = table.Column<int>(type: "int", nullable: false),
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    DatePaiement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontantPayeUSD = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MethodePaiement = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReferenceTransaction = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    StatutPaiement = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paiement", x => x.PaiementID);
                    table.ForeignKey(
                        name: "FK_Paiement_Reservation_ReservationID",
                        column: x => x.ReservationID,
                        principalTable: "Reservation",
                        principalColumn: "ReservationID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Paiement_Utilisateur_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Utilisateur",
                        principalColumn: "UtilisateurID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Avis_ClientID",
                table: "Avis",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Avis_SalleID",
                table: "Avis",
                column: "SalleID");

            migrationBuilder.CreateIndex(
                name: "IX_Disponibilite_SalleID_JourSemaine_DateDebut",
                table: "Disponibilite",
                columns: new[] { "SalleID", "JourSemaine", "DateDebut" },
                unique: true,
                filter: "[DateFin] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentLegal_EntrepriseID",
                table: "DocumentLegal",
                column: "EntrepriseID");

            migrationBuilder.CreateIndex(
                name: "IX_Entreprise_Email",
                table: "Entreprise",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entreprise_RCCM",
                table: "Entreprise",
                column: "RCCM",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entreprise_UtilisateurID",
                table: "Entreprise",
                column: "UtilisateurID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Facture_ClientID",
                table: "Facture",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Facture_ReservationID",
                table: "Facture",
                column: "ReservationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImageSalle_SalleID",
                table: "ImageSalle",
                column: "SalleID");

            migrationBuilder.CreateIndex(
                name: "IX_Message_DestinataireID",
                table: "Message",
                column: "DestinataireID");

            migrationBuilder.CreateIndex(
                name: "IX_Message_EmetteurID",
                table: "Message",
                column: "EmetteurID");

            migrationBuilder.CreateIndex(
                name: "IX_Paiement_ClientID",
                table: "Paiement",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Paiement_ReservationID",
                table: "Paiement",
                column: "ReservationID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservation_ClientID",
                table: "Reservation",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservation_SalleID",
                table: "Reservation",
                column: "SalleID");

            migrationBuilder.CreateIndex(
                name: "IX_Salle_EntrepriseID",
                table: "Salle",
                column: "EntrepriseID");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateur_Email",
                table: "Utilisateur",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Avis");

            migrationBuilder.DropTable(
                name: "Disponibilite");

            migrationBuilder.DropTable(
                name: "DocumentLegal");

            migrationBuilder.DropTable(
                name: "Facture");

            migrationBuilder.DropTable(
                name: "ImageSalle");

            migrationBuilder.DropTable(
                name: "Message");

            migrationBuilder.DropTable(
                name: "Paiement");

            migrationBuilder.DropTable(
                name: "Reservation");

            migrationBuilder.DropTable(
                name: "Salle");

            migrationBuilder.DropTable(
                name: "Entreprise");

            migrationBuilder.DropTable(
                name: "Utilisateur");
        }
    }
}
