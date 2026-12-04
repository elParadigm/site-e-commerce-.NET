# 5. Remaining project milestones

This is the recommended implementation order for completing the school project.

## Milestone 1: Shopping cart

Create a cart service that stores product IDs and quantities in the session. Add Razor Pages for viewing the cart, changing quantities, and removing lines. Always reload prices from the database instead of trusting prices sent by the browser.

## Milestone 2: Checkout and orders

Require the user to log in before checkout. Validate shipping information, create an `Order`, create its `OrderItem` rows, calculate totals on the server, reduce stock, and show a confirmation number.

## Milestone 3: User profile and order history

Use the authenticated Identity user ID to query only that user's orders. Never allow a user to request another user's order by changing an ID in the URL.

## Milestone 4: Presentation materials

Prepare:

- Screenshots or a video of the home page, catalog, details, cart, checkout, login, and order history.
- A class diagram showing `Product`, `Category`, `Order`, `OrderItem`, and Identity relationships.
- A database schema diagram showing tables and foreign keys.
- A short explanation of Razor Pages, EF Core, model binding, validation, authentication, and session state.

## Important security rules

- Validate all user input.
- Calculate prices and totals on the server.
- Require authorization for profile and order pages.
- Do not store passwords manually; use ASP.NET Core Identity.
- Do not commit real passwords, API keys, or production connection strings.
