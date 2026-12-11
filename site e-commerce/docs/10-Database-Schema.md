# 10. Schéma de la base de données

Tables de l'application :

| Table | Colonnes importantes | Relation |
|---|---|---|
| Categories | Id, Name | Une catégorie possède plusieurs produits |
| Products | Id, Name, Price, StockQuantity, CategoryId | Appartient à une catégorie |
| Orders | Id, OrderNumber, UserId, Total, ShippingAddress | Possède plusieurs lignes de commande |
| OrderItems | Id, OrderId, ProductId, ProductName, UnitPrice, Quantity | Appartient à une commande |
| AspNetUsers | Données utilisateur gérées par Identity | Un utilisateur peut avoir plusieurs commandes |
| PiggyBanks | Id, ShareCode (unique), UserId, ProductId, TargetAmount, SavedAmount, Status, IsStockReserved, OrderId | Appartient à un produit (FK, suppression restreinte) ; possède plusieurs versements |
| Contributions | Id, PiggyBankId, ContributorName, Amount, Message | Appartient à une tirelire (FK, suppression en cascade) |

Identity crée également ses tables standard pour les rôles, les revendications, les connexions, les jetons et les relations entre utilisateurs et rôles.

Les tables `PiggyBanks` et `Contributions` sont ajoutées par la migration `AddPiggyBanks` pour la fonctionnalité spéciale Tirelire (voir [13-Tirelire.md](13-Tirelire.md)). Comme `Orders.UserId`, les colonnes `PiggyBanks.UserId` et `PiggyBanks.OrderId` sont des liens logiques, sans contrainte de clé étrangère SQL.

![Schéma de la base de données](schema-base-de-donnees.svg)
