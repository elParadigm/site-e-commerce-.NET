# 8. Paiement et commandes

Le paiement valide le nom, l'adresse e-mail et l'adresse de livraison du client. Il lit le panier depuis la session, vérifie à nouveau le stock, crée une entité `Order` et plusieurs enregistrements `OrderItem`, diminue le stock et enregistre le tout avec EF Core.

Le numéro de commande est généré pour la page de confirmation. `PaymentStatus` vaut `Simulated payment` : ce projet ne traite volontairement aucun paiement réel.

Les lignes de commande conservent le nom et le prix du produit au moment de l'achat. Le prix historique est ainsi préservé même si le produit change par la suite.
