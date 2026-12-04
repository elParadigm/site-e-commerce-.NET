using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.ViewModels;

namespace site_e_commerce.Controllers;

public class CartController(ApplicationDbContext context) : Controller
{
    private const string CartKey = "ShoppingCart";

    public async Task<IActionResult> Index()
    {
        var cart = ReadCart();
        var products = await context.Products.AsNoTracking().Where(product => cart.Keys.Contains(product.Id)).ToListAsync();
        var items = products.Select(product => new CartItemViewModel
        {
            ProductId = product.Id,
            ProductName = product.Name,
            ImageUrl = product.ImageUrl,
            UnitPrice = product.Price,
            Quantity = Math.Min(cart[product.Id], product.StockQuantity)
        }).Where(item => item.Quantity > 0).ToList();

        return View(new CartViewModel { Items = items });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await context.Products.FindAsync(productId);
        if (product is null) return NotFound();

        var cart = ReadCart();
        var newQuantity = Math.Clamp(cart.GetValueOrDefault(productId) + Math.Max(1, quantity), 1, product.StockQuantity);
        cart[productId] = newQuantity;
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var product = await context.Products.FindAsync(productId);
        var cart = ReadCart();
        if (product is null || quantity <= 0)
        {
            cart.Remove(productId);
        }
        else
        {
            cart[productId] = Math.Min(quantity, product.StockQuantity);
        }

        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = ReadCart();
        cart.Remove(productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    private Dictionary<int, int> ReadCart()
    {
        var json = HttpContext.Session.GetString(CartKey);
        return string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? [];
    }

    private void SaveCart(Dictionary<int, int> cart) =>
        HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));
}
