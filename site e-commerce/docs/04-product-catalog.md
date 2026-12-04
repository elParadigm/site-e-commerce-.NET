# 4. Parcours du catalogue de produits

## Parcours d'une requête

1. Un visiteur ouvre `/Products`.
2. Razor Pages crée `IndexModel` et appelle `OnGetAsync`.
3. Le PageModel construit une requête EF Core pour obtenir les produits.
4. Les filtres de recherche, de catégorie et de tri sont appliqués.
5. Le nombre total de produits sert à calculer le nombre de pages.
6. `Skip` et `Take` chargent uniquement la page actuelle.
7. Le PageModel transmet `Products` et `Categories` au fichier `.cshtml`.
8. Razor génère les cartes de produits en HTML.

## Pourquoi le filtrage est effectué sur le serveur

La base de données peut finir par contenir des milliers de produits. Le filtrage et la pagination dans la base évitent de charger tous les produits en mémoire ou de les envoyer au navigateur.

## Détails d'un produit

`/Products/Details/4` appelle `DetailsModel.OnGetAsync(4)`. Le gestionnaire charge le produit numéro 4, ainsi que sa catégorie. Si aucun produit ne possède cet identifiant, le gestionnaire renvoie une réponse 404.

## Prochaine tâche d'implémentation

La page de détails affiche actuellement un bouton « Ajouter au panier » désactivé. La prochaine étape devrait consister à créer un panier basé sur la session, avec des opérations d'ajout, de modification et de suppression, avant d'implémenter le paiement.
