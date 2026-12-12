using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.Models;

namespace site_e_commerce.Controllers;

[Authorize]
public class AccountController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Orders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var orders = await context.Orders.Where(order => order.UserId == userId).OrderByDescending(order => order.CreatedAt).AsNoTracking().ToListAsync();
        return View(orders);
    }
}
