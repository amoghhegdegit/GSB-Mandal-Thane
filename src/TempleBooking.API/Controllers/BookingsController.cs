using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TempleBooking.API.DTOs;
using TempleBooking.Core.Entities;
using TempleBooking.Infrastructure.Data;

namespace TempleBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(ApplicationDbContext context, ILogger<BookingsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookings([FromQuery] BookingSearchRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            
            var query = _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.User)
                .AsQueryable();

            // Filter by user role - regular users can only see their own bookings
            if (userRole != "Admin" && userRole != "Moderator")
            {
                query = query.Where(b => b.UserId == userId);
            }

            // Apply filters
            if (!string.IsNullOrEmpty(request.Status))
            {
                query = query.Where(b => b.Status == request.Status);
            }

            if (request.ServiceId.HasValue)
            {
                query = query.Where(b => b.ServiceId == request.ServiceId.Value);
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(b => b.BookingDate >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(b => b.BookingDate <= request.EndDate.Value);
            }

            if (!string.IsNullOrEmpty(request.UserId) && (userRole == "Admin" || userRole == "Moderator"))
            {
                query = query.Where(b => b.UserId == request.UserId);
            }

            // Apply sorting
            query = request.SortBy.ToLower() switch
            {
                "bookingdate" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(b => b.BookingDate) : query.OrderBy(b => b.BookingDate),
                "createdat" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(b => b.CreatedAt) : query.OrderBy(b => b.CreatedAt),
                "status" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(b => b.Status) : query.OrderBy(b => b.Status),
                _ => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(b => b.BookingDate) : query.OrderBy(b => b.BookingDate)
            };

            // Apply pagination
            var totalCount = await query.CountAsync();
            var bookings = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var bookingDtos = bookings.Select(MapBookingToDto).ToList();

            Response.Headers.Add("X-Total-Count", totalCount.ToString());
            Response.Headers.Add("X-Page", request.Page.ToString());
            Response.Headers.Add("X-Page-Size", request.PageSize.ToString());

            return Ok(bookingDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookings");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var booking = await _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Check authorization - users can only view their own bookings
            if (userRole != "Admin" && userRole != "Moderator" && booking.UserId != userId)
            {
                return Forbid();
            }

            var bookingDto = MapBookingToDto(booking);
            return Ok(bookingDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving booking {BookingId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            // Validate service exists and is available
            var service = await _context.Services
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == request.ServiceId && s.IsActive && s.IsAvailable);

            if (service == null)
            {
                return BadRequest("Service not found or not available");
            }

            // Validate booking date is in the future
            if (request.BookingDate.Date < DateTime.Today)
            {
                return BadRequest("Booking date must be in the future");
            }

            // Check availability for the requested date
            var existingBookingsCount = service.Bookings
                .Where(b => b.BookingDate.Date == request.BookingDate.Date && 
                           (b.Status == "Confirmed" || b.Status == "Pending"))
                .Count();

            if (existingBookingsCount >= service.MaxBookingsPerDay)
            {
                return BadRequest("Service is fully booked for the selected date");
            }

            // Validate booking time is within service hours
            if (request.BookingTime < service.StartTime || request.BookingTime > service.EndTime)
            {
                return BadRequest($"Booking time must be between {service.StartTime:HH:mm} and {service.EndTime:HH:mm}");
            }

            // Check for duplicate bookings by the same user for the same service on the same date
            var existingUserBooking = await _context.Bookings
                .AnyAsync(b => b.UserId == userId && 
                              b.ServiceId == request.ServiceId && 
                              b.BookingDate.Date == request.BookingDate.Date &&
                              (b.Status == "Confirmed" || b.Status == "Pending"));

            if (existingUserBooking)
            {
                return BadRequest("You already have a booking for this service on the selected date");
            }

            var booking = new Booking
            {
                ServiceId = request.ServiceId,
                UserId = userId,
                BookingDate = request.BookingDate,
                BookingTime = request.BookingTime,
                NumberOfPeople = request.NumberOfPeople,
                SpecialRequests = request.SpecialRequests,
                ContactPhone = request.ContactPhone,
                ContactEmail = request.ContactEmail,
                Status = "Pending",
                Amount = service.Price * request.NumberOfPeople,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Reload with navigation properties
            await _context.Entry(booking)
                .Reference(b => b.Service)
                .LoadAsync();
            await _context.Entry(booking)
                .Reference(b => b.User)
                .LoadAsync();

            var bookingDto = MapBookingToDto(booking);

            _logger.LogInformation("Booking {BookingId} created by user {UserId} for service {ServiceId}", 
                booking.Id, userId, request.ServiceId);

            return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, bookingDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooking(int id, UpdateBookingRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var booking = await _context.Bookings
                .Include(b => b.Service)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Check authorization - users can only update their own bookings
            if (userRole != "Admin" && userRole != "Moderator" && booking.UserId != userId)
            {
                return Forbid();
            }

            // Only allow updates if booking is still pending or confirmed (not completed/cancelled)
            if (booking.Status == "Completed" || booking.Status == "Cancelled")
            {
                return BadRequest("Cannot update completed or cancelled bookings");
            }

            // Validate new booking date if changed
            if (request.BookingDate != booking.BookingDate)
            {
                if (request.BookingDate.Date < DateTime.Today)
                {
                    return BadRequest("Booking date must be in the future");
                }

                // Check availability for new date
                var existingBookingsCount = await _context.Bookings
                    .Where(b => b.ServiceId == booking.ServiceId &&
                               b.BookingDate.Date == request.BookingDate.Date && 
                               b.Id != id &&
                               (b.Status == "Confirmed" || b.Status == "Pending"))
                    .CountAsync();

                if (existingBookingsCount >= booking.Service.MaxBookingsPerDay)
                {
                    return BadRequest("Service is fully booked for the selected date");
                }
            }

            // Validate new booking time if changed
            if (request.BookingTime != booking.BookingTime)
            {
                if (request.BookingTime < booking.Service.StartTime || request.BookingTime > booking.Service.EndTime)
                {
                    return BadRequest($"Booking time must be between {booking.Service.StartTime:HH:mm} and {booking.Service.EndTime:HH:mm}");
                }
            }

            booking.BookingDate = request.BookingDate;
            booking.BookingTime = request.BookingTime;
            booking.NumberOfPeople = request.NumberOfPeople;
            booking.SpecialRequests = request.SpecialRequests;
            booking.ContactPhone = request.ContactPhone;
            booking.ContactEmail = request.ContactEmail;
            booking.Amount = booking.Service.Price * request.NumberOfPeople;
            booking.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Booking {BookingId} updated by user {UserId}", id, userId);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking {BookingId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<IActionResult> UpdateBookingStatus(int id, UpdateBookingStatusRequestDto request)
    {
        try
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var validStatuses = new[] { "Pending", "Confirmed", "Completed", "Cancelled" };
            if (!validStatuses.Contains(request.Status))
            {
                return BadRequest("Invalid status");
            }

            booking.Status = request.Status;
            booking.AdminNotes = request.AdminNotes;
            booking.UpdatedAt = DateTime.UtcNow;

            if (request.Status == "Completed")
            {
                booking.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Booking {BookingId} status updated to {Status}", id, request.Status);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking status {BookingId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id, CancelBookingRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Check authorization
            if (userRole != "Admin" && userRole != "Moderator" && booking.UserId != userId)
            {
                return Forbid();
            }

            // Only allow cancellation if booking is pending or confirmed
            if (booking.Status != "Pending" && booking.Status != "Confirmed")
            {
                return BadRequest("Only pending or confirmed bookings can be cancelled");
            }

            // Check cancellation policy (e.g., cannot cancel within 24 hours)
            var hoursUntilBooking = (booking.BookingDate - DateTime.Now).TotalHours;
            if (hoursUntilBooking < 24 && userRole != "Admin" && userRole != "Moderator")
            {
                return BadRequest("Bookings cannot be cancelled within 24 hours of the scheduled time");
            }

            booking.Status = "Cancelled";
            booking.CancellationReason = request.Reason;
            booking.CancelledAt = DateTime.UtcNow;
            booking.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Booking {BookingId} cancelled by user {UserId}", id, userId);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling booking {BookingId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{id}/rating")]
    public async Task<IActionResult> RateBooking(int id, RateBookingRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Check authorization - only the user who made the booking can rate it
            if (booking.UserId != userId)
            {
                return Forbid();
            }

            // Only allow rating for completed bookings
            if (booking.Status != "Completed")
            {
                return BadRequest("Only completed bookings can be rated");
            }

            // Validate rating range
            if (request.Rating < 1 || request.Rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5");
            }

            booking.Rating = request.Rating;
            booking.Feedback = request.Review;
            booking.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Booking {BookingId} rated {Rating} stars by user {UserId}", id, request.Rating, userId);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rating booking {BookingId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("statistics")]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<ActionResult<BookingStatisticsDto>> GetBookingStatistics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        try
        {
            var start = startDate ?? DateTime.Today.AddMonths(-1);
            var end = endDate ?? DateTime.Today;

            var bookings = await _context.Bookings
                .Include(b => b.Service)
                .Where(b => b.CreatedAt >= start && b.CreatedAt <= end)
                .ToListAsync();

            var statistics = new BookingStatisticsDto
            {
                TotalBookings = bookings.Count,
                PendingBookings = bookings.Count(b => b.Status == "Pending"),
                ConfirmedBookings = bookings.Count(b => b.Status == "Confirmed"),
                CompletedBookings = bookings.Count(b => b.Status == "Completed"),
                CancelledBookings = bookings.Count(b => b.Status == "Cancelled"),
                TotalRevenue = bookings.Where(b => b.Status == "Completed").Sum(b => b.Amount),
                AverageRating = bookings.Where(b => b.Rating.HasValue).Any() ? 
                    bookings.Where(b => b.Rating.HasValue).Average(b => b.Rating!.Value) : 0,
                PopularServices = bookings
                    .GroupBy(b => new { b.ServiceId, b.Service.Name })
                    .Select(g => new PopularServiceDto
                    {
                        ServiceId = g.Key.ServiceId,
                        ServiceName = g.Key.Name,
                        BookingCount = g.Count()
                    })
                    .OrderByDescending(s => s.BookingCount)
                    .Take(5)
                    .ToList()
            };

            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving booking statistics");
            return StatusCode(500, "Internal server error");
        }
    }

    private BookingDto MapBookingToDto(Booking booking)
    {
        return new BookingDto
        {
            Id = booking.Id,
            ServiceId = booking.ServiceId,
            ServiceName = booking.Service?.Name,
            UserId = booking.UserId,
            UserName = booking.User?.UserName,
            UserEmail = booking.User?.Email,
            BookingDate = booking.BookingDate,
            BookingTime = booking.BookingTime,
            NumberOfPeople = booking.NumberOfPeople,
            TotalAmount = booking.Amount,
            Status = booking.Status,
            SpecialRequests = booking.SpecialRequests,
            ContactPhone = booking.ContactPhone,
            ContactEmail = booking.ContactEmail,
            AdminNotes = booking.AdminNotes,
            CancellationReason = booking.CancellationReason,
            Rating = booking.Rating,
            Review = booking.Feedback,
            CreatedAt = booking.CreatedAt,
            UpdatedAt = booking.UpdatedAt,
            CompletedAt = booking.CompletedAt,
            CancelledAt = booking.CancelledAt
        };
    }
}