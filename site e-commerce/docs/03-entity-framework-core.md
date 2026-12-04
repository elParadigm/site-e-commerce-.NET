# 3. Entity Framework Core and the database

## What is EF Core?

Entity Framework Core (EF Core) is an object-relational mapper. It lets C# code work with database tables through classes and LINQ queries.

For example:

- `Product` represents a product table row.
- `Category` represents a category table row.
- `ApplicationDbContext` represents a database session.
- `DbSet<Product> Products` represents the Products table.

## Relationships

A product belongs to one category. A category can contain many products. This is a one-to-many relationship configured in `ApplicationDbContext`.

Orders and order items use the same idea: one order has many order items.

## LINQ query example

The catalog builds a query with `context.Products`, then applies filters and ordering. `Where` filters rows, `OrderBy` sorts rows, `Skip` and `Take` implement pagination, and `ToListAsync` executes the query.

`AsNoTracking()` is used for read-only pages. It tells EF Core not to track changes for objects that will not be edited.

## Migrations and seed data

A migration is a versioned description of database schema changes. The existing migration creates the Identity schema. The context also contains seed data for categories and products.

When the schema changes, create a new migration with the Package Manager Console or the `dotnet ef migrations add` command, then apply it with `dotnet ef database update`.

## Development database

The project currently uses SQL Server LocalDB through the `DefaultConnection` setting in `appsettings.json`. LocalDB is convenient for development. A production deployment should use a protected connection string and a managed database.
