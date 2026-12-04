# 4. Base de données et entités

`ApplicationDbContext` hérite du contexte EF Core d'Identity. Il contient donc à la fois les tables Identity et les tables de la boutique.

`DbSet<Product>` permet à EF Core d'interroger la table Products. `OnModelCreating` définit les relations et les données d'exemple initiales. Les annotations de données telles que `[Required]` et `[Range]` valident les valeurs.

Lorsque les entités changent, créez une migration dans la console du gestionnaire de packages de Visual Studio :

```powershell
Add-Migration AddShopTables
Update-Database
```

La connexion configurée utilise SQL Server LocalDB, généralement installé avec Visual Studio.
