# 11. Diagramme de classes

Le diagramme Mermaid ci-dessous peut être inclus dans le rapport ou recréé dans draw.io.

```mermaid
classDiagram
	Category "1" --> "many" Product
	Order "1" --> "many" OrderItem
	Product "1" --> "many" OrderItem
	IdentityUser "1" --> "many" Order
	class Category { int Id; string Name }
	class Product { int Id; string Name; decimal Price; int StockQuantity; int CategoryId }
	class Order { int Id; string OrderNumber; string UserId; decimal Total; string Status }
	class OrderItem { int Id; int OrderId; int ProductId; decimal UnitPrice; int Quantity }
```
