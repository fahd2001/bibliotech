# BiblioTech — Logiciel de gestion de bibliothèque

Application de bureau qui centralise la gestion d'une bibliothèque de quartier : usagers, inventaire, emprunts et retards, activités communautaires et statistiques.

![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-8-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)

> Projet d'équipe (Fahd Mammou, Hicham El Mallouki, Youssef Bssat) — cours de programmation avancée de bases de données, hiver 2026.
> Dépôt d'origine : [paco775/TP3-Bibliotheque](https://github.com/paco775/TP3-Bibliotheque)

## Fonctionnalités

- **Usagers** : ajout, modification, suppression, activation
- **Livres** : inventaire (titre, auteur, catégorie, quantité)
- **Emprunts** : prêts, retours, signalement des retards, évaluation du livre au retour
- **Activités** : création d'événements, inscriptions avec contrôle automatique de la capacité maximale
- **Rapports** : livres empruntés, usagers actifs, évaluations reçues

## Architecture

```
Bibliotheque.Domain/
├── Domain/
│   ├── Entities/      Livre, Usager, Emprunt, Activite, Participation, Evaluation, Materiel
│   └── Enums/         EtatEmprunt, TypeActivite
├── Data/
│   ├── Context/       BibliothequeContext (EF Core)
│   └── Repositories/  Repository générique
├── Services/          LivreService, UsagerService, EmpruntService, ActiviteService
├── Migrations/        InitialCreate, EnableCascadeDelete
└── WinForms/Forms/    un formulaire par module + menu + rapports
```

Approche **code-first** : la base est générée par les migrations Entity Framework Core. La documentation complète, avec le dictionnaire de données, est dans [`docs/documentation.docx`](docs/documentation.docx).

## Lancer le projet

Prérequis : Visual Studio 2022, SDK .NET 8, SQL Server LocalDB.

1. Ouvrir `Bibliothequetp3.sln`.
2. Vérifier la chaîne de connexion dans `Data/Context/BibliothequeContext.cs`.
3. Dans la console du gestionnaire de packages : `Update-Database`.
4. Lancer avec F5.

## Pistes d'amélioration

- Export des rapports en PDF
- Version web : API ASP.NET Core + React (projet BiblioTech Web, en cours)

Licence MIT.
