

# 🚤 Site de Location de Bateaux

## Description

Ce projet est un **site de location de bateaux** développé avec **Blazor Server**, une **API ASP.NET Core**, et une base de données **SQL Server**.

Le site permet :

* Pour les **utilisateurs** :

  * Créer un compte, se connecter, se déconnecter, supprimer son compte.
  * Faire des **demandes de réservation** de bateaux (formules 2h, 4h, 1 jour) entre le 15 mai et le 30 septembre.
  * Visualiser et gérer ses réservations.
  * Réinitialiser son mot de passe par email grâce à **MailKit**.
  * Changer la langue du site (Français, Anglais, Allemand) avec le service de **localisation**.

* Pour les **administrateurs** :

  * Ajouter, modifier ou supprimer des bateaux visibles sur l’accueil.
  * Confirmer ou refuser les demandes de réservation et contacter les utilisateurs.
  * Bloquer des utilisateurs.
  * Accéder à des endpoints sécurisés via **JWT**.

* Sécurité :

  * Authentification basée sur **JWT (Access + Refresh tokens)**.
  * Endpoints sécurisés avec `[Authorize]` pour limiter l’accès aux administrateurs.

---

## Architecture du projet

Le projet contient **4 éléments principaux** :

1. **Base de données SQL Server**

   * Crée les tables et génère des données pré-initialisées.

2. **Librairie d’accès aux données (DAL)**

   * Accès sécurisé à la base via **Dapper**.
   * Utilise des requêtes paramétrées pour éviter les injections SQL.

3. **API ASP.NET Core**

   * Fournit les endpoints pour gérer les utilisateurs, réservations et bateaux.
   * Sécurisée avec JWT et rôles admin.

4. **Projet Blazor Server**

   * Interface utilisateur pour naviguer, réserver et gérer les bateaux.

---

## Installation

### 1. Créer et configurer la base de données

1. Ouvrez **SQL Server Management Studio (SSMS)**.
2. Exécutez le script SQL fourni pour créer la base et les tables.
3. Publiez la base.

### 2. Configurer l’application

1. Ouvrez le fichier `appsettings.json`.
2. Remplissez les sections suivantes :

```json
{
  "ConnectionStrings": {
    "DefaultConnexion": "VOTRE_CHAINE_DE_CONNEXION_SQL_SERVER"
  },
  "SMTP": {
    "Host": "smtp.exemple.com",
    "Port": 587,
    "Username": "votre.email@example.com",
    "Password": "votreMotDePasse"
  },
  "JWT": {
    "SecretKey": "une_clé_très_complexe_pour_signer_les_tokens",
    "Issuer": "nom_de_votre_serveur",
    "Audience": "nom_de_votre_audience"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Explications

* **ConnectionStrings → DefaultConnexion** :
  Chaine de connexion vers votre base SQL Server. Exemple :

  ```
  Server=localhost;Database=LocationBateaux;Trusted_Connection=True;
  ```

* **SMTP** : Service pour envoyer des emails (réinitialisation mot de passe, notifications).

  * `Host` : serveur SMTP (ex : smtp.gmail.com).
  * `Port` : port SMTP (souvent 587 pour TLS).
  * `Username` : votre email.
  * `Password` : mot de passe ou token de l’email.

* **JWT** : Permet de sécuriser l’API et d’authentifier les utilisateurs.

  * `SecretKey` : clé secrète pour signer les tokens (mettre une longue chaîne alphanumérique + caractères spéciaux).
  * `Issuer` : l’émetteur du token (ex : nom de votre app).
  * `Audience` : l’audience du token (ex : nom de votre app ou groupe d’utilisateurs).

---

## Utilisation

1. Lancer le projet **Blazor Server** pour accéder à l’interface web.
2. Se créer un compte ou se connecter.
3. Pour les utilisateurs :

   * Réserver un bateau en choisissant le bateau, la formule et la date.
   * Visualiser les réservations dans le profil.
4. Pour l’admin :

   * Ajouter des bateaux, gérer les réservations et les utilisateurs via l’interface admin.

---

## Technologies utilisées

* **Blazor Server** pour l’interface utilisateur.
* **ASP.NET Core** pour l’API REST sécurisée.
* **SQL Server** pour la base de données.
* **Dapper** pour l’accès aux données.
* **MailKit** pour l’envoi d’emails.
* **JWT (JSON Web Tokens)** pour la sécurité.
