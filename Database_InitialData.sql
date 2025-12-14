-- ============================================================
-- Script d'initialisation de la base de données KIN Reservation
-- Ce script crée des données de démonstration pour tester l'application
-- ============================================================

USE KINReservationDB;
GO

-- ============================================================
-- 1. CRÉATION DES UTILISATEURS
-- ============================================================

-- Administrateur
IF NOT EXISTS (SELECT * FROM Utilisateur WHERE Email = 'admin@kinreservation.com')
BEGIN
    INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
    VALUES ('Admin', 'Système', 'admin@kinreservation.com', '+243999000001',
            'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
            'Admin', 1, GETDATE());
    PRINT 'Utilisateur Admin créé';
END

-- Entreprises
IF NOT EXISTS (SELECT * FROM Utilisateur WHERE Email = 'contact@memling.cd')
BEGIN
    INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
    VALUES ('Memling', 'Hotel', 'contact@memling.cd', '+243999123456',
            'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
            'Entreprise', 1, GETDATE());
    PRINT 'Utilisateur Hotel Memling créé';
END

IF NOT EXISTS (SELECT * FROM Utilisateur WHERE Email = 'info@pullman.cd')
BEGIN
    INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
    VALUES ('Pullman', 'Grand Hotel', 'info@pullman.cd', '+243999234567',
            'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
            'Entreprise', 1, GETDATE());
    PRINT 'Utilisateur Pullman Grand Hotel créé';
END

IF NOT EXISTS (SELECT * FROM Utilisateur WHERE Email = 'contact@fleuvecongo.cd')
BEGIN
    INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
    VALUES ('Fleuve', 'Congo Hotel', 'contact@fleuvecongo.cd', '+243999345678',
            'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
            'Entreprise', 1, GETDATE());
    PRINT 'Utilisateur Fleuve Congo Hotel créé';
END

-- Clients
IF NOT EXISTS (SELECT * FROM Utilisateur WHERE Email = 'jean@example.com')
BEGIN
    INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
    VALUES ('Mukendi', 'Jean', 'jean@example.com', '+243999456789',
            'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
            'Client', 1, GETDATE());
    PRINT 'Client Jean Mukendi créé';
END

IF NOT EXISTS (SELECT * FROM Utilisateur WHERE Email = 'marie@example.com')
BEGIN
    INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
    VALUES ('Kalala', 'Marie', 'marie@example.com', '+243999567890',
            'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
            'Client', 1, GETDATE());
    PRINT 'Client Marie Kalala créé';
END

IF NOT EXISTS (SELECT * FROM Utilisateur WHERE Email = 'paul@example.com')
BEGIN
    INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
    VALUES ('Tshisekedi', 'Paul', 'paul@example.com', '+243999678901',
            'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
            'Client', 1, GETDATE());
    PRINT 'Client Paul Tshisekedi créé';
END

GO

-- ============================================================
-- 2. CRÉATION DES ENTREPRISES
-- ============================================================

DECLARE @MemlingUserID INT = (SELECT UtilisateurID FROM Utilisateur WHERE Email = 'contact@memling.cd');
DECLARE @PullmanUserID INT = (SELECT UtilisateurID FROM Utilisateur WHERE Email = 'info@pullman.cd');
DECLARE @FleuveUserID INT = (SELECT UtilisateurID FROM Utilisateur WHERE Email = 'contact@fleuvecongo.cd');

IF NOT EXISTS (SELECT * FROM Entreprise WHERE NumeroRCCM = 'CD/KIN/RCCM/21-A-12345')
BEGIN
    INSERT INTO Entreprise (UtilisateurID, NomEntreprise, EmailProfessionnel, Telephone, Adresse,
                           NumeroRCCM, NumeroIDNAT, SecteurActivite, Description, EstValidee, 
                           DateValidation, DateInscription)
    VALUES (@MemlingUserID, 'Hotel Memling', 'contact@memling.cd', '+243999123456',
            'Avenue des Aviateurs 20, Gombe, Kinshasa',
            'CD/KIN/RCCM/21-A-12345', 'A 1234567 X', 'Hôtellerie',
            'Hôtel 5 étoiles situé au cœur de Kinshasa',
            1, GETDATE(), GETDATE());
    PRINT 'Entreprise Hotel Memling créée';
END

