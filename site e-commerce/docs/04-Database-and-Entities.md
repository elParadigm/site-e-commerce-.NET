# 4. Database and entities

`ApplicationDbContext` inherits from Identity's EF Core context. Therefore it contains both Identity tables and the shop tables.

`DbSet<Product>` means EF Core can query the Products table. `OnModelCreating` defines relationships and initial sample data. Data annotations such as `[Required]` and `[Range]` validate values.

When entities change, create a migration in Visual Studio Package Manager Console:

```powershell
Add-Migration AddShopTables
Update-Database
```

The configured connection uses SQL Server LocalDB, which is normally installed with Visual Studio.
