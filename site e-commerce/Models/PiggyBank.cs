using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace site_e_commerce.Models;

/// <summary>
/// Une tirelire permet d'acheter un produit en plusieurs versements.
/// Le propriétaire et ses proches y ajoutent de l'argent jusqu'à atteindre le prix du produit.
/// </summary>
public class PiggyBank
{
    public const string ActiveStatus = "Active";
    public const string CompletedStatus = "Completed";
    public const string CancelledStatus = "Cancelled";

    // À partir de 30 % du montant épargné, un exemplaire du produit est réservé.
    public const decimal ReservationThreshold = 0.30m;

    public int Id { get; set; }

    // Code public utilisé dans le lien de partage (/Tirelire/Participer/{code}).
    [Required, StringLength(12)]
    public string ShareCode { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string OwnerName { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string ShippingAddress { get; set; } = string.Empty;

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    // Le prix est figé à l'ouverture : une hausse de prix ne pénalise pas l'épargnant.
    [Column(TypeName = "decimal(18,2)")]
    public decimal TargetAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SavedAmount { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = ActiveStatus;

    public bool IsStockReserved { get; set; }

    // Commande créée automatiquement lorsque la tirelire est pleine.
    public int? OrderId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Contribution> Contributions { get; set; } = new List<Contribution>();

    // Propriétés calculées : elles ne sont pas enregistrées en base de données.
    public decimal RemainingAmount => Math.Max(0m, TargetAmount - SavedAmount);
    public decimal ReservationAmount => Math.Round(TargetAmount * ReservationThreshold, 2);
    public string StatusLabel => Status switch
    {
        CompletedStatus => "Terminée",
        CancelledStatus => "Annulée",
        _ => "En cours"
    };
    public int ProgressPercent => TargetAmount <= 0 ? 0 : (int)Math.Min(100m, Math.Floor(SavedAmount * 100m / TargetAmount));
}
