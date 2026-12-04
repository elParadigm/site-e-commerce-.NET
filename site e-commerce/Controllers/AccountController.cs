using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.Models;
using site_e_commerce.ViewModels;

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

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await GetCurrentUserAsync();
        return user is null ? NotFound() : View(new AccountProfileViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(AccountProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await GetCurrentUserAsync();
        if (user is null) return NotFound();

        user.FirstName = model.FirstName.Trim();
        user.LastName = model.LastName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();
        await context.SaveChangesAsync();

        TempData["AccountMessage"] = "Votre profil a été mis à jour.";
        return RedirectToAction(nameof(Profile));
    }

    private Task<ApplicationUser?> GetCurrentUserAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return context.Users.FirstOrDefaultAsync(user => user.Id == userId);
    }
}
