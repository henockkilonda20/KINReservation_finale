# 🚀 Guide d'Installation - KIN Reservation

## Étape 1 : Configuration de l'environnement

### Prérequis
Assurez-vous d'avoir installé :
- ✅ .NET 8.0 SDK ([Télécharger ici](https://dotnet.microsoft.com/download))
- ✅ SQL Server 2019+ ([Télécharger ici](https://www.microsoft.com/sql-server))
- ✅ Visual Studio 2022 ou VS Code ([Télécharger ici](https://visualstudio.microsoft.com/))

## Étape 2 : Configuration de la base de données

1. **Ouvrir SQL Server Management Studio (SSMS)**

2. **Créer une nouvelle base de données**
   ```sql
   CREATE DATABASE KINReservationDB;
   GO
   ```

3. **Modifier le fichier appsettings.json**
   
   Remplacez la chaîne de connexion par vos paramètres :
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=VOTRE_SERVEUR;Database=KINReservationDB;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

   **Exemples de chaînes de connexion :**
   
   - Pour SQL Server local :
     ```
     Server=localhost;Database=KINReservationDB;Trusted_Connection=True;TrustServerCertificate=True;
     ```
   
   - Pour SQL Server avec authentification :
     ```
     Server=localhost;Database=KINReservationDB;User Id=sa;Password=VotreMotDePasse;TrustServerCertificate=True;
     ```

## Étape 3 : Installation du projet

1. **Extraire le fichier ZIP**
   ```
   Extraire KINReservation_Complete.zip dans un dossier de votre choix
   ```

2. **Ouvrir le projet**
   - Double-cliquer sur `KINReservation.Web.sln` pour ouvrir dans Visual Studio
   - Ou ouvrir le dossier dans VS Code

3. **Restaurer les packages NuGet**
   
   Via Visual Studio :
   - Clic droit sur la solution → "Restore NuGet Packages"
   
   Via ligne de commande :
   ```bash
   cd KINReservation_Complete
   dotnet restore
   ```

## Étape 4 : Créer la base de données

1. **Installer les outils Entity Framework (si pas déjà fait)**
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. **Créer la migration initiale**
   ```bash
   dotnet ef migrations add InitialCreate
   ```

3. **Appliquer la migration (créer les tables)**
   ```bash
   dotnet ef database update
   ```

   Cette commande va créer automatiquement toutes les tables dans la base de données.

## Étape 5 : Configurer l'email (optionnel)

Si vous souhaitez activer l'envoi d'emails, modifiez le fichier `appsettings.json` :

```json
{
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "votre-email@gmail.com",
    "SmtpPassword": "votre-mot-de-passe-application",
    "FromEmail": "noreply@kinreservation.com",
    "FromName": "KIN Reservation"
  }
}
```

**Note pour Gmail :**
- Vous devez générer un "Mot de passe d'application" dans votre compte Google
- Aller sur : https://myaccount.google.com/apppasswords

## Étape 6 : Lancer l'application

### Via Visual Studio
1. Appuyer sur `F5` ou cliquer sur le bouton "Démarrer"

### Via ligne de commande
```bash
cd KINReservation_Complete
dotnet run
```

L'application sera accessible à :
- **HTTPS** : https://localhost:5001
- **HTTP** : http://localhost:5000

## Étape 7 : Créer le compte administrateur

### Option 1 : Insertion manuelle en SQL

Exécuter ce script SQL dans SSMS :

```sql
USE KINReservationDB;
GO

-- Créer un utilisateur administrateur
INSERT INTO Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role, EstActif, DateInscription)
VALUES ('Admin', 'Système', 'admin@kinreservation.com', '+243999123456', 
        -- Mot de passe: Admin@123 (à changer après première connexion)
        'AQAAAAEAACcQAAAAEGxO7xMcvnqQkXL/ZLqxQfXQ8JhX8Rqj2j5LZGvU3VHn4TKm9pNzW1Q==',
        'Admin', 1, GETDATE());
GO
```

### Option 2 : Créer via l'application

1. Aller sur : https://localhost:5001
2. Cliquer sur "S'inscrire"
3. Remplir le formulaire
4. Aller dans la base de données et modifier le rôle :
   ```sql
   UPDATE Utilisateur SET Role = 'Admin' WHERE Email = 'votre-email@example.com';
   ```

## Étape 8 : Tester l'application

### Test Interface Admin
1. Se connecter avec le compte administrateur
2. Aller sur : https://localhost:5001/Admin/TableauDeBord
3. Vérifier que le dashboard s'affiche correctement

### Test Interface Entreprise
1. Créer un compte entreprise
2. Remplir tous les documents légaux
3. Attendre la validation par l'admin
4. Se connecter et ajouter des salles

### Test Interface Client
1. Aller sur : https://localhost:5001
2. Parcourir le catalogue de salles
3. Effectuer une recherche
4. Faire une réservation test

## 🔧 Résolution des problèmes courants

### Erreur : "Cannot connect to SQL Server"
**Solution :**
- Vérifier que SQL Server est démarré
- Vérifier la chaîne de connexion dans `appsettings.json`
- S'assurer que TCP/IP est activé dans SQL Server Configuration Manager

### Erreur : "dotnet ef command not found"
**Solution :**
```bash
dotnet tool install --global dotnet-ef
```

### Erreur : "The ConnectionString property has not been initialized"
**Solution :**
- Vérifier que `appsettings.json` contient la clé "ConnectionStrings"
- Vérifier que le nom est exactement "DefaultConnection"

### Les images ne s'affichent pas
**Solution :**
- Vérifier que le dossier `wwwroot/uploads` existe
- Vérifier les permissions d'écriture sur ce dossier
- Vérifier que `UseStaticFiles()` est appelé dans `Program.cs`

### Erreur 404 sur les routes
**Solution :**
- Vérifier que le routage des Areas est correctement configuré
- Nettoyer et reconstruire le projet :
  ```bash
  dotnet clean
  dotnet build
  ```

## 📊 Données de test

Pour tester rapidement, vous pouvez insérer des données de test :

```sql
-- Insérer des entreprises de test
INSERT INTO Entreprise (UtilisateurID, NomEntreprise, EmailProfessionnel, Telephone, Adresse, 
                       NumeroRCCM, NumeroIDNAT, SecteurActivite, EstValidee, DateInscription)
VALUES (2, 'Hotel Memling', 'contact@memling.cd', '+243999234567', 
        'Avenue des Aviateurs 20, Gombe, Kinshasa',
        'CD/KIN/RCCM/21-A-12345', 'A 1234567 X', 'Hôtellerie', 1, GETDATE());

-- Insérer des salles de test
INSERT INTO Salle (EntrepriseID, NomSalle, Localisation, Description, CapaciteMaximale,
                  TypeEvenementAccepte, TarifJournalierUSD, EstActive, DateCreation)
VALUES (1, 'Grande Salle de Conférence', 'Gombe, Kinshasa',
        'Salle moderne équipée pour conférences et séminaires', 200,
        'Conférence,Séminaire', 850.00, 1, GETDATE());
```

## 📱 Accès aux différentes interfaces

- **Page d'accueil** : https://localhost:5001
- **Interface Client** : https://localhost:5001/Client/Accueil
- **Interface Entreprise** : https://localhost:5001/Entreprise/TableauDeBord
- **Interface Admin** : https://localhost:5001/Admin/TableauDeBord

## 🔐 Comptes de test par défaut

| Rôle | Email | Mot de passe |
|------|-------|--------------|
| Admin | admin@kinreservation.com | Admin@123 |
| Entreprise | entreprise@test.cd | Test@123 |
| Client | client@test.cd | Test@123 |

**⚠️ Important : Changez ces mots de passe en production !**

## 📝 Prochaines étapes

1. ✅ Personnaliser les emails
2. ✅ Ajouter des images de salles professionnelles
3. ✅ Configurer le domaine en production
4. ✅ Configurer SSL/TLS
5. ✅ Configurer les sauvegardes automatiques de la base de données
6. ✅ Tester tous les scénarios d'utilisation

## 📞 Support

En cas de problème :
1. Consulter ce guide
2. Vérifier les logs dans le dossier `/logs`
3. Consulter le fichier `README.md`
4. Contacter le support technique

## 🎉 Félicitations !

Votre installation de KIN Reservation est terminée !
L'application est maintenant prête à être utilisée.

Bon travail ! 🚀
