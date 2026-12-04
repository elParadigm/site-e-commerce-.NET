# 6. Panier

Le panier stocke un dictionnaire `productId -> quantity` dans la session de l'utilisateur. La session est un stockage temporaire côté serveur associé à une session de navigateur.

`CartController` lit les identifiants, charge les prix actuels des produits depuis SQL Server et calcule les sous-totaux. C'est important : les prix transmis par le navigateur ne sont pas considérés comme fiables.

Les utilisateurs peuvent ajouter, modifier et supprimer des produits. Le contrôleur limite les quantités au stock disponible.
