namespace site_e_commerce.ViewModels;

public class CartItemViewModel
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public decimal Subtotal => UnitPrice * Quantity;
}

public class CartViewModel
{
    public IReadOnlyList<CartItemViewModel> Items { get; init; } = [];
    public decimal Total => Items.Sum(item => item.Subtotal);
}
