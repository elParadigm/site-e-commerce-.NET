# 9. Exécution et tests

1. Ouvrez la solution dans Visual Studio.
2. Vérifiez que SQL Server LocalDB est installé.
3. Ouvrez la console du gestionnaire de packages et exécutez `Update-Database`.
4. Démarrez le projet en HTTPS.
5. Inscrivez un utilisateur, parcourez les produits, testez le panier et passez une commande.

Liste de vérifications utiles :

- Une recherche vide affiche les produits.
- Les filtres de recherche et de catégorie fonctionnent ensemble.
- La pagination et le tri fonctionnent.
- Les quantités du panier ne peuvent pas dépasser le stock.
- Les utilisateurs anonymes sont redirigés vers la connexion au moment de passer commande.
- Une commande confirmée apparaît dans la section Mes commandes.
- Un utilisateur ne peut pas consulter la commande d'un autre.
