# 8. Checkout and orders

Checkout validates the customer's name, email, and shipping address. It reads the cart from session, checks stock again, creates an `Order` and multiple `OrderItem` records, decreases stock, and saves everything with EF Core.

The order number is generated for the confirmation page. `PaymentStatus` is `Simulated payment`; this project intentionally does not process real payments.

Order items copy the product name and price at purchase time. This preserves the historical price if the product changes later.
