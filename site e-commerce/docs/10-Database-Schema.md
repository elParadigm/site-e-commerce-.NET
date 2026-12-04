# 10. Database schema

Application tables:

| Table | Important columns | Relationship |
|---|---|---|
| Categories | Id, Name | One category has many products |
| Products | Id, Name, Price, StockQuantity, CategoryId | Belongs to one category |
| Orders | Id, OrderNumber, UserId, Total, ShippingAddress | Has many order items |
| OrderItems | Id, OrderId, ProductId, ProductName, UnitPrice, Quantity | Belongs to one order |
| AspNetUsers | Identity-managed user data | One user can have many orders |

Identity also creates its standard role, claim, login, token, and user-role tables.
