using System.ComponentModel.DataAnnotations;

namespace site_e_commerce.ViewModels;

public class AccountProfileViewModel
{
    [Required, StringLength(60)]
    [Display(Name = "Prénom")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    [Display(Name = "Nom")]
    public string LastName { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    [Display(Name = "Numéro de téléphone")]
    public string? PhoneNumber { get; set; }
}
