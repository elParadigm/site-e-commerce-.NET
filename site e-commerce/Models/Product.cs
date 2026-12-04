using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace site_e_commerce.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [StringLength(500)]
    public string ImageUrl { get; set; } = "https://placehold.co/600x400?text=Product";

    public int StockQuantity { get; set; }
    public int Popularity { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
