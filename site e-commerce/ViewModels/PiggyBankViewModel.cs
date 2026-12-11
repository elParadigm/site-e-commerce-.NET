using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using site_e_commerce.Models;

namespace site_e_commerce.ViewModels;

public class CreatePiggyBankViewModel
{
    public int ProductId { get; set; }

    // Affichage seulement : rechargé depuis la base de données, donc pas validé.
    [ValidateNever]
    public string ProductName { get; set; } = string.Empty;

    [ValidateNever]
    public string ImageUrl { get; set; } = string.Empty;

    public decimal Price { get; set; }

    [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
    [StringLength(300)]
    [Display(Name = "Adresse de livraison")]
    public string ShippingAddress { get; set; } = string.Empty;
}

public class ContributionViewModel
{
    [Required]
    public string Code { get; set; } = string.Empty;

    // Montant entier en TND : évite les problèmes de virgule / point selon la langue du navigateur.
    [Range(1, 100000, ErrorMessage = "Le montant doit être compris entre 1 et 100 000 TND.")]
    [Display(Name = "Montant")]
    public int Amount { get; set; }

    [StringLength(200)]
    [Display(Name = "Petit message")]
    public string? Message { get; set; }
}

public class PiggyBankViewModel
{
    public PiggyBank PiggyBank { get; init; } = null!;
    public bool IsOwner { get; init; }
    public string ShareUrl { get; init; } = string.Empty;
    public IReadOnlyList<int> QuickAmounts { get; init; } = [10, 20, 50, 100];
}
