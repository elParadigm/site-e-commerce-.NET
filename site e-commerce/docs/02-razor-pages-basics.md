# 2. Razor Pages basics

## Page URL and file name

A file named `Pages/Products/Index.cshtml` is available at `/Products`. The `@page` directive makes the file an endpoint that can receive HTTP requests.

A file named `Pages/Products/Details.cshtml` uses `@page "{id:int}"`, so a URL such as `/Products/Details/4` supplies the product ID to the page handler.

## PageModel

`Index.cshtml.cs` contains an `IndexModel` class derived from `PageModel`. The `OnGetAsync` method runs for a GET request:

- `OnGet` or `OnGetAsync`: display a page.
- `OnPost` or `OnPostAsync`: process a submitted form.
- `NotFound()`: return HTTP 404 when a resource does not exist.
- `Page()`: render the current Razor Page.

## Query-string binding

The catalog has properties such as `Search`, `CategoryId`, `Sort`, and `PageNumber`. `SupportsGet = true` allows Razor Pages to read values from a URL such as:

`/Products?search=keyboard&sort=price-low&page=1`

This is called model binding. ASP.NET Core converts the text from the request into C# property values.

## Razor syntax

- `@Model.Product.Name` displays a C# value in HTML.
- `@if (...) { ... }` conditionally displays HTML.
- `@foreach (...) { ... }` repeats HTML for each item.
- `asp-page` and `asp-route-*` are Tag Helpers that generate links safely.

Razor automatically HTML-encodes normal displayed values, which helps prevent HTML injection.
