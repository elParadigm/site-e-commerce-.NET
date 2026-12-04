using site_e_commerce.Models;

namespace site_e_commerce.ViewModels;

public class AdminDashboardViewModel
{
    public int ProductCount { get; init; }
    public int CategoryCount { get; init; }
    public int OrderCount { get; init; }
    public decimal Revenue { get; init; }
    public IReadOnlyList<Order> RecentOrders { get; init; } = [];
}
