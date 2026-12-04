using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.Models;
using site_e_commerce.ViewModels;

namespace site_e_commerce.Controllers;

[Authorize]
public class CheckoutController(ApplicationDbContext context) : Controller
{
    private const string CartKey = "ShoppingCart";

    [HttpGet]
    public IActionResult Index() => View(new CheckoutViewModel { Email = User.Identity?.Name ?? string.Empty });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var cartJson = HttpContext.Session.GetString(CartKey);
        var cart = string.IsNullOrWhiteSpace(cartJson) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson) ?? [];
        var products = await context.Products.Where(product => cart.Keys.Contains(product.Id)).ToListAsync();
        if (products.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Votre panier est vide.");
            return View(model);
        }

        var order = new Order
        {
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            CustomerName = model.CustomerName,
            Email = model.Email,
            ShippingAddress = model.ShippingAddress,
            CreatedAt = DateTime.UtcNow,
            Status = Order.ConfirmedStatus,
            PaymentStatus = "Paiement simulé"
        };

        foreach (var product in products)
        {
            var quantity = cart[product.Id];
            if (quantity > product.StockQuantity)
            {
                ModelState.AddModelError(string.Empty, $"Stock insuffisant pour {product.Name}.");
                return View(model);
            }

            order.Items.Add(new OrderItem { ProductId = product.Id, ProductName = product.Name, UnitPrice = product.Price, Quantity = quantity });
            product.StockQuantity -= quantity;
            order.Total += product.Price * quantity;
        }

        context.Orders.Add(order);
        await context.SaveChangesAsync();
        HttpContext.Session.Remove(CartKey);
        return RedirectToAction(nameof(Confirmation), new { id = order.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await context.Orders.Include(item => item.Items).AsNoTracking().FirstOrDefaultAsync(item => item.Id == id && item.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier));
        return order is null ? NotFound() : View(order);
    }
}
