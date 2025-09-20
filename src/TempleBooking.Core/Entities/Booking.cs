using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TempleBooking.Core.Entities;

public class Booking
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int ServiceId { get; set; }

    [Required]
    public DateTime BookingDate { get; set; }

    [Required]
    public TimeSpan BookingTime { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled

    [Required]
    [MaxLength(20)]
    public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Failed, Refunded

    [MaxLength(100)]
    public string? PaymentMethod { get; set; }

    [MaxLength(200)]
    public string? TransactionId { get; set; }

    [MaxLength(1000)]
    public string? SpecialRequests { get; set; }

    [MaxLength(100)]
    public string? ContactName { get; set; }

    [MaxLength(15)]
    public string? ContactPhone { get; set; }

    [MaxLength(200)]
    public string? ContactEmail { get; set; }

    public int NumberOfPeople { get; set; } = 1;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [MaxLength(1000)]
    public string? CancellationReason { get; set; }

    public DateTime? CancelledAt { get; set; }

    [MaxLength(450)]
    public string? CancelledBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    [MaxLength(1000)]
    public string? Feedback { get; set; }

    public DateTime? FeedbackAt { get; set; }

    [MaxLength(1000)]
    public string? AdminNotes { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
    public virtual User? CancelledByUser { get; set; }

    // Computed properties
    public bool IsUpcoming => BookingDate.Date >= DateTime.Today && Status == "Confirmed";
    public bool IsPast => BookingDate.Date < DateTime.Today;
    public bool CanBeCancelled => Status == "Pending" || Status == "Confirmed";
}