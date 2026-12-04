using System.ComponentModel.DataAnnotations;
using site_e_commerce.Models;

namespace site_e_commerce.ViewModels;

public class AdminCategoriesViewModel
{
    [Required, StringLength(80)]
    [Display(Name = "Nom de la catégorie")]
    public string Name { get; set; } = string.Empty;

    public IReadOnlyList<Category> Categories { get; set; } = [];
}
