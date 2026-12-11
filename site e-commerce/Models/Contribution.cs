using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace site_e_commerce.Models;

/// <summary>
/// Un versement (simulé) dans une tirelire, fait par le propriétaire ou par un proche.
/// </summary>
public class Contribution
{
    public int Id { get; set; }
    public int PiggyBankId { get; set; }
    public PiggyBank? PiggyBank { get; set; }

    [Required, StringLength(120)]
    public string ContributorName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [StringLength(200)]
    public string? Message { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
