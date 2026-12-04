# 3. Notions de base de MVC

MVC signifie Modèle-Vue-Contrôleur.

- **Modèle** : représente les données et les règles. Par exemple, `Product` possède un nom et un prix.
- **Vue** : fichier `.cshtml` contenant du HTML et des expressions Razor.
- **Contrôleur** : contient des actions telles que `ProductsController.Index`.

La route `/Products/Details/4` appelle l'action `Details` et transmet le produit 4 à `Views/Products/Details.cshtml`.

La boutique utilise MVC. Identity reste basé sur Razor Pages, car les écrans d'authentification sont fournis par le framework Identity.
