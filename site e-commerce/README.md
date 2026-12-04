# StudyStore — school e-commerce project

This project is an educational e-commerce website built with **ASP.NET Core Razor Pages**, **.NET 10**, **Entity Framework Core**, and **ASP.NET Core Identity**.

## Current features

- Product catalog
- Product search
- Category filtering
- Sorting by price, popularity, or newest
- Pagination
- Product details
- User registration and login infrastructure
- SQL Server LocalDB database configuration

## Run the project

1. Open `site e-commerce.slnx` in Visual Studio.
2. Make sure SQL Server LocalDB is installed.
3. Run the project with HTTPS.
4. Open **Products** in the navigation bar.

The database connection is in `appsettings.json`. In a real application, passwords and production connection strings should not be committed to source control.

## Documentation path

Read the documents in this order:

1. [`docs/01-project-structure.md`](docs/01-project-structure.md)
2. [`docs/02-razor-pages-basics.md`](docs/02-razor-pages-basics.md)
3. [`docs/03-entity-framework-core.md`](docs/03-entity-framework-core.md)
4. [`docs/04-product-catalog.md`](docs/04-product-catalog.md)
5. [`docs/05-next-milestones.md`](docs/05-next-milestones.md)
