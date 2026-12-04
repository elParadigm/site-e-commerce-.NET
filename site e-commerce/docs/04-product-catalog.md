# 4. Product catalog walkthrough

## Request flow

1. A visitor opens `/Products`.
2. Razor Pages creates `IndexModel` and calls `OnGetAsync`.
3. The PageModel creates an EF Core query for products.
4. Search, category, and sort filters are applied.
5. The total number of products is used to calculate the number of pages.
6. `Skip` and `Take` load only the current page.
7. The PageModel exposes `Products` and `Categories` to the `.cshtml` file.
8. Razor renders the product cards as HTML.

## Why filtering happens on the server

The database may eventually contain thousands of products. Filtering and pagination in the database means the application does not load every product into memory or send every product to the browser.

## Product details

`/Products/Details/4` calls `DetailsModel.OnGetAsync(4)`. The handler loads product number 4, including its category. If no product has that ID, the handler returns a 404 response.

## Next implementation task

The details page currently displays a disabled “Add to cart” button. The next milestone should create a session-based cart with add, update, and remove operations before implementing checkout.