IF NOT EXISTS (SELECT * FROM Entreprise WHERE NumeroRCCM = 'CD/KIN/RCCM/22-B-23456')
BEGIN
    INSERT INTO Entreprise (UtilisateurID, NomEntreprise, EmailProfessionnel, Telephone, Adresse,
                           NumeroRCCM, NumeroIDNAT, SecteurActivite, Description, EstValidee,
                           DateValidation, DateInscription)
    VALUES (@PullmanUserID, 'Pullman Grand Hotel', 'info@pullman.cd', '+243999234567',
            'Boulevard du 30 Juin, Gombe, Kinshasa',
            'CD/KIN/RCCM/22-B-23456', 'A 2345678 Y', 'Hôtellerie',
            'Hôtel international de luxe avec salles de réception prestigieuses',
            1, GETDATE(), GETDATE());
    PRINT 'Entreprise Pullman Grand Hotel créée';
END

IF NOT EXISTS (SELECT * FROM Entreprise WHERE NumeroRCCM = 'CD/KIN/RCCM/23-C-34567')
BEGIN
    INSERT INTO Entreprise (UtilisateurID, NomEntreprise, EmailProfessionnel, Telephone, Adresse,
                           NumeroRCCM, NumeroIDNAT, SecteurActivite, Description, EstValidee,
                           DateValidation, DateInscription)
    VALUES (@FleuveUserID, 'Fleuve Congo Hotel', 'contact@fleuvecongo.cd', '+243999345678',
            'Avenue Ngaliema, Ngaliema, Kinshasa',
            'CD/KIN/RCCM/23-C-34567', 'A 3456789 Z', 'Hôtellerie',
            'Hôtel avec vue panoramique sur le fleuve Congo',
            1, GETDATE(), GETDATE());
    PRINT 'Entreprise Fleuve Congo Hotel créée';
END

GO

-- ============================================================
-- 3. CRÉATION DES SALLES
-- ============================================================

DECLARE @MemlingEntrepriseID INT = (SELECT EntrepriseID FROM Entreprise WHERE NumeroRCCM = 'CD/KIN/RCCM/21-A-12345');
DECLARE @PullmanEntrepriseID INT = (SELECT EntrepriseID FROM Entreprise WHERE NumeroRCCM = 'CD/KIN/RCCM/22-B-23456');
DECLARE @FleuveEntrepriseID INT = (SELECT EntrepriseID FROM Entreprise WHERE NumeroRCCM = 'CD/KIN/RCCM/23-C-34567');

-- Salles Hotel Memling
IF NOT EXISTS (SELECT * FROM Salle WHERE NomSalle = 'Grande Salle de Conférence' AND EntrepriseID = @MemlingEntrepriseID)
BEGIN
    INSERT INTO Salle (EntrepriseID, NomSalle, Localisation, Description, CapaciteMaximale,
                      TypeEvenementAccepte, Equipements, Amenagements, TarifJournalierUSD,
                      CreneauxDisponibles, EstActive, DateCreation)
    VALUES (@MemlingEntrepriseID, 'Grande Salle de Conférence', 'Gombe, Kinshasa',
            'Salle moderne équipée pour conférences et séminaires. Climatisation, projecteur 4K, son de qualité professionnelle.',
            200, 'Conférence,Séminaire,Réunion',
            '["Projecteur 4K","Climatisation","Système audio professionnel","Microphones","Wi-Fi haut débit","Écran géant"]',
            '["Tables modulables","Chaises confortables","Podium","Tableau blanc","Espace café"]',
            850.00,
            '{"Lun-Ven":"8h-18h","Sam":"9h-17h"}',
            1, GETDATE());
    PRINT 'Salle Grande Salle de Conférence créée';
END

IF NOT EXISTS (SELECT * FROM Salle WHERE NomSalle = 'Salle de Conférence A' AND EntrepriseID = @MemlingEntrepriseID)
BEGIN
    INSERT INTO Salle (EntrepriseID, NomSalle, Localisation, Description, CapaciteMaximale,
                      TypeEvenementAccepte, Equipements, Amenagements, TarifJournalierUSD,
                      CreneauxDisponibles, EstActive, DateCreation)
    VALUES (@MemlingEntrepriseID, 'Salle de Conférence A', 'Gombe, Kinshasa',
            'Salle moderne équipée pour conférences et séminaires',
            100, 'Conférence,Séminaire',
            '["Projecteur","Climatisation","Système audio","Wi-Fi"]',
            '["Tables","Chaises","Tableau"]',
            450.00,
            '{"Lun-Ven":"8h-18h","Sam":"9h-17h"}',
            1, GETDATE());
    PRINT 'Salle de Conférence A créée';
END

