# 7. Authentification

ASP.NET Core Identity gère l'inscription, la connexion, le hachage des mots de passe, les cookies et la déconnexion. Les pages Identity se trouvent sous `Areas/Identity` et sont activées par `AddDefaultIdentity`.

L'attribut `[Authorize]` sur `CheckoutController` et `AccountController` signifie que seuls les utilisateurs connectés peuvent passer commande ou consulter leurs commandes.

La commande enregistre l'identifiant de l'utilisateur authentifié ; un utilisateur ne peut donc pas accéder à la confirmation ni à l'historique des commandes d'un autre utilisateur.
