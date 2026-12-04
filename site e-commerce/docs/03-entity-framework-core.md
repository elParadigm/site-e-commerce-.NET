# 3. Entity Framework Core et la base de données

## Qu'est-ce qu'EF Core ?

Entity Framework Core (EF Core) est un mappeur objet-relationnel. Il permet au code C# de manipuler des tables de base de données à l'aide de classes et de requêtes LINQ.

Par exemple :

- `Product` représente une ligne de la table des produits.
- `Category` représente une ligne de la table des catégories.
- `ApplicationDbContext` représente une session avec la base de données.
- `DbSet<Product> Products` représente la table Products.

## Relations

Un produit appartient à une catégorie. Une catégorie peut contenir plusieurs produits. Cette relation un-à-plusieurs est configurée dans `ApplicationDbContext`.

Le même principe s'applique aux commandes et à leurs lignes : une commande possède plusieurs lignes de commande.

## Exemple de requête LINQ

Le catalogue construit une requête avec `context.Products`, puis applique des filtres et un tri. `Where` filtre les lignes, `OrderBy` les trie, `Skip` et `Take` assurent la pagination, et `ToListAsync` exécute la requête.

`AsNoTracking()` est utilisé sur les pages en lecture seule. Cela indique à EF Core de ne pas suivre les modifications d'objets qui ne seront pas modifiés.

## Migrations et données initiales

Une migration est une description versionnée des modifications du schéma de la base de données. La migration existante crée le schéma Identity. Le contexte contient également des données initiales pour les catégories et les produits.

Lorsque le schéma change, créez une migration avec la console du gestionnaire de packages ou la commande `dotnet ef migrations add`, puis appliquez-la avec `dotnet ef database update`.

## Base de données de développement

Le projet utilise actuellement SQL Server LocalDB via le paramètre `DefaultConnection` de `appsettings.json`. LocalDB est pratique pour le développement. Un déploiement en production doit utiliser une chaîne de connexion protégée et une base de données gérée.
