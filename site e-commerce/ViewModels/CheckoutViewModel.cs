using System.ComponentModel.DataAnnotations;

namespace site_e_commerce.ViewModels;

public class CheckoutViewModel
{
    [Required, Display(Name = "Nom complet"), StringLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, Display(Name = "Adresse de livraison"), StringLength(300)]
    public string ShippingAddress { get; set; } = string.Empty;
}
