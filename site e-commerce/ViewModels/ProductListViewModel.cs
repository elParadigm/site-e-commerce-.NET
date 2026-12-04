using site_e_commerce.Models;

namespace site_e_commerce.ViewModels;

public class ProductListViewModel
{
    public IReadOnlyList<Product> Products { get; init; } = [];
    public IReadOnlyList<Category> Categories { get; init; } = [];
    public string? Search { get; init; }
    public int? CategoryId { get; init; }
    public string Sort { get; init; } = "newest";
    public int Page { get; init; } = 1;
    public int TotalPages { get; init; }
}
