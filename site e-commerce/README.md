# StudyStore — projet de commerce électronique scolaire

Ce projet est un site de commerce électronique à vocation pédagogique, développé avec **ASP.NET Core Razor Pages**, **.NET 10**, **Entity Framework Core** et **ASP.NET Core Identity**.

## Fonctionnalités actuelles

- Catalogue de produits
- Recherche de produits
- Filtrage par catégorie
- Tri par prix, popularité ou date d'ajout
- Pagination
- Détails des produits
- Inscription et connexion des utilisateurs
- Configuration d'une base de données SQL Server LocalDB

## Exécuter le projet

1. Ouvrez `site e-commerce.slnx` dans Visual Studio.
2. Vérifiez que SQL Server LocalDB est installé.
3. Exécutez le projet en HTTPS.
4. Ouvrez **Produits** dans la barre de navigation.

La connexion à la base de données est définie dans `appsettings.json`. Dans une application réelle, les mots de passe et les chaînes de connexion de production ne doivent pas être enregistrés dans le contrôle de code source.

## Parcours de la documentation

Lisez les documents dans l'ordre suivant :

1. [`docs/01-project-structure.md`](docs/01-project-structure.md)
2. [`docs/02-razor-pages-basics.md`](docs/02-razor-pages-basics.md)
3. [`docs/03-entity-framework-core.md`](docs/03-entity-framework-core.md)
4. [`docs/04-product-catalog.md`](docs/04-product-catalog.md)
5. [`docs/05-next-milestones.md`](docs/05-next-milestones.md)
