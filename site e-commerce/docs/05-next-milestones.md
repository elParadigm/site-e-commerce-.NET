# 5. Prochaines étapes du projet

Voici l'ordre d'implémentation recommandé pour terminer le projet scolaire.

## Étape 1 : panier

Créez un service de panier qui stocke les identifiants des produits et les quantités dans la session. Ajoutez des pages Razor pour afficher le panier, modifier les quantités et supprimer des lignes. Rechargez toujours les prix depuis la base de données au lieu de faire confiance à ceux transmis par le navigateur.

## Étape 2 : paiement et commandes

Obligez l'utilisateur à se connecter avant de passer commande. Validez les informations de livraison, créez une entité `Order` et ses lignes `OrderItem`, calculez les totaux côté serveur, réduisez le stock et affichez un numéro de confirmation.

## Étape 3 : profil utilisateur et historique des commandes

Utilisez l'identifiant de l'utilisateur Identity authentifié pour ne rechercher que ses commandes. Ne permettez jamais à un utilisateur de consulter la commande d'un autre en modifiant un identifiant dans l'URL.

## Étape 4 : supports de présentation

Préparez :

- Des captures d'écran ou une vidéo de la page d'accueil, du catalogue, des détails, du panier, du paiement, de la connexion et de l'historique des commandes.
- Un diagramme de classes montrant `Product`, `Category`, `Order`, `OrderItem` et les relations Identity.
- Un diagramme du schéma de la base de données montrant les tables et les clés étrangères.
- Une brève explication de Razor Pages, EF Core, de la liaison de modèle, de la validation, de l'authentification et de l'état de session.

## Règles de sécurité importantes

- Validez toutes les données saisies par les utilisateurs.
- Calculez les prix et les totaux côté serveur.
- Exigez une autorisation pour les pages de profil et de commandes.
- Ne stockez pas les mots de passe manuellement ; utilisez ASP.NET Core Identity.
- N'enregistrez pas de vrais mots de passe, de clés API ni de chaînes de connexion de production dans le dépôt.
