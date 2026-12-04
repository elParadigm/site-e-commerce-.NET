using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.Models;

namespace site_e_commerce.Pages.Products;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    private const int PageSize = 6;

    public IReadOnlyList<Product> Products { get; private set; } = [];
    public IReadOnlyList<Category> Categories { get; private set; } = [];
    public int TotalPages { get; private set; }
    public int CurrentPage { get; private set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Sort { get; set; } = "newest";

    [BindProperty(SupportsGet = true, Name = "page")]
    public int PageNumber { get; set; } = 1;

    public async Task OnGetAsync()
    {
        var query = context.Products
            .Include(product => product.Category)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(product =>
                product.Name.Contains(Search) || product.Description.Contains(Search));
        }

        if (CategoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == CategoryId.Value);
        }

        query = Sort switch
        {
            "price-low" => query.OrderBy(product => product.Price),
            "price-high" => query.OrderByDescending(product => product.Price),
            "popular" => query.OrderByDescending(product => product.Popularity),
            _ => query.OrderByDescending(product => product.Id)
        };

        var totalProducts = await query.CountAsync();
        TotalPages = Math.Max(1, (int)Math.Ceiling(totalProducts / (double)PageSize));
        CurrentPage = Math.Clamp(PageNumber, 1, TotalPages);
        PageNumber = CurrentPage;
        Products = await query
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
        Categories = await context.Categories
            .OrderBy(category => category.Name)
            .AsNoTracking()
            .ToListAsync();
    }
}
