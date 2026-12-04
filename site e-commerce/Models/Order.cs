using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace site_e_commerce.Models;

public class Order
{
    public const string PendingStatus = "Pending";
    public const string ConfirmedStatus = "Confirmed";
    public const string PreparingStatus = "Preparing";
    public const string ShippedStatus = "Shipped";
    public const string DeliveredStatus = "Delivered";
    public const string ReturnedStatus = "Returned";
    public const string CancelledStatus = "Cancelled";

    public static readonly IReadOnlyList<string> Statuses =
    [
        PendingStatus,
        ConfirmedStatus,
        PreparingStatus,
        ShippedStatus,
        DeliveredStatus,
        ReturnedStatus,
        CancelledStatus
    ];

    public int Id { get; set; }

    [Required, StringLength(20)]
    public string OrderNumber { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(30)]
    public string Status { get; set; } = ConfirmedStatus;

    [StringLength(30)]
    public string PaymentStatus { get; set; } = "Simulated payment";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
