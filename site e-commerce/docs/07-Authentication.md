# 7. Authentication

ASP.NET Core Identity manages registration, login, password hashing, cookies, and logout. The Identity pages are under `Areas/Identity` and are enabled by `AddDefaultIdentity`.

`[Authorize]` on `CheckoutController` and `AccountController` means only logged-in users can check out or view their orders.

The order stores the authenticated user's ID, so a user cannot access another user's confirmation or order history.
