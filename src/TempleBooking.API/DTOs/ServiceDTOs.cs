using System.ComponentModel.DataAnnotations;

namespace TempleBooking.API.DTOs;

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string? ImageUrl { get; set; }
    public string? Requirements { get; set; }
    public string? Benefits { get; set; }
    public bool IsActive { get; set; }
    public bool IsAvailable { get; set; }
    public int MaxBookingsPerDay { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? UpdatedBy { get; set; }
    public int TotalBookings { get; set; }
    public double AverageRating { get; set; }
    public bool IsPopular { get; set; }
    public bool IsNew { get; set; }
}

public class CreateServiceRequestDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 999999.99)]
    public decimal Price { get; set; }

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Range(15, 1440)] // 15 minutes to 24 hours
    public int Duration { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(2000)]
    public string? Requirements { get; set; }

    [MaxLength(1000)]
    public string? Benefits { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsAvailable { get; set; } = true;

    [Range(1, 100)]
    public int MaxBookingsPerDay { get; set; } = 10;

    [Required]
    public TimeSpan StartTime { get; set; } = new TimeSpan(6, 0, 0);

    [Required]
    public TimeSpan EndTime { get; set; } = new TimeSpan(20, 0, 0);

    [MaxLength(500)]
    public string? SpecialInstructions { get; set; }
}

public class UpdateServiceRequestDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 999999.99)]
    public decimal Price { get; set; }

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Range(15, 1440)]
    public int Duration { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(2000)]
    public string? Requirements { get; set; }

    [MaxLength(1000)]
    public string? Benefits { get; set; }

    public bool IsActive { get; set; }

    public bool IsAvailable { get; set; }

    [Range(1, 100)]
    public int MaxBookingsPerDay { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    [MaxLength(500)]
    public string? SpecialInstructions { get; set; }
}

public class ServiceSearchRequestDto
{
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinDuration { get; set; }
    public int? MaxDuration { get; set; }
    public bool? IsAvailable { get; set; }
    public string SortBy { get; set; } = "Name"; // Name, Price, Duration, CreatedAt, Rating
    public string SortOrder { get; set; } = "ASC"; // ASC, DESC
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ServiceAvailabilityRequestDto
{
    [Required]
    public int ServiceId { get; set; }

    [Required]
    public DateTime Date { get; set; }

    public TimeSpan? BookingTime { get; set; }
}

public class ServiceAvailabilityResponseDto
{
    public int ServiceId { get; set; }
    public DateTime Date { get; set; }
    public bool IsAvailable { get; set; }
    public List<TimeSlot> AvailableTimeSlots { get; set; } = new();
    public int RemainingSlots { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class TimeSlot
{
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; }
    public int AvailableSlots { get; set; }
}

public class ServiceCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public int ServiceCount { get; set; }
    public string? Description { get; set; }
}

public class ServiceStatsDto
{
    public int TotalServices { get; set; }
    public int ActiveServices { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AverageRating { get; set; }
    public List<ServiceCategoryDto> Categories { get; set; } = new();
    public List<ServiceDto> PopularServices { get; set; } = new();
    public List<ServiceDto> RecentServices { get; set; } = new();
}