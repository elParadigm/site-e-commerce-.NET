# 9. Running and testing

1. Open the solution in Visual Studio.
2. Confirm SQL Server LocalDB is installed.
3. Open Package Manager Console and run `Update-Database`.
4. Start the project with HTTPS.
5. Register a user, browse products, test the cart, and complete checkout.

Useful test checklist:

- Empty search returns products.
- Search and category filters work together.
- Pagination and sorting work.
- Cart quantities cannot exceed stock.
- Anonymous users are redirected to login at checkout.
- A confirmed order appears in My orders.
- A user cannot view another user's order.
