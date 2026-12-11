# 11. Diagramme de classes

Le diagramme Mermaid ci-dessous peut être inclus dans le rapport ou recréé dans draw.io.

```mermaid
classDiagram
	Category "1" --> "many" Product
	Order "1" --> "many" OrderItem
	Product "1" --> "many" OrderItem
	IdentityUser "1" --> "many" Order
	Product "1" --> "many" PiggyBank
	PiggyBank "1" *-- "many" Contribution
	PiggyBank ..> Order : OrderId
	class Category { int Id; string Name }
	class Product { int Id; string Name; decimal Price; int StockQuantity; int CategoryId }
	class Order { int Id; string OrderNumber; string UserId; decimal Total; string Status }
	class OrderItem { int Id; int OrderId; int ProductId; decimal UnitPrice; int Quantity }
	class PiggyBank { int Id; string ShareCode; string UserId; int ProductId; decimal TargetAmount; decimal SavedAmount; string Status; bool IsStockReserved; int? OrderId }
	class Contribution { int Id; int PiggyBankId; string ContributorName; decimal Amount; string? Message }
```

`PiggyBank` et `Contribution` appartiennent à la fonctionnalité spéciale Tirelire (voir [13-Tirelire.md](13-Tirelire.md)).

![Diagramme UML des classes](diagramme-classes.svg)