-- Salles Pullman Grand Hotel
IF NOT EXISTS (SELECT * FROM Salle WHERE NomSalle = 'Salle de Banquet Royale' AND EntrepriseID = @PullmanEntrepriseID)
BEGIN
    INSERT INTO Salle (EntrepriseID, NomSalle, Localisation, Description, CapaciteMaximale,
                      TypeEvenementAccepte, Equipements, Amenagements, TarifJournalierUSD,
                      CreneauxDisponibles, EstActive, DateCreation)
    VALUES (@PullmanEntrepriseID, 'Salle de Banquet Royale', 'Gombe, Kinshasa',
            'Espace luxueux pour mariages et événements spéciaux avec décoration incluse',
            300, 'Mariage,Anniversaire,Gala',
            '["Décoration incluse","Éclairage ambiance","Système audio/vidéo","Climatisation","Traiteur disponible"]',
            '["Tables rondes","Chaises élégantes","Scène","Piste de danse","Espace cocktail"]',
            1200.00,
            '{"Tous les jours":"10h-23h"}',
            1, GETDATE());
    PRINT 'Salle de Banquet Royale créée';
END

IF NOT EXISTS (SELECT * FROM Salle WHERE NomSalle = 'Salle de Banquet' AND EntrepriseID = @PullmanEntrepriseID)
BEGIN
    INSERT INTO Salle (EntrepriseID, NomSalle, Localisation, Description, CapaciteMaximale,
                      TypeEvenementAccepte, Equipements, Amenagements, TarifJournalierUSD,
                      CreneauxDisponibles, EstActive, DateCreation)
    VALUES (@PullmanEntrepriseID, 'Salle de Banquet', 'Gombe, Kinshasa',
            'Espace luxueux pour mariages et événements spéciaux',
            200, 'Mariage,Anniversaire',
            '["Décoration","Éclairage","Audio/vidéo","Climatisation"]',
            '["Tables rondes","Chaises","Scène","Piste de danse"]',
            850.00,
            '{"Tous les jours":"10h-23h"}',
            1, GETDATE());
    PRINT 'Salle de Banquet créée';
END

-- Salles Fleuve Congo Hotel
IF NOT EXISTS (SELECT * FROM Salle WHERE NomSalle = 'Salle de Réunion Executive' AND EntrepriseID = @FleuveEntrepriseID)
BEGIN
    INSERT INTO Salle (EntrepriseID, NomSalle, Localisation, Description, CapaciteMaximale,
                      TypeEvenementAccepte, Equipements, Amenagements, TarifJournalierUSD,
                      CreneauxDisponibles, EstActive, DateCreation)
    VALUES (@FleuveEntrepriseID, 'Salle de Réunion Executive', 'Ngaliema, Kinshasa',
            'Salle intime pour réunions d affaires avec écran interactif et visioconférence',
            50, 'Réunion,Formation',
            '["Écran interactif","Visioconférence HD","Wi-Fi premium","Climatisation","Tableau blanc"]',
            '["Tables en U","Chaises executive","Espace pause café","Paperboard"]',
            350.00,
            '{"Lun-Ven":"7h-20h","Sam":"9h-18h"}',
            1, GETDATE());
    PRINT 'Salle de Réunion Executive créée';
END

IF NOT EXISTS (SELECT * FROM Salle WHERE NomSalle = 'Salle de Réunion B' AND EntrepriseID = @FleuveEntrepriseID)
BEGIN
    INSERT INTO Salle (EntrepriseID, NomSalle, Localisation, Description, CapaciteMaximale,
                      TypeEvenementAccepte, Equipements, Amenagements, TarifJournalierUSD,
                      CreneauxDisponibles, EstActive, DateCreation)
    VALUES (@FleuveEntrepriseID, 'Salle de Réunion B', 'Ngaliema, Kinshasa',
            'Salle intime pour réunions d affaires',
            35, 'Réunion',
            '["Écran","Wi-Fi","Climatisation","Tableau"]',
            '["Tables","Chaises","Espace café"]',
            250.00,
            '{"Lun-Ven":"7h-20h"}',
            1, GETDATE());
    PRINT 'Salle de Réunion B créée';
END

GO

-- ============================================================
-- 4. CRÉATION DES RÉSERVATIONS DE DÉMONSTRATION
-- ============================================================

DECLARE @ClientJeanID INT = (SELECT UtilisateurID FROM Utilisateur WHERE Email = 'jean@example.com');
DECLARE @ClientMarieID INT = (SELECT UtilisateurID FROM Utilisateur WHERE Email = 'marie@example.com');
DECLARE @ClientPaulID INT = (SELECT UtilisateurID FROM Utilisateur WHERE Email = 'paul@example.com');

