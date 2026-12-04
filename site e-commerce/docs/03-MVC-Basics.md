# 3. MVC basics

MVC means Model-View-Controller.

- **Model** represents data and rules. For example, `Product` has a name and price.
- **View** is a `.cshtml` file containing HTML and Razor expressions.
- **Controller** contains actions such as `ProductsController.Index`.

The route `/Products/Details/4` calls the `Details` action and passes product 4 to `Views/Products/Details.cshtml`.

The application uses MVC for the shop. Identity remains Razor Pages because the authentication screens are provided by the Identity framework.
