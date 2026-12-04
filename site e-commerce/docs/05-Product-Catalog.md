# 5. Product catalog

`ProductsController.Index` builds an EF Core query. It optionally filters by search text and category, applies a sort order, then uses `Skip` and `Take` for pagination.

`Details` loads one product and displays its description, image, price, and available stock.

Products are seeded in `ApplicationDbContext`, so the catalog has sample data after the database migration is applied.
