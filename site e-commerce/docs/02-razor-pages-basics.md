# 2. Notions de base de Razor Pages

## URL et nom de fichier d'une page

Un fichier nommé `Pages/Products/Index.cshtml` est accessible à l'adresse `/Products`. La directive `@page` fait de ce fichier un point de terminaison pouvant recevoir des requêtes HTTP.

Un fichier nommé `Pages/Products/Details.cshtml` utilise `@page "{id:int}"` ; une URL telle que `/Products/Details/4` transmet donc l'identifiant du produit au gestionnaire de la page.

## PageModel

`Index.cshtml.cs` contient une classe `IndexModel` dérivée de `PageModel`. La méthode `OnGetAsync` s'exécute pour une requête GET :

- `OnGet` ou `OnGetAsync` : afficher une page.
- `OnPost` ou `OnPostAsync` : traiter un formulaire envoyé.
- `NotFound()` : renvoyer le code HTTP 404 lorsqu'une ressource n'existe pas.
- `Page()` : afficher la page Razor actuelle.

## Liaison des paramètres de requête

Le catalogue possède des propriétés telles que `Search`, `CategoryId`, `Sort` et `PageNumber`. `SupportsGet = true` permet à Razor Pages de lire des valeurs depuis une URL telle que :

`/Products?search=keyboard&sort=price-low&page=1`

Ce mécanisme s'appelle la liaison de modèle. ASP.NET Core convertit le texte de la requête en valeurs de propriétés C#.

## Syntaxe Razor

- `@Model.Product.Name` affiche une valeur C# en HTML.
- `@if (...) { ... }` affiche du HTML de manière conditionnelle.
- `@foreach (...) { ... }` répète du HTML pour chaque élément.
- `asp-page` et `asp-route-*` sont des Tag Helpers qui génèrent des liens de manière sûre.

Razor encode automatiquement en HTML les valeurs affichées normalement, ce qui aide à prévenir l'injection HTML.
