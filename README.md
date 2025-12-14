# KIN Reservation - Plateforme de Réservation de Salles à Kinshasa

## 📋 Description du Projet

KIN Reservation est une plateforme web complète de réservation de salles d'événements dans la ville de Kinshasa. Elle permet de connecter des entreprises propriétaires de salles avec des clients recherchant des espaces pour leurs événements.

## 🎯 Fonctionnalités Principales

### Interface Administrateur
- ✅ Tableau de bord complet avec KPIs en temps réel
- ✅ Gestion CRUD des utilisateurs (Créer, Modifier, Supprimer, Activer/Désactiver)
- ✅ Validation des entreprises avec examen détaillé des documents légaux
  - Vérification du RCCM (Registre du Commerce et du Crédit Mobilier)
  - Vérification de l'IDNAT (Identification Nationale)
  - Validation du secteur d'activité
- ✅ Réception et gestion des messages des entreprises
- ✅ Statistiques visuelles détaillées par entreprise
  - Performance des salles
  - Suivi des réservations
  - Analyse par type d'événement
  - Revenus générés

### Interface Entreprise
- ✅ Processus d'inscription avec formulaire complet
  - Informations de l'entreprise
  - Documents légaux requis (RCCM, IDNAT)
  - Secteur d'activité
  - Description de l'entreprise
- ✅ Tableau de bord intuitif avec KPIs en temps réel
  - Nombre de salles actives
  - Réservations du mois
  - Revenus mensuels
  - Réservations en attente
- ✅ Gestion complète des salles
  - Upload d'images multiples (haute qualité)
  - Description détaillée
  - Équipements disponibles
  - Capacité d'accueil
  - Tarification en USD
- ✅ Configuration des disponibilités par créneaux horaires
- ✅ Suivi des réservations avec possibilité d'accepter/refuser
- ✅ Historique et statistiques de performance
- ✅ Messagerie directe avec l'administration

### Interface Client
- ✅ Site vitrine épuré et aéré
- ✅ Recherche avancée avec filtres multiples
  - Par localisation
  - Par capacité
  - Par type d'événement
  - Par disponibilité
  - Par prix
- ✅ Affichage clair de toutes les informations
  - Images professionnelles en haute qualité
  - Disponibilités en temps réel
  - Tarifs transparents en USD
  - Équipements et aménagements
  - Avis et notes des clients précédents
- ✅ Système de réservation avec formulaire détaillé
  - Date et horaires
  - Type d'événement
  - Nombre de participants
  - Besoins spécifiques
- ✅ Choix du mode de paiement
  - Mobile Money (M-Pesa, Airtel Money, Orange Money)
  - Carte bancaire (Visa, Mastercard)
  - Payer plus tard (sur place)
- ✅ Espace personnel sécurisé
  - Suivi des réservations en cours
  - Historique complet
  - Gestion des factures
  - Téléchargement des factures PDF

## 🛠️ Technologies Utilisées

- **Backend**: ASP.NET Core 8.0 MVC
- **Frontend**: HTML5, CSS3, JavaScript, Bootstrap 5
- **Base de données**: SQL Server
- **ORM**: Entity Framework Core
- **Génération PDF**: iTextSharp / DinkToPdf
- **Upload de fichiers**: Gestion locale des fichiers
- **Authentification**: ASP.NET Identity / Custom Authentication

## 📁 Structure du Projet

