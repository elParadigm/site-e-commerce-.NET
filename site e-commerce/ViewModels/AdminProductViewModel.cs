using System.ComponentModel.DataAnnotations;

namespace site_e_commerce.ViewModels;

public class AdminProductViewModel
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    [Display(Name = "Prix (TND)")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Stock")]
    public int StockQuantity { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Popularité")]
    public int Popularity { get; set; }

    [Required, StringLength(500)]
    [Display(Name = "URL de l'image")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Catégorie")]
    public int CategoryId { get; set; }
}
