# 1. Structure du projet

## Qu'est-ce qu'ASP.NET Core ?

ASP.NET Core est un framework permettant de créer des applications web avec C#. Un navigateur envoie une requête HTTP, l'application exécute du code C# et le serveur renvoie du HTML au navigateur.

## Dossiers importants

| Dossier/fichier | Rôle |
|---|---|
| `Program.cs` | Enregistre les services et configure le pipeline HTTP. |
| `Pages/` | Pages Razor. Chaque page comprend généralement un fichier d'interface `.cshtml` et un fichier PageModel C# `.cshtml.cs`. |
| `Models/` | Classes représentant les données métier, comme `Product` et `Category`. |
| `Data/` | Contexte de base de données et migrations Entity Framework Core. |
| `Areas/Identity/` | Pages de connexion, d'inscription et de gestion de compte fournies par ASP.NET Core Identity. |
| `Controllers/` et `Views/` | Implémentation MVC du projet de départ. Le nouveau catalogue utilise Razor Pages. |
| `ViewModels/` | Classes conçues pour transmettre des données à l'interface utilisateur. |
| `wwwroot/` | Fichiers publics CSS, JavaScript et images. |
| `appsettings.json` | Configuration de l'application, notamment la chaîne de connexion à la base de données de développement. |
| `docs/` | Explications pour apprendre à connaître et présenter le projet. |

## Pourquoi une page Razor possède-t-elle deux fichiers C# ?

`Pages/Products/Index.cshtml` contient du HTML et la syntaxe Razor. `Pages/Products/Index.cshtml.cs` contient la logique C#. Cette séparation rend l'interface plus facile à lire et à tester.

La directive `@model` relie le fichier `.cshtml` à sa classe PageModel.