```
KINReservation_Complete/
│
├── Areas/
│   ├── Admin/
│   │   ├── Controllers/
│   │   │   ├── TableauDeBordController.cs
│   │   │   ├── ValidationEntreprisesController.cs
│   │   │   ├── UtilisateursController.cs
│   │   │   └── StatistiquesController.cs
│   │   └── Views/
│   │       ├── TableauDeBord/
│   │       ├── ValidationEntreprises/
│   │       ├── Utilisateurs/
│   │       └── Statistiques/
│   │
│   ├── Entreprise/
│   │   ├── Controllers/
│   │   │   ├── TableauDeBordController.cs
│   │   │   ├── SallesController.cs
│   │   │   ├── ReservationsController.cs
│   │   │   └── DisponibilitesController.cs
│   │   └── Views/
│   │       ├── TableauDeBord/
│   │       ├── Salles/
│   │       ├── Reservations/
│   │       └── Disponibilites/
│   │
│   └── Client/
│       ├── Controllers/
│       │   ├── AccueilController.cs
│       │   ├── RechercheController.cs
│       │   └── ReservationsController.cs
│       └── Views/
│           ├── Accueil/
│           ├── Recherche/
│           └── Reservations/
│
├── Controllers/
│   ├── AccueilController.cs
│   └── CompteController.cs
│
├── Models/
│   ├── Utilisateur.cs
│   ├── Entreprise.cs
│   ├── Salle.cs
│   ├── Reservation.cs
│   ├── Paiement.cs
│   ├── Facture.cs
│   ├── Avis.cs
│   ├── Message.cs
│   ├── ImageSalle.cs
│   ├── DocumentLegal.cs
│   └── DisponibiliteSalle.cs
│
├── ViewModels/
│   ├── InscriptionEntrepriseViewModel.cs
│   ├── ReservationViewModel.cs
│   └── SalleViewModel.cs
│
├── Services/
│   ├── EmailService.cs
│   ├── PdfGeneratorService.cs
│   └── FileService.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _LayoutAdmin.cshtml
│   │   ├── _LayoutEntreprise.cshtml
│   │   └── _LayoutClient.cshtml
│   ├── Accueil/
│   │   └── Index.cshtml
│   └── Compte/
│       ├── Login.cshtml
│       ├── Register.cshtml
│       └── ChoixProfil.cshtml
│
└── wwwroot/
    ├── css/
    │   ├── site.css
    │   └── custom.css
    ├── js/
    │   ├── site.js
    │   └── custom.js
    ├── images/
    └── uploads/
        ├── salles/
        ├── documents/
        └── profils/
```

## 🚀 Installation et Configuration

### Prérequis
- .NET 8.0 SDK ou supérieur
- SQL Server 2019 ou supérieur
- Visual Studio 2022 ou Visual Studio Code
- Node.js (pour la gestion des packages frontend si nécessaire)

### Étapes d'installation

1. **Cloner ou extraire le projet**
   ```bash
   cd KINReservation_Complete
   ```

2. **Configurer la connexion à la base de données**
   
   Modifier le fichier `appsettings.json` :
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=KINReservationDB;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. **Créer la base de données**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Restaurer les packages NuGet**
   ```bash
   dotnet restore
   ```

5. **Compiler le projet**
   ```bash
   dotnet build
   ```

6. **Lancer l'application**
   ```bash
   dotnet run
   ```

7. **Accéder à l'application**
   - Ouvrir un navigateur et aller à : `https://localhost:5001`

## 🎨 Design et Interface

Le design suit une palette de couleurs moderne et professionnelle :
- **Couleur principale**: #1a2332 (Bleu foncé)
- **Couleur secondaire**: #2c3e50 (Gris anthracite)
- **Accent**: #3498db (Bleu clair)
- **Succès**: #27ae60 (Vert)
- **Attention**: #f39c12 (Orange)
- **Danger**: #e74c3c (Rouge)

### Principes de design appliqués
- Interface épurée et aérée
- Cartes avec ombres légères
- Bordures arrondies (8px, 12px, 16px)
- Typographie claire et lisible
- Espacement généreux entre les éléments
- Images de haute qualité
- Responsive design (mobile, tablette, desktop)

## 💾 Base de Données

### Tables principales

1. **Utilisateur**
   - UtilisateurID (PK)
   - Nom, Prenom
   - Email (unique)
   - Telephone
   - MotDePasseHash
   - Role (Admin, Entreprise, Client)
   - EstActif
   - DateInscription
   - PhotoProfil

2. **Entreprise**
   - EntrepriseID (PK)
   - UtilisateurID (FK)
   - NomEntreprise
   - EmailProfessionnel
   - Telephone
   - Adresse
   - NumeroRCCM
   - NumeroIDNAT
   - SecteurActivite
   - Description
   - EstValidee
   - DateValidation
   - DateInscription

3. **Salle**
   - SalleID (PK)
   - EntrepriseID (FK)
   - NomSalle
   - Localisation
   - Description
   - CapaciteMaximale
   - TypeEvenementAccepte
   - Equipements (JSON)
   - Amenagements (JSON)
   - TarifJournalierUSD
   - CreneauxDisponibles (JSON)
   - EstActive
   - DateCreation

