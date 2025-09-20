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
public class ServicesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(ApplicationDbContext context, ILogger<ServicesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceDto>>> GetServices([FromQuery] ServiceSearchRequestDto request)
    {
        try
        {
            var query = _context.Services
                .Include(s => s.Creator)
                .Include(s => s.Bookings)
                .Where(s => s.IsActive)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                query = query.Where(s => s.Name.Contains(request.SearchTerm) || 
                                        s.Description.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrEmpty(request.Category))
            {
                query = query.Where(s => s.Category == request.Category);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(s => s.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(s => s.Price <= request.MaxPrice.Value);
            }

            if (request.MinDuration.HasValue)
            {
                query = query.Where(s => s.Duration >= request.MinDuration.Value);
            }

            if (request.MaxDuration.HasValue)
            {
                query = query.Where(s => s.Duration <= request.MaxDuration.Value);
            }

            if (request.IsAvailable.HasValue)
            {
                query = query.Where(s => s.IsAvailable == request.IsAvailable.Value);
            }

            // Apply sorting
            query = request.SortBy.ToLower() switch
            {
                "price" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(s => s.Price) : query.OrderBy(s => s.Price),
                "duration" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(s => s.Duration) : query.OrderBy(s => s.Duration),
                "createdat" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt),
                _ => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name)
            };

            // Apply pagination
            var totalCount = await query.CountAsync();
            var services = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var serviceDtos = services.Select(MapServiceToDto).ToList();

            Response.Headers.Add("X-Total-Count", totalCount.ToString());
            Response.Headers.Add("X-Page", request.Page.ToString());
            Response.Headers.Add("X-Page-Size", request.PageSize.ToString());

            return Ok(serviceDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving services");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceDto>> GetService(int id)
    {
        try
        {
            var service = await _context.Services
                .Include(s => s.Creator)
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            var serviceDto = MapServiceToDto(service);
            return Ok(serviceDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving service {ServiceId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<ActionResult<ServiceDto>> CreateService(CreateServiceRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            // Validate time range
            if (request.StartTime >= request.EndTime)
            {
                return BadRequest("Start time must be before end time");
            }

            var service = new Service
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Category = request.Category,
                Duration = request.Duration,
                ImageUrl = request.ImageUrl,
                Requirements = request.Requirements,
                Benefits = request.Benefits,
                IsActive = request.IsActive,
                IsAvailable = request.IsAvailable,
                MaxBookingsPerDay = request.MaxBookingsPerDay,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                SpecialInstructions = request.SpecialInstructions,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            // Reload with navigation properties
            await _context.Entry(service)
                .Reference(s => s.Creator)
                .LoadAsync();

            var serviceDto = MapServiceToDto(service);

            _logger.LogInformation("Service {ServiceId} created by user {UserId}", service.Id, userId);

            return CreatedAtAction(nameof(GetService), new { id = service.Id }, serviceDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating service");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<IActionResult> UpdateService(int id, UpdateServiceRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            // Validate time range
            if (request.StartTime >= request.EndTime)
            {
                return BadRequest("Start time must be before end time");
            }

            service.Name = request.Name;
            service.Description = request.Description;
            service.Price = request.Price;
            service.Category = request.Category;
            service.Duration = request.Duration;
            service.ImageUrl = request.ImageUrl;
            service.Requirements = request.Requirements;
            service.Benefits = request.Benefits;
            service.IsActive = request.IsActive;
            service.IsAvailable = request.IsAvailable;
            service.MaxBookingsPerDay = request.MaxBookingsPerDay;
            service.StartTime = request.StartTime;
            service.EndTime = request.EndTime;
            service.SpecialInstructions = request.SpecialInstructions;
            service.UpdatedBy = userId;
            service.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Service {ServiceId} updated by user {UserId}", id, userId);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating service {ServiceId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteService(int id)
    {
        try
        {
            var service = await _context.Services
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            // Check if service has active bookings
            var hasActiveBookings = service.Bookings.Any(b => 
                b.Status == "Confirmed" && b.BookingDate >= DateTime.Today);

            if (hasActiveBookings)
            {
                return BadRequest("Cannot delete service with active bookings");
            }

            // Soft delete by setting IsActive to false
            service.IsActive = false;
            service.UpdatedAt = DateTime.UtcNow;
            service.UpdatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Service {ServiceId} deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting service {ServiceId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{id}/check-availability")]
    public async Task<ActionResult<ServiceAvailabilityResponseDto>> CheckAvailability(
        int id, ServiceAvailabilityRequestDto request)
    {
        try
        {
            var service = await _context.Services
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive && s.IsAvailable);

            if (service == null)
            {
                return NotFound("Service not found or not available");
            }

            var date = request.Date.Date;
            var existingBookings = service.Bookings
                .Where(b => b.BookingDate.Date == date && 
                           (b.Status == "Confirmed" || b.Status == "Pending"))
                .Count();

            var remainingSlots = service.MaxBookingsPerDay - existingBookings;
            var isAvailable = remainingSlots > 0;

            var availableTimeSlots = GenerateTimeSlots(service, date, existingBookings);

            var response = new ServiceAvailabilityResponseDto
            {
                ServiceId = id,
                Date = date,
                IsAvailable = isAvailable,
                RemainingSlots = Math.Max(0, remainingSlots),
                AvailableTimeSlots = availableTimeSlots,
                Message = isAvailable ? "Service is available" : "Service is fully booked for this date"
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking availability for service {ServiceId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<ServiceCategoryDto>>> GetCategories()
    {
        try
        {
            var categories = await _context.Services
                .Where(s => s.IsActive)
                .GroupBy(s => s.Category)
                .Select(g => new ServiceCategoryDto
                {
                    Name = g.Key,
                    ServiceCount = g.Count()
                })
                .OrderBy(c => c.Name)
                .ToListAsync();

            return Ok(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving service categories");
            return StatusCode(500, "Internal server error");
        }
    }

    private ServiceDto MapServiceToDto(Service service)
    {
        var completedBookings = service.Bookings?.Where(b => b.Status == "Completed") ?? Enumerable.Empty<Booking>();
        var averageRating = completedBookings.Any() ? 
            completedBookings.Where(b => b.Rating.HasValue).Average(b => b.Rating!.Value) : 0;

        return new ServiceDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            Price = service.Price,
            Category = service.Category,
            Duration = service.Duration,
            ImageUrl = service.ImageUrl,
            Requirements = service.Requirements,
            Benefits = service.Benefits,
            IsActive = service.IsActive,
            IsAvailable = service.IsAvailable,
            MaxBookingsPerDay = service.MaxBookingsPerDay,
            StartTime = service.StartTime,
            EndTime = service.EndTime,
            SpecialInstructions = service.SpecialInstructions,
            CreatedAt = service.CreatedAt,
            UpdatedAt = service.UpdatedAt,
            CreatedBy = service.CreatedBy,
            UpdatedBy = service.UpdatedBy,
            TotalBookings = service.Bookings?.Count ?? 0,
            AverageRating = averageRating
        };
    }

    private List<TimeSlot> GenerateTimeSlots(Service service, DateTime date, int existingBookings)
    {
        var timeSlots = new List<TimeSlot>();
        var slotDuration = TimeSpan.FromMinutes(service.Duration);
        var currentTime = service.StartTime;

        while (currentTime.Add(slotDuration) <= service.EndTime)
        {
            var endTime = currentTime.Add(slotDuration);
            var availableSlots = Math.Max(0, service.MaxBookingsPerDay - existingBookings);

            timeSlots.Add(new TimeSlot
            {
                StartTime = currentTime,
                EndTime = endTime,
                IsAvailable = availableSlots > 0,
                AvailableSlots = availableSlots
            });

            currentTime = currentTime.Add(TimeSpan.FromMinutes(30)); // 30-minute intervals
        }

        return timeSlots;
    }
}