# 6. Shopping cart

The cart stores a dictionary of `productId -> quantity` in the user's session. Session is temporary server-side storage associated with a browser session.

`CartController` reads the IDs, loads current product prices from SQL Server, and calculates subtotals. This is important: prices are not trusted from the browser.

Users can add, update, and remove products. The controller limits quantities to available stock.
