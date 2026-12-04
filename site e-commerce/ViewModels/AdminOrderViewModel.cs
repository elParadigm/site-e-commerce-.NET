using System.ComponentModel.DataAnnotations;
using site_e_commerce.Models;

namespace site_e_commerce.ViewModels;

public class AdminOrderViewModel
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    [Required, StringLength(120)]
    [Display(Name = "Nom du client")]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    [Display(Name = "Adresse e-mail")]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(300)]
    [Display(Name = "Adresse de livraison")]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Statut")]
    public string Status { get; set; } = Order.ConfirmedStatus;

    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool CanEdit => Status is Order.PendingStatus or Order.ConfirmedStatus;
}