DECLARE @SalleConferenceID INT = (SELECT TOP 1 SalleID FROM Salle WHERE NomSalle = 'Salle de Conférence A');
DECLARE @SalleBanquetID INT = (SELECT TOP 1 SalleID FROM Salle WHERE NomSalle = 'Salle de Banquet');
DECLARE @SalleReunionID INT = (SELECT TOP 1 SalleID FROM Salle WHERE NomSalle = 'Salle de Réunion B');

-- Réservation confirmée
IF NOT EXISTS (SELECT * FROM Reservation WHERE ClientID = @ClientJeanID AND SalleID = @SalleConferenceID)
BEGIN
    INSERT INTO Reservation (SalleID, ClientID, DateReservation, DateEvenementDebut, DateEvenementFin,
                            Statut, MontantTotalUSD)
    VALUES (@SalleConferenceID, @ClientJeanID, GETDATE()-5, '2025-12-15 14:00', '2025-12-15 18:00',
            'Acceptée', 450.00);
    PRINT 'Réservation Jean Mukendi créée';
END

-- Réservation en attente
IF NOT EXISTS (SELECT * FROM Reservation WHERE ClientID = @ClientMarieID AND SalleID = @SalleBanquetID)
BEGIN
    INSERT INTO Reservation (SalleID, ClientID, DateReservation, DateEvenementDebut, DateEvenementFin,
                            Statut, MontantTotalUSD)
    VALUES (@SalleBanquetID, @ClientMarieID, GETDATE()-2, '2025-12-20 10:00', '2025-12-20 22:00',
            'En attente', 850.00);
    PRINT 'Réservation Marie Kalala créée';
END

-- Réservation confirmée
IF NOT EXISTS (SELECT * FROM Reservation WHERE ClientID = @ClientPaulID AND SalleID = @SalleReunionID)
BEGIN
    INSERT INTO Reservation (SalleID, ClientID, DateReservation, DateEvenementDebut, DateEvenementFin,
                            Statut, MontantTotalUSD)
    VALUES (@SalleReunionID, @ClientPaulID, GETDATE()-7, '2025-12-18 08:00', '2025-12-18 17:00',
            'Acceptée', 250.00);
    PRINT 'Réservation Paul Tshisekedi créée';
END

GO

-- ============================================================
-- 5. CRÉATION DES FACTURES
-- ============================================================

DECLARE @Reservation1ID INT = (SELECT TOP 1 ReservationID FROM Reservation WHERE Statut = 'Acceptée' ORDER BY DateReservation);
DECLARE @Client1ID INT = (SELECT ClientID FROM Reservation WHERE ReservationID = @Reservation1ID);

IF NOT EXISTS (SELECT * FROM Facture WHERE ReservationID = @Reservation1ID)
BEGIN
    INSERT INTO Facture (ReservationID, ClientID, NumeroFacture, DateEmission, MontantTotalUSD, CheminFichierPDF)
    VALUES (@Reservation1ID, @Client1ID, 'FAC-2025-001', GETDATE(), 450.00, '/uploads/factures/FAC-2025-001.pdf');
    PRINT 'Facture FAC-2025-001 créée';
END

GO

-- ============================================================
-- 6. CRÉATION DES AVIS
-- ============================================================

DECLARE @ClientJeanID2 INT = (SELECT UtilisateurID FROM Utilisateur WHERE Email = 'jean@example.com');
DECLARE @SalleConf ID2 INT = (SELECT TOP 1 SalleID FROM Salle WHERE NomSalle LIKE '%Conférence%');

IF NOT EXISTS (SELECT * FROM Avis WHERE ClientID = @ClientJeanID2 AND SalleID = @SalleConfID2)
BEGIN
    INSERT INTO Avis (SalleID, ClientID, Note, Commentaire, DateAvis)
    VALUES (@SalleConfID2, @ClientJeanID2, 5, 'Excellente salle, très bien équipée et le personnel est professionnel.', GETDATE()-3);
    PRINT 'Avis créé pour la salle de conférence';
END

GO

PRINT '============================================================';
PRINT 'Initialisation de la base de données terminée avec succès!';
PRINT '============================================================';
PRINT '';
PRINT 'Comptes créés:';
PRINT '  Admin: admin@kinreservation.com / Admin@123';
PRINT '  Entreprise 1: contact@memling.cd / Test@123';
PRINT '  Entreprise 2: info@pullman.cd / Test@123';
PRINT '  Entreprise 3: contact@fleuvecongo.cd / Test@123';
PRINT '  Client 1: jean@example.com / Test@123';
PRINT '  Client 2: marie@example.com / Test@123';
PRINT '  Client 3: paul@example.com / Test@123';
PRINT '';
PRINT 'Vous pouvez maintenant vous connecter à l''application!';
PRINT '============================================================';
