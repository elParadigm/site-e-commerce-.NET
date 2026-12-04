# 10. Schéma de la base de données

Tables de l'application :

| Table | Colonnes importantes | Relation |
|---|---|---|
| Categories | Id, Name | Une catégorie possède plusieurs produits |
| Products | Id, Name, Price, StockQuantity, CategoryId | Appartient à une catégorie |
| Orders | Id, OrderNumber, UserId, Total, ShippingAddress | Possède plusieurs lignes de commande |
| OrderItems | Id, OrderId, ProductId, ProductName, UnitPrice, Quantity | Appartient à une commande |
| AspNetUsers | Données utilisateur gérées par Identity | Un utilisateur peut avoir plusieurs commandes |

Identity crée également ses tables standard pour les rôles, les revendications, les connexions, les jetons et les relations entre utilisateurs et rôles.
