using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.ViewModels;

namespace site_e_commerce.Controllers;

public class ProductsController(ApplicationDbContext context) : Controller
{
    private const int PageSize = 6;

    public async Task<IActionResult> Index(string? search, int? categoryId, string sort = "newest", int page = 1)
    {
        var query = context.Products.Include(product => product.Category).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(product => product.Name.Contains(search) || product.Description.Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId.Value);
        }

        query = sort switch
        {
            "price-low" => query.OrderBy(product => product.Price),
            "price-high" => query.OrderByDescending(product => product.Price),
            "popular" => query.OrderByDescending(product => product.Popularity),
            _ => query.OrderByDescending(product => product.Id)
        };

        var totalProducts = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalProducts / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);
        var products = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

        return View(new ProductListViewModel
        {
            Products = products,
            Categories = await context.Categories.OrderBy(category => category.Name).AsNoTracking().ToListAsync(),
            Search = search,
            CategoryId = categoryId,
            Sort = sort,
            Page = page,
            TotalPages = totalPages
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await context.Products.Include(item => item.Category).AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return product is null ? NotFound() : View(product);
    }
}
