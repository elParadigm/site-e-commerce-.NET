using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace site_e_commerce.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string LastName { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    public string? PhoneNumber { get; set; }

    public string DisplayName => $"{FirstName} {LastName}".Trim();
}
