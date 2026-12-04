# 1. Project structure

## What is ASP.NET Core?

ASP.NET Core is a framework for building web applications with C#. A browser sends an HTTP request, the application executes C# code, and the server returns HTML to the browser.

## Important folders

| Folder/file | Purpose |
|---|---|
| `Program.cs` | Registers services and configures the HTTP pipeline. |
| `Pages/` | Razor Pages. Each page normally has a `.cshtml` user interface file and a `.cshtml.cs` C# PageModel file. |
| `Models/` | Classes that represent business data, such as `Product` and `Category`. |
| `Data/` | Entity Framework Core database context and migrations. |
| `Areas/Identity/` | Login, registration, and account-management pages provided by ASP.NET Core Identity. |
| `Controllers/` and `Views/` | Existing MVC implementation from the starter project. The new catalog uses Razor Pages. |
| `ViewModels/` | Classes designed to carry data to a UI. |
| `wwwroot/` | Public CSS, JavaScript, and image files. |
| `appsettings.json` | Application configuration, including the development database connection string. |
| `docs/` | Explanations for learning and presenting the project. |

## Why are there two C# files for a Razor Page?

`Pages/Products/Index.cshtml` contains HTML and Razor syntax. `Pages/Products/Index.cshtml.cs` contains the C# logic. Keeping these separate makes the user interface easier to read and test.

The `@model` directive connects the `.cshtml` file to its PageModel class.