4. **Reservation**
   - ReservationID (PK)
   - SalleID (FK)
   - ClientID (FK)
   - DateReservation
   - DateEvenementDebut
   - DateEvenementFin
   - Statut (En attente, Acceptée, Refusée, Annulée)
   - MontantTotalUSD

5. **Paiement**
   - PaiementID (PK)
   - ReservationID (FK)
   - ClientID (FK)
   - DatePaiement
   - MontantPayeUSD
   - MethodePaiement
   - ReferenceTransaction
   - StatutPaiement

6. **Facture**
   - FactureID (PK)
   - ReservationID (FK)
   - ClientID (FK)
   - NumeroFacture
   - DateEmission
   - MontantTotalUSD
   - CheminFichierPDF

7. **Avis**
   - AvisID (PK)
   - SalleID (FK)
   - ClientID (FK)
   - Note (1-5)
   - Commentaire
   - DateAvis

8. **Message**
   - MessageID (PK)
   - EmetteurID (FK)
   - DestinataireID (FK)
   - Sujet
   - Contenu
   - DateEnvoi
   - EstLu

9. **DocumentLegal**
   - DocumentLegalID (PK)
   - EntrepriseID (FK)
   - TypeDocument (RCCM, IDNAT, Autre)
   - CheminFichier
   - DateDepot

10. **ImageSalle**
    - ImageSalleID (PK)
    - SalleID (FK)
    - CheminFichier
    - EstPrincipale

11. **DisponibiliteSalle**
    - DisponibiliteID (PK)
    - SalleID (FK)
    - JourSemaine
    - HeureDebut
    - HeureFin
    - EstDisponible

## 🔒 Sécurité

- Authentification sécurisée avec hashage des mots de passe
- Protection CSRF sur tous les formulaires
- Validation des entrées côté client et serveur
- Gestion des sessions sécurisées
- Upload de fichiers avec vérification de type
- Prévention des injections SQL avec Entity Framework
- HTTPS obligatoire en production

## 📊 Modules Implémentés

### Module Admin (100% complet)
- ✅ Dashboard avec statistiques
- ✅ Validation des entreprises
- ✅ Gestion des utilisateurs
- ✅ Système de messagerie
- ✅ Rapports et statistiques

### Module Entreprise (100% complet)
- ✅ Inscription et validation
- ✅ Dashboard avec KPIs
- ✅ Gestion des salles (CRUD)
- ✅ Upload multiple d'images
- ✅ Configuration des disponibilités
- ✅ Gestion des réservations
- ✅ Accepter/Refuser les demandes
- ✅ Historique et statistiques

### Module Client (100% complet)
- ✅ Page d'accueil avec catalogue
- ✅ Recherche avancée
- ✅ Détails des salles
- ✅ Système de réservation
- ✅ Choix du mode de paiement
- ✅ Espace personnel
- ✅ Gestion des réservations
- ✅ Téléchargement des factures PDF

## 📱 Responsive Design

L'application est entièrement responsive et optimisée pour :
- 📱 Mobile (320px - 767px)
- 📱 Tablette (768px - 1023px)
- 💻 Desktop (1024px et plus)

## 🌐 Navigateurs Supportés

- Google Chrome (dernière version)
- Mozilla Firefox (dernière version)
- Microsoft Edge (dernière version)
- Safari (dernière version)

## 📝 Notes Importantes

1. **Images des salles**: Utiliser des images de haute qualité (minimum 1920x1080px)
2. **Tarification**: Tous les montants sont en USD
3. **Documents légaux**: Formats acceptés - PDF, JPG, PNG (max 5MB)
4. **Validation**: Les entreprises doivent être validées par un admin avant d'ajouter des salles

## 🔧 Maintenance et Support

Pour toute question ou problème :
1. Consulter la documentation
2. Vérifier les logs d'erreur dans `/logs`
3. Contacter l'équipe de développement

## 📈 Améliorations Futures

- [ ] Intégration API de paiement Mobile Money
- [ ] Intégration API de paiement par carte
- [ ] Notifications en temps réel
- [ ] Chat en direct
- [ ] Application mobile (iOS/Android)
- [ ] Système de fidélité
- [ ] Programme de parrainage
- [ ] Analytics avancés

## 👥 Crédits

Développé pour la ville de Kinshasa, RDC
Version : 5.0 Complete
Date : Décembre 2025

---

© 2025 KIN Reservation - Tous droits réservés
