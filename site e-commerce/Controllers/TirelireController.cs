using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Data;
using site_e_commerce.Models;
using site_e_commerce.ViewModels;

namespace site_e_commerce.Controllers;

/// <summary>
/// Fonctionnalité spéciale « Tirelire » : acheter un produit en plusieurs petits versements.
/// Règles métier :
///  1. Le prix est figé à l'ouverture de la tirelire.
///  2. À 30 % épargnés, un exemplaire est retiré du stock et réservé.
///  3. À 100 %, une commande est créée automatiquement (sans retirer le stock une deuxième fois).
///  4. En cas d'annulation, l'exemplaire réservé retourne en stock et l'argent est « remboursé » (simulé).
/// </summary>
[Authorize]
public class TirelireController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var piggyBanks = await context.PiggyBanks
            .Include(piggyBank => piggyBank.Product)
            .Where(piggyBank => piggyBank.UserId == userId)
            .OrderByDescending(piggyBank => piggyBank.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
        return View(piggyBanks);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int productId)
    {
        var product = await context.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == productId);
        if (product is null) return NotFound();

        return View(new CreatePiggyBankViewModel
        {
            ProductId = product.Id,
            ProductName = product.Name,
            ImageUrl = product.ImageUrl,
            Price = product.Price
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePiggyBankViewModel model)
    {
        var product = await context.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == model.ProductId);
        if (product is null) return NotFound();

        // Les informations du produit sont rechargées depuis la base, jamais depuis le formulaire.
        model.ProductName = product.Name;
        model.ImageUrl = product.ImageUrl;
        model.Price = product.Price;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (product.StockQuantity <= 0)
        {
            ModelState.AddModelError(string.Empty, "Ce produit est en rupture de stock.");
        }

        if (await context.PiggyBanks.AnyAsync(piggyBank => piggyBank.UserId == userId && piggyBank.ProductId == product.Id && piggyBank.Status == PiggyBank.ActiveStatus))
        {
            ModelState.AddModelError(string.Empty, "Vous avez déjà une tirelire en cours pour ce produit.");
        }

        if (!ModelState.IsValid) return View(model);

        var piggyBank = new PiggyBank
        {
            ShareCode = await GenerateShareCodeAsync(),
            UserId = userId,
            OwnerName = await GetCurrentUserDisplayNameAsync(),
            ShippingAddress = model.ShippingAddress.Trim(),
            ProductId = product.Id,
            TargetAmount = product.Price,
            CreatedAt = DateTime.UtcNow
        };

        context.PiggyBanks.Add(piggyBank);
        await context.SaveChangesAsync();

        TempData["TirelireMessage"] = "Votre tirelire est ouverte ! Partagez le lien pour que vos proches puissent participer.";
        return RedirectToAction(nameof(Details), new { id = piggyBank.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var piggyBank = await LoadPiggyBankQuery().FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (piggyBank is null) return NotFound();

        return View(BuildViewModel(piggyBank, isOwner: true));
    }

    // Page publique de participation : accessible avec le lien partagé, même sans être connecté.
    [AllowAnonymous]
    [HttpGet("Tirelire/Participer/{code}")]
    public async Task<IActionResult> Participer(string code)
    {
        var piggyBank = await LoadPiggyBankQuery().FirstOrDefaultAsync(item => item.ShareCode == code);
        if (piggyBank is null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return View(BuildViewModel(piggyBank, isOwner: piggyBank.UserId == userId));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contribute(ContributionViewModel model)
    {
        var piggyBank = await context.PiggyBanks
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.ShareCode == model.Code);
        if (piggyBank is null || piggyBank.Product is null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isOwner = piggyBank.UserId == userId;

        if (!ModelState.IsValid)
        {
            TempData["TirelireError"] = "Le montant saisi n'est pas valide.";
            return RedirectAfterContribution(piggyBank, isOwner);
        }

        if (piggyBank.Status != PiggyBank.ActiveStatus)
        {
            TempData["TirelireError"] = "Cette tirelire est fermée.";
            return RedirectAfterContribution(piggyBank, isOwner);
        }

        // On ne peut pas verser plus que ce qu'il reste à épargner.
        var amount = Math.Min(model.Amount, piggyBank.RemainingAmount);
        var newSavedAmount = piggyBank.SavedAmount + amount;

        // Règle 2 : réservation du stock dès que le seuil de 30 % est atteint.
        var mustReserve = !piggyBank.IsStockReserved && newSavedAmount >= piggyBank.ReservationAmount;
        if (mustReserve && piggyBank.Product.StockQuantity <= 0)
        {
            TempData["TirelireError"] = "Ce produit est en rupture de stock : la tirelire ne peut plus avancer pour le moment.";
            return RedirectAfterContribution(piggyBank, isOwner);
        }

        // Une transaction garantit que tout est enregistré, ou rien du tout.
        await using var transaction = await context.Database.BeginTransactionAsync();

        if (mustReserve)
        {
            piggyBank.Product.StockQuantity -= 1;
            piggyBank.IsStockReserved = true;
        }

        piggyBank.SavedAmount = newSavedAmount;
        piggyBank.Contributions.Add(new Contribution
        {
            ContributorName = isOwner ? piggyBank.OwnerName : await GetCurrentUserDisplayNameAsync(),
            Amount = amount,
            Message = string.IsNullOrWhiteSpace(model.Message) ? null : model.Message.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        // Règle 3 : la tirelire est pleine, on crée la commande automatiquement.
        if (piggyBank.RemainingAmount == 0)
        {
            var order = await CreateOrderAsync(piggyBank, piggyBank.Product);
            await context.SaveChangesAsync();
            piggyBank.OrderId = order.Id;
            piggyBank.Status = PiggyBank.CompletedStatus;
            TempData["TirelireMessage"] = $"Bravo ! La tirelire est pleine. La commande {order.OrderNumber} a été créée automatiquement.";
        }
        else
        {
            TempData["TirelireMessage"] = mustReserve
                ? $"Merci pour votre versement de {amount:N3} TND ! Le seuil de 30 % est atteint : un exemplaire est réservé."
                : $"Merci pour votre versement de {amount:N3} TND !";
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        return RedirectAfterContribution(piggyBank, isOwner);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var piggyBank = await context.PiggyBanks
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (piggyBank is null) return NotFound();
        if (piggyBank.Status != PiggyBank.ActiveStatus) return RedirectToAction(nameof(Details), new { id });

        // Règle 4 : l'exemplaire réservé retourne en stock.
        if (piggyBank.IsStockReserved && piggyBank.Product is not null)
        {
            piggyBank.Product.StockQuantity += 1;
            piggyBank.IsStockReserved = false;
        }

        piggyBank.Status = PiggyBank.CancelledStatus;
        await context.SaveChangesAsync();

        TempData["TirelireMessage"] = $"La tirelire a été annulée. Remboursement simulé de {piggyBank.SavedAmount:N3} TND.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<Order> CreateOrderAsync(PiggyBank piggyBank, Product product)
    {
        var owner = await context.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Id == piggyBank.UserId);
        var order = new Order
        {
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            UserId = piggyBank.UserId,
            CustomerName = piggyBank.OwnerName,
            Email = owner?.Email ?? string.Empty,
            ShippingAddress = piggyBank.ShippingAddress,
            CreatedAt = DateTime.UtcNow,
            Status = Order.ConfirmedStatus,
            PaymentStatus = "Payé par tirelire",
            Total = piggyBank.TargetAmount
        };

        // Le stock a déjà été retiré lors de la réservation : on ne le diminue pas une seconde fois.
        order.Items.Add(new OrderItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            UnitPrice = piggyBank.TargetAmount,
            Quantity = 1
        });

        context.Orders.Add(order);
        return order;
    }

    private IQueryable<PiggyBank> LoadPiggyBankQuery() =>
        context.PiggyBanks
            .Include(piggyBank => piggyBank.Product)
            .Include(piggyBank => piggyBank.Contributions)
            .AsNoTracking();

    private PiggyBankViewModel BuildViewModel(PiggyBank piggyBank, bool isOwner) => new()
    {
        PiggyBank = piggyBank,
        IsOwner = isOwner,
        ShareUrl = Url.Action(nameof(Participer), "Tirelire", new { code = piggyBank.ShareCode }, Request.Scheme) ?? string.Empty
    };

    private IActionResult RedirectAfterContribution(PiggyBank piggyBank, bool isOwner) =>
        isOwner
            ? RedirectToAction(nameof(Details), new { id = piggyBank.Id })
            : RedirectToAction(nameof(Participer), new { code = piggyBank.ShareCode });

    private async Task<string> GetCurrentUserDisplayNameAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(item => item.Id == userId);
        var name = user?.DisplayName;
        return string.IsNullOrWhiteSpace(name) ? User.Identity?.Name ?? "Anonyme" : name;
    }

    private async Task<string> GenerateShareCodeAsync()
    {
        string code;
        do
        {
            // 4 octets aléatoires => 8 caractères hexadécimaux, par exemple « 3FA91C0B ».
            code = Convert.ToHexString(RandomNumberGenerator.GetBytes(4));
        }
        while (await context.PiggyBanks.AnyAsync(piggyBank => piggyBank.ShareCode == code));

        return code;
    }
}
