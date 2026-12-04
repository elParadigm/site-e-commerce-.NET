# 2. Project structure

- `Models`: database entities such as `Product` and `Order`.
- `ViewModels`: data shapes sent from controllers to forms and views.
- `Data/ApplicationDbContext.cs`: EF Core database context and seed data.
- `Controllers`: receives browser requests and chooses what to do.
- `Views`: Razor HTML templates displayed to users.
- `Pages/`: Identity UI supplied by ASP.NET Core.
- `wwwroot`: CSS, JavaScript, and static files.
- `docs`: learning and submission documentation.

A request normally follows this path: browser -> controller -> database/model -> view -> browser.
