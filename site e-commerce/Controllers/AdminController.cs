using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.Models;
using site_e_commerce.ViewModels;

namespace site_e_commerce.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            ProductCount = await context.Products.CountAsync(),
            CategoryCount = await context.Categories.CountAsync(),
            OrderCount = await context.Orders.CountAsync(),
            Revenue = await context.Orders.Select(order => (decimal?)order.Total).SumAsync() ?? 0m,
            RecentOrders = await context.Orders
                .AsNoTracking()
                .OrderByDescending(order => order.CreatedAt)
                .Take(8)
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Products()
    {
        var products = await context.Products
            .Include(product => product.Category)
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ToListAsync();
        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        await LoadCategoriesAsync(0);
        return View(new AdminProductViewModel
        {
            ImageUrl = "https://placehold.co/600x400?text=Product"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(AdminProductViewModel model)
    {
        if (!await context.Categories.AnyAsync(category => category.Id == model.CategoryId))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Sélectionnez une catégorie valide.");
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        context.Products.Add(new Product
        {
            Name = model.Name.Trim(),
            Description = model.Description.Trim(),
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            Popularity = model.Popularity,
            ImageUrl = model.ImageUrl.Trim(),
            CategoryId = model.CategoryId
        });
        await context.SaveChangesAsync();

        TempData["AdminMessage"] = "Le produit a été ajouté.";
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public async Task<IActionResult> Categories()
    {
        var model = new AdminCategoriesViewModel
        {
            Categories = await context.Categories
                .Include(category => category.Products)
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(AdminCategoriesViewModel model)
    {
        model.Name = model.Name.Trim();
        if (ModelState.IsValid && await context.Categories.AnyAsync(category => category.Name == model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "Cette catégorie existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            model.Categories = await context.Categories
                .Include(category => category.Products)
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .ToListAsync();
            return View(nameof(Categories), model);
        }

        context.Categories.Add(new Category { Name = model.Name });
        await context.SaveChangesAsync();

        TempData["AdminMessage"] = "La catégorie a été ajoutée.";
        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null) return NotFound();

        await LoadCategoriesAsync(product.CategoryId);
        return View(new AdminProductViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Popularity = product.Popularity,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(AdminProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var product = await context.Products.FindAsync(model.Id);
        if (product is null) return NotFound();

        product.Name = model.Name.Trim();
        product.Description = model.Description.Trim();
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.Popularity = model.Popularity;
        product.ImageUrl = model.ImageUrl.Trim();
        product.CategoryId = model.CategoryId;
        await context.SaveChangesAsync();

        TempData["AdminMessage"] = "Le produit a été mis à jour.";
        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> Orders()
    {
        var orders = await context.Orders
            .Include(order => order.Items)
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> EditOrder(int id)
    {
        var order = await context.Orders.AsNoTracking().FirstOrDefaultAsync(order => order.Id == id);
        if (order is null) return NotFound();
        if (!CanEditOrder(order)) return RedirectToAction(nameof(Orders));

        return View(new AdminOrderViewModel
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerName = order.CustomerName,
            Email = order.Email,
            ShippingAddress = order.ShippingAddress,
            Status = order.Status,
            Total = order.Total,
            CreatedAt = order.CreatedAt
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditOrder(AdminOrderViewModel model)
    {
        var order = await context.Orders.FirstOrDefaultAsync(order => order.Id == model.Id);
        if (order is null) return NotFound();
        if (!CanEditOrder(order)) return RedirectToAction(nameof(Orders));

        if (!Order.Statuses.Contains(model.Status))
        {
            ModelState.AddModelError(nameof(model.Status), "Sélectionnez un statut valide.");
        }

        if (!ModelState.IsValid)
        {
            model.OrderNumber = order.OrderNumber;
            model.Total = order.Total;
            model.CreatedAt = order.CreatedAt;
            return View(model);
        }

        order.CustomerName = model.CustomerName.Trim();
        order.Email = model.Email.Trim();
        order.ShippingAddress = model.ShippingAddress.Trim();
        order.Status = model.Status;
        await context.SaveChangesAsync();

        TempData["AdminMessage"] = "La commande a été mise à jour.";
        return RedirectToAction(nameof(Orders));
    }

    public async Task<IActionResult> Tirelires()
    {
        var piggyBanks = await context.PiggyBanks
            .Include(piggyBank => piggyBank.Product)
            .Include(piggyBank => piggyBank.Contributions)
            .AsNoTracking()
            .OrderByDescending(piggyBank => piggyBank.CreatedAt)
            .ToListAsync();
        return View(piggyBanks);
    }

    private static bool CanEditOrder(Order order) => order.Status is Order.PendingStatus or Order.ConfirmedStatus;

    private async Task LoadCategoriesAsync(int selectedCategoryId)
    {
        ViewBag.Categories = new SelectList(
            await context.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync(),
            nameof(Category.Id),
            nameof(Category.Name),
            selectedCategoryId);
    }
}
