# 2. Structure du projet

- `Models` : entités de la base de données, comme `Product` et `Order`.
- `ViewModels` : structures de données transmises par les contrôleurs aux formulaires et aux vues.
- `Data/ApplicationDbContext.cs` : contexte de base de données EF Core et données initiales.
- `Controllers` : reçoit les requêtes du navigateur et décide des actions à effectuer.
- `Views` : modèles HTML Razor affichés aux utilisateurs.
- `Pages/` : interface Identity fournie par ASP.NET Core.
- `wwwroot` : fichiers CSS, JavaScript et autres fichiers statiques.
- `docs` : documentation d'apprentissage et de présentation.

Une requête suit généralement ce parcours : navigateur -> contrôleur -> base de données/modèle -> vue -> navigateur.
