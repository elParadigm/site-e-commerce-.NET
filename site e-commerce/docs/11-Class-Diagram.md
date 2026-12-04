# 11. Class diagram

The following Mermaid diagram can be included in the report or recreated in draw.io.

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
