# 5. Catalogue de produits

`ProductsController.Index` construit une requête EF Core. Elle peut filtrer les produits par texte de recherche et par catégorie, applique un ordre de tri, puis utilise `Skip` et `Take` pour la pagination.

`Details` charge un produit et affiche sa description, son image, son prix et le stock disponible.

Les produits sont ajoutés comme données initiales dans `ApplicationDbContext`. Le catalogue contient donc des exemples une fois la migration de la base de données appliquée.
