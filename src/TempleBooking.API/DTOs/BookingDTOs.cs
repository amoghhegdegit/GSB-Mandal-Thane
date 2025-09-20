using System.ComponentModel.DataAnnotations;

namespace TempleBooking.API.DTOs;

public class BookingDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public TimeSpan BookingTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int NumberOfPeople { get; set; }
    public string? SpecialRequests { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? AdminNotes { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public int? Rating { get; set; }
    public string? Review { get; set; }
    public DateTime? RatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class CreateBookingRequestDto
{
    [Required]
    public int ServiceId { get; set; }

    [Required]
    public DateTime BookingDate { get; set; }

    [Required]
    public TimeSpan BookingTime { get; set; }

    [Required]
    public int NumberOfPeople { get; set; } = 1;

    public string? SpecialRequests { get; set; }

    [MaxLength(15)]
    public string? ContactPhone { get; set; }

    [MaxLength(100)]
    public string? ContactEmail { get; set; }
}

public class UpdateBookingRequestDto
{
    [Required]
    public DateTime BookingDate { get; set; }

    [Required]
    public TimeSpan BookingTime { get; set; }

    public int NumberOfPeople { get; set; } = 1;

    public string? SpecialRequests { get; set; }

    [Phone]
    public string? ContactPhone { get; set; }

    [EmailAddress]
    public string? ContactEmail { get; set; }
}

public class RateBookingRequestDto
{
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Review { get; set; }
}

public class BookingStatisticsDto
{
    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public int ConfirmedBookings { get; set; }
    public int CompletedBookings { get; set; }
    public int CancelledBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AverageRating { get; set; }
    public List<MonthlyBookingStats> MonthlyStats { get; set; } = new();
    public List<ServiceBookingStats> ServiceStats { get; set; } = new();
    public List<PopularServiceDto> PopularServices { get; set; } = new();
}

public class MonthlyBookingStats
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int BookingCount { get; set; }
    public decimal Revenue { get; set; }
}

public class ServiceBookingStats
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int BookingCount { get; set; }
    public decimal Revenue { get; set; }
    public double AverageRating { get; set; }
}

public class UpdateBookingStatusRequestDto
{
    [Required]
    public string Status { get; set; } = string.Empty; // Confirmed, Cancelled, Completed

    public string? AdminNotes { get; set; }
}

public class CancelBookingRequestDto
{
    [Required]
    public string Reason { get; set; } = string.Empty;
}

public class BookingSearchRequestDto
{
    public string? SearchTerm { get; set; }
    public string? UserId { get; set; }
    public int? ServiceId { get; set; }
    public string? Status { get; set; } // Pending, Confirmed, Cancelled, Completed
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public string SortBy { get; set; } = "CreatedAt"; // CreatedAt, BookingDate, Amount, Status
    public string SortOrder { get; set; } = "DESC"; // ASC, DESC
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PopularServiceDto
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int BookingCount { get; set; }
    public decimal Revenue { get; set; }
    public double AverageRating { get; set; }
}